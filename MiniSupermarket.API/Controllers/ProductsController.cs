using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ProductsController : ControllerBase
    {
        private readonly SupermarketDbContext _context;

        public ProductsController(SupermarketDbContext context)
        {
            _context = context;
        }

        // 1. READ: Lấy toàn bộ sản phẩm kèm tên nhóm hàng
        [HttpGet]
        [Authorize(Roles = "Admin,Warehouse,Cashier")]
        public async Task<IActionResult> GetAll([FromQuery] int? categoryId = null)
        {
            var query = _context.Products
                .AsNoTracking()
                .Include(p => p.Category)
                .AsQueryable();

            if (categoryId.HasValue && categoryId.Value > 0)
            {
                query = query.Where(p => p.CategoryId == categoryId.Value);
            }

            var list = await query
                .OrderBy(p => p.ProductId)
                .Select(p => new
                {
                    p.ProductId,
                    p.Barcode,
                    p.ProductName,
                    p.Description,
                    p.Price,
                    p.StockQuantity,
                    p.CategoryId,
                    CategoryName = p.Category != null ? p.Category.CategoryName : string.Empty,
                    IsLowStock = p.StockQuantity <= 20
                })
                .ToListAsync();

            return Ok(list);
        }

        // 2. READ: Lấy sản phẩm theo ID
        [HttpGet("{id}")]
        [Authorize(Roles = "Admin,Warehouse,Cashier")]
        public async Task<IActionResult> GetById(int id)
        {
            var product = await _context.Products
                .AsNoTracking()
                .Include(p => p.Category)
                .Where(p => p.ProductId == id)
                .Select(p => new
                {
                    p.ProductId,
                    p.Barcode,
                    p.ProductName,
                    p.Description,
                    p.Price,
                    p.StockQuantity,
                    p.CategoryId,
                    CategoryName = p.Category != null ? p.Category.CategoryName : string.Empty,
                    IsLowStock = p.StockQuantity <= 20
                })
                .FirstOrDefaultAsync();

            if (product == null)
            {
                return NotFound(new { message = "Không tìm thấy sản phẩm trong CSDL!" });
            }

            return Ok(product);
        }

        // 3. LOOKUP BY BARCODE: Dùng cho màn hình quét mã vạch POS
        [HttpGet("barcode/{barcode}")]
        [Authorize(Roles = "Admin,Cashier,Warehouse")]
        public async Task<IActionResult> GetByBarcode(string barcode)
        {
            if (string.IsNullOrWhiteSpace(barcode))
            {
                return BadRequest(new { message = "Mã vạch không được để trống!" });
            }

            string normalized = barcode.Trim();
            var product = await _context.Products
                .AsNoTracking()
                .Include(p => p.Category)
                .Where(p => p.Barcode == normalized)
                .Select(p => new
                {
                    p.ProductId,
                    p.Barcode,
                    p.ProductName,
                    p.Description,
                    p.Price,
                    p.StockQuantity,
                    p.CategoryId,
                    CategoryName = p.Category != null ? p.Category.CategoryName : string.Empty
                })
                .FirstOrDefaultAsync();

            if (product == null)
            {
                return NotFound(new { message = "Không tìm thấy sản phẩm có mã vạch: " + normalized });
            }

            return Ok(product);
        }

        // 4. SEARCH: Tìm theo mã vạch / tên và lọc theo danh mục
        [HttpGet("search")]
        [Authorize(Roles = "Admin,Warehouse,Cashier")]
        public async Task<IActionResult> Search([FromQuery] string? barcode = null, [FromQuery] int? categoryId = null)
        {
            var query = _context.Products
                .AsNoTracking()
                .Include(p => p.Category)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(barcode))
            {
                string kw = barcode.Trim();
                query = query.Where(p => p.Barcode.Contains(kw) || p.ProductName.Contains(kw));
            }

            if (categoryId.HasValue && categoryId.Value > 0)
            {
                query = query.Where(p => p.CategoryId == categoryId.Value);
            }

            var result = await query
                .OrderBy(p => p.ProductId)
                .Select(p => new
                {
                    p.ProductId,
                    p.Barcode,
                    p.ProductName,
                    p.Description,
                    p.Price,
                    p.StockQuantity,
                    p.CategoryId,
                    CategoryName = p.Category != null ? p.Category.CategoryName : string.Empty,
                    IsLowStock = p.StockQuantity <= 20
                })
                .ToListAsync();

            return Ok(result);
        }

        // 5. CREATE: Thêm mới sản phẩm (Admin & Warehouse)
        [HttpPost]
        [Authorize(Roles = "Admin,Warehouse")]
        public async Task<IActionResult> Create([FromBody] Product newProduct)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            newProduct.Barcode = newProduct.Barcode.Trim();
            newProduct.ProductName = newProduct.ProductName.Trim();

            bool barcodeExists = await _context.Products.AnyAsync(p => p.Barcode == newProduct.Barcode);
            if (barcodeExists)
            {
                return Conflict(new { message = "Mã vạch này đã tồn tại trong hệ thống!" });
            }

            bool categoryExists = await _context.Categories.AnyAsync(c => c.CategoryId == newProduct.CategoryId);
            if (!categoryExists)
            {
                return BadRequest(new { message = "Danh mục sản phẩm không tồn tại!" });
            }

            newProduct.ProductId = 0;
            _context.Products.Add(newProduct);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = newProduct.ProductId }, newProduct);
        }

        // 6. UPDATE: Cập nhật sản phẩm (Admin & Warehouse)
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin,Warehouse")]
        public async Task<IActionResult> Update(int id, [FromBody] Product updateProduct)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var product = await _context.Products.FindAsync(id);
            if (product == null)
            {
                return NotFound(new { message = "Không tìm thấy sản phẩm cần cập nhật!" });
            }

            string barcode = updateProduct.Barcode.Trim();
            bool barcodeExists = await _context.Products.AnyAsync(p => p.Barcode == barcode && p.ProductId != id);
            if (barcodeExists)
            {
                return Conflict(new { message = "Mã vạch này đã được sản phẩm khác sử dụng!" });
            }

            bool categoryExists = await _context.Categories.AnyAsync(c => c.CategoryId == updateProduct.CategoryId);
            if (!categoryExists)
            {
                return BadRequest(new { message = "Danh mục sản phẩm không tồn tại!" });
            }

            product.Barcode = barcode;
            product.ProductName = updateProduct.ProductName.Trim();
            product.Description = updateProduct.Description;
            product.Price = updateProduct.Price;
            product.StockQuantity = updateProduct.StockQuantity;
            product.CategoryId = updateProduct.CategoryId;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        // 7. DELETE: Xóa sản phẩm (Admin & Warehouse)
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin,Warehouse")]
        public async Task<IActionResult> Delete(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null)
            {
                return NotFound(new { message = "Không tìm thấy sản phẩm cần xóa!" });
            }

            bool usedInOrders = await _context.OrderDetails.AnyAsync(od => od.ProductId == id);
            if (usedInOrders)
            {
                return Conflict(new { message = "Không thể xóa sản phẩm đã phát sinh trong hóa đơn!" });
            }

            _context.Products.Remove(product);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
