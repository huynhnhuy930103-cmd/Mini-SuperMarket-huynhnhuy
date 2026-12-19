using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;

namespace MiniSupermarket.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class ReportsController : ControllerBase
    {
        private readonly SupermarketDbContext _context;

        public ReportsController(SupermarketDbContext context)
        {
            _context = context;
        }

        // GET: /api/reports/quick?date=2026-12-15
        [HttpGet("quick")]
        public async Task<IActionResult> GetQuickReport([FromQuery] DateTime? date = null)
        {
            DateTime targetDate = (date ?? DateTime.Today).Date;
            DateTime nextDate = targetDate.AddDays(1);

            var ordersOnDate = await _context.Orders
                .AsNoTracking()
                .Include(o => o.Customer)
                .Include(o => o.User)
                .Where(o => o.OrderDate >= targetDate && o.OrderDate < nextDate)
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();

            int totalOrders = ordersOnDate.Count;
            decimal totalRevenue = ordersOnDate.Sum(o => o.FinalAmount);

            var bestSeller = await _context.OrderDetails
                .AsNoTracking()
                .Include(od => od.Order)
                .Include(od => od.Product)
                .Where(od => od.Order != null && od.Order.OrderDate >= targetDate && od.Order.OrderDate < nextDate)
                .GroupBy(od => new { od.ProductId, ProductName = od.Product != null ? od.Product.ProductName : "Không xác định" })
                .Select(g => new
                {
                    g.Key.ProductName,
                    TotalQuantity = g.Sum(x => x.Quantity),
                    TotalSales = g.Sum(x => x.SubTotal)
                })
                .OrderByDescending(x => x.TotalQuantity)
                .ThenByDescending(x => x.TotalSales)
                .FirstOrDefaultAsync();

            var orderSummaries = ordersOnDate.Select(o => new
            {
                o.OrderCode,
                o.OrderDate,
                CustomerName = o.Customer != null ? o.Customer.CustomerName : "Khách vãng lai",
                Cashier = o.User != null ? o.User.Username : string.Empty,
                o.TotalItems,
                o.FinalAmount,
                o.PaymentMethod
            }).ToList();

            return Ok(new
            {
                Date = targetDate.ToString("yyyy-MM-dd"),
                TotalOrders = totalOrders,
                TotalRevenue = totalRevenue,
                BestSeller = bestSeller != null
                    ? $"{bestSeller.ProductName} ({bestSeller.TotalQuantity} sp)"
                    : "Chưa có dữ liệu",
                Orders = orderSummaries
            });
        }
    }
}
