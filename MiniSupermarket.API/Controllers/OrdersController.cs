using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Models;
using System.Security.Claims;

namespace MiniSupermarket.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin,Cashier")]
    public class OrdersController : ControllerBase
    {
        private readonly SupermarketDbContext _context;

        public OrdersController(SupermarketDbContext context)
        {
            _context = context;
        }

        // GET: /api/orders?keyword=...&date=yyyy-MM-dd
        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] string? keyword = null, [FromQuery] DateTime? date = null)
        {
            var query = _context.Orders
                .AsNoTracking()
                .Include(o => o.Customer)
                .Include(o => o.User)
                .AsQueryable();

            if (date.HasValue)
            {
                DateTime startDate = date.Value.Date;
                DateTime nextDate = startDate.AddDays(1);
                query = query.Where(o => o.OrderDate >= startDate && o.OrderDate < nextDate);
            }

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                string kw = keyword.Trim();
                query = query.Where(o =>
                    o.OrderCode.Contains(kw) ||
                    (o.Customer != null && o.Customer.CustomerName.Contains(kw)) ||
                    (o.User != null && o.User.Username.Contains(kw)));
            }

            var orders = await query
                .OrderByDescending(o => o.OrderDate)
                .Select(o => new
                {
                    o.OrderId,
                    o.OrderCode,
                    o.OrderDate,
                    CustomerName = o.Customer != null ? o.Customer.CustomerName : "Khách vãng lai",
                    CashierName = o.User != null ? o.User.Username : string.Empty,
                    o.TotalItems,
                    o.TotalAmount,
                    o.DiscountAmount,
                    o.FinalAmount,
                    o.PaymentMethod,
                    o.Status
                })
                .ToListAsync();

            return Ok(orders);
        }

        // GET: /api/orders/{id} (Xem thông tin hóa đơn kèm danh sách OrderDetails)
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var order = await _context.Orders
                .AsNoTracking()
                .Include(o => o.Customer)
                .Include(o => o.User)
                .Include(o => o.OrderDetails)
                    .ThenInclude(od => od.Product)
                .Where(o => o.OrderId == id)
                .Select(o => new
                {
                    o.OrderId,
                    o.OrderCode,
                    o.OrderDate,
                    CustomerName = o.Customer != null ? o.Customer.CustomerName : "Khách vãng lai",
                    CustomerPhone = o.Customer != null ? o.Customer.PhoneNumber : string.Empty,
                    CashierName = o.User != null ? o.User.Username : string.Empty,
                    CashierFullName = o.User != null ? o.User.FullName : string.Empty,
                    o.TotalItems,
                    o.TotalAmount,
                    o.DiscountAmount,
                    o.FinalAmount,
                    o.PaymentMethod,
                    o.Status,
                    OrderDetails = o.OrderDetails
                        .OrderBy(od => od.OrderDetailId)
                        .Select(od => new
                        {
                            od.OrderDetailId,
                            od.OrderId,
                            od.ProductId,
                            Barcode = od.Product != null ? od.Product.Barcode : string.Empty,
                            ProductName = od.Product != null ? od.Product.ProductName : "Không xác định",
                            od.Quantity,
                            od.UnitPrice,
                            od.SubTotal
                        })
                        .ToList()
                })
                .FirstOrDefaultAsync();

            if (order == null)
            {
                return NotFound(new { message = $"Không tìm thấy hóa đơn ID = {id}!" });
            }

            return Ok(order);
        }

        // GET: /api/orders/{id}/details (Xem riêng danh sách chi tiết sản phẩm của hóa đơn)
        [HttpGet("{id:int}/details")]
        public async Task<IActionResult> GetOrderDetails(int id)
        {
            bool exists = await _context.Orders.AsNoTracking().AnyAsync(o => o.OrderId == id);
            if (!exists)
            {
                return NotFound(new { message = $"Không tìm thấy hóa đơn ID = {id}!" });
            }

            var details = await _context.OrderDetails
                .AsNoTracking()
                .Include(od => od.Product)
                .Where(od => od.OrderId == id)
                .OrderBy(od => od.OrderDetailId)
                .Select(od => new
                {
                    od.OrderDetailId,
                    od.OrderId,
                    od.ProductId,
                    Barcode = od.Product != null ? od.Product.Barcode : string.Empty,
                    ProductName = od.Product != null ? od.Product.ProductName : "Không xác định",
                    od.Quantity,
                    od.UnitPrice,
                    od.SubTotal
                })
                .ToListAsync();

            return Ok(details);
        }

        // POST: /api/orders/checkout (Giao dịch thanh toán POS có Transaction)
        [HttpPost("checkout")]
        public async Task<IActionResult> Checkout([FromBody] CheckoutRequestDto request)
        {
            if (request == null || request.Items == null || request.Items.Count == 0)
            {
                return BadRequest(new { message = "Giỏ hàng đang trống!" });
            }

            string cashierUsername = !string.IsNullOrWhiteSpace(User.Identity?.Name)
                ? User.Identity!.Name!
                : request.CashierUsername.Trim();

            var cashier = await _context.Users.FirstOrDefaultAsync(u => u.Username == cashierUsername);
            if (cashier == null)
            {
                return BadRequest(new { message = "Không tìm thấy thông tin nhân viên thu ngân!" });
            }

            await using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                Customer? customer = null;
                if (!string.IsNullOrWhiteSpace(request.CustomerPhone))
                {
                    string phone = request.CustomerPhone.Trim();
                    customer = await _context.Customers.FirstOrDefaultAsync(c => c.PhoneNumber == phone);
                    if (customer == null)
                    {
                        return BadRequest(new { message = "Không tìm thấy khách hàng có SĐT: " + phone });
                    }
                }

                decimal totalAmount = 0;
                int totalItems = 0;
                var orderDetails = new List<OrderDetail>();

                foreach (var item in request.Items)
                {
                    if (item.Quantity <= 0)
                    {
                        return BadRequest(new { message = "Số lượng sản phẩm phải lớn hơn 0!" });
                    }

                    var product = await _context.Products.FindAsync(item.ProductId);
                    if (product == null)
                    {
                        return BadRequest(new { message = $"Không tìm thấy sản phẩm ID = {item.ProductId}!" });
                    }

                    if (product.StockQuantity < item.Quantity)
                    {
                        return BadRequest(new
                        {
                            message = $"Sản phẩm '{product.ProductName}' chỉ còn {product.StockQuantity} trong kho!"
                        });
                    }

                    decimal unitPrice = product.Price;
                    decimal subTotal = unitPrice * item.Quantity;

                    totalItems += item.Quantity;
                    totalAmount += subTotal;

                    // Trừ tồn kho
                    product.StockQuantity -= item.Quantity;

                    orderDetails.Add(new OrderDetail
                    {
                        ProductId = product.ProductId,
                        Quantity = item.Quantity,
                        UnitPrice = unitPrice,
                        SubTotal = subTotal
                    });
                }

                decimal discount = 0;
                if (customer != null)
                {
                    // Cộng điểm thưởng: 1 điểm cho mỗi 10.000đ
                    int earnedPoints = (int)Math.Floor(totalAmount / 10000m);
                    customer.RewardPoints += earnedPoints;

                    if (customer.RewardPoints >= 500) customer.MembershipRank = "Kim cương";
                    else if (customer.RewardPoints >= 200) customer.MembershipRank = "Vàng";
                    else if (customer.RewardPoints >= 100) customer.MembershipRank = "Bạc";
                }

                string orderCode = "ORD" + DateTime.Now.ToString("yyyyMMddHHmmss") + Random.Shared.Next(10, 99);

                var order = new Order
                {
                    OrderCode = orderCode,
                    CustomerId = customer?.CustomerId,
                    UserId = cashier.UserId,
                    OrderDate = DateTime.Now,
                    TotalItems = totalItems,
                    TotalAmount = totalAmount,
                    DiscountAmount = discount,
                    FinalAmount = totalAmount - discount,
                    PaymentMethod = string.IsNullOrWhiteSpace(request.PaymentMethod) ? "Tiền mặt" : request.PaymentMethod.Trim(),
                    Status = "Completed",
                    OrderDetails = orderDetails
                };

                _context.Orders.Add(order);
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return Ok(new
                {
                    success = true,
                    orderId = order.OrderId,
                    orderCode = order.OrderCode,
                    finalAmount = order.FinalAmount,
                    totalItems = order.TotalItems,
                    customerName = customer?.CustomerName ?? "Khách vãng lai",
                    rewardPoints = customer?.RewardPoints ?? 0
                });
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return StatusCode(500, new { message = "Lỗi xử lý thanh toán: " + ex.Message });
            }
        }
    }

    public class CheckoutRequestDto
    {
        public string CashierUsername { get; set; } = string.Empty;
        public string? CustomerPhone { get; set; }
        public string PaymentMethod { get; set; } = "Tiền mặt";
        public List<CheckoutItemDto> Items { get; set; } = new();
    }

    public class CheckoutItemDto
    {
        public int ProductId { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
    }
}
