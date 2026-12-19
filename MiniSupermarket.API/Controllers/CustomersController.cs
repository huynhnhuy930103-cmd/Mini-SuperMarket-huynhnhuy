
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers
{
    [Authorize(Roles = "Admin,Cashier")]
    [Route("api/[controller]")]
    [ApiController]
    public class CustomersController : ControllerBase
    {
        private readonly SupermarketDbContext _context;

        // Constructor Injection
        public CustomersController(SupermarketDbContext context)
        {
            _context = context;
        }

        // 1. READ: Lấy toàn bộ khách hàng
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var customers = await _context.Customers
                .AsNoTracking()
                .ToListAsync();

            return Ok(customers);
        }

        // 2. READ: Lấy khách hàng theo ID
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var customer = await _context.Customers
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.CustomerId == id);

            if (customer == null)
            {
                return NotFound(new
                {
                    message = "Không tìm thấy khách hàng!"
                });
            }

            return Ok(customer);
        }

        // 3. SEARCH: Tìm theo tên hoặc số điện thoại
        [HttpGet("search")]
        public async Task<IActionResult> Search([FromQuery] string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
            {
                return BadRequest(new
                {
                    message = "Vui lòng nhập tên hoặc số điện thoại cần tìm!"
                });
            }

            keyword = keyword.Trim();

            var result = await _context.Customers
                .AsNoTracking()
                .Where(c =>
                    c.CustomerName.Contains(keyword) ||
                    c.PhoneNumber.Contains(keyword))
                .ToListAsync();

            return Ok(result);
        }

        // 3.5. LOOKUP BY PHONE: Tra cứu khách hàng theo SĐT (phục vụ màn hình POS)
        [HttpGet("phone/{phoneNumber}")]
        public async Task<IActionResult> GetByPhone(string phoneNumber)
        {
            if (string.IsNullOrWhiteSpace(phoneNumber))
            {
                return BadRequest(new { message = "Số điện thoại không được để trống!" });
            }

            string normalized = phoneNumber.Trim();
            var customer = await _context.Customers
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.PhoneNumber == normalized);

            if (customer == null)
            {
                return NotFound(new { message = "Không tìm thấy khách hàng với số điện thoại này!" });
            }

            return Ok(customer);
        }

        // 4. CREATE: Thêm khách hàng
        [HttpPost]
        public async Task<IActionResult> Create(
            [FromBody] Customer newCustomer)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (string.IsNullOrWhiteSpace(newCustomer.CustomerName) ||
                string.IsNullOrWhiteSpace(newCustomer.PhoneNumber))
            {
                return BadRequest(new
                {
                    message = "Tên khách hàng và số điện thoại không được để trống!"
                });
            }

            newCustomer.CustomerName = newCustomer.CustomerName.Trim();
            newCustomer.PhoneNumber = newCustomer.PhoneNumber.Trim();

            // Kiểm tra số điện thoại đã tồn tại
            bool phoneExists = await _context.Customers
                .AnyAsync(c => c.PhoneNumber == newCustomer.PhoneNumber);

            if (phoneExists)
            {
                return Conflict(new
                {
                    message = "Số điện thoại này đã tồn tại trong hệ thống!"
                });
            }

            // SQL Server tự động sinh CustomerId
            newCustomer.CustomerId = 0;

            _context.Customers.Add(newCustomer);
            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetById),
                new { id = newCustomer.CustomerId },
                newCustomer
            );
        }

        // 5. UPDATE: Cập nhật khách hàng
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(
            int id,
            [FromBody] Customer updateCustomer)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (string.IsNullOrWhiteSpace(updateCustomer.CustomerName) ||
                string.IsNullOrWhiteSpace(updateCustomer.PhoneNumber))
            {
                return BadRequest(new
                {
                    message = "Tên khách hàng và số điện thoại không được để trống!"
                });
            }

            var customer = await _context.Customers.FindAsync(id);

            if (customer == null)
            {
                return NotFound(new
                {
                    message = "Không tìm thấy khách hàng cần sửa!"
                });
            }

            updateCustomer.CustomerName = updateCustomer.CustomerName.Trim();
            updateCustomer.PhoneNumber = updateCustomer.PhoneNumber.Trim();

            // Kiểm tra trùng số điện thoại với khách hàng khác
            bool phoneExists = await _context.Customers.AnyAsync(c =>
                c.PhoneNumber == updateCustomer.PhoneNumber &&
                c.CustomerId != id);

            if (phoneExists)
            {
                return Conflict(new
                {
                    message = "Số điện thoại này đã được khách hàng khác sử dụng!"
                });
            }

            customer.CustomerName = updateCustomer.CustomerName;
            customer.PhoneNumber = updateCustomer.PhoneNumber;
            customer.Address = updateCustomer.Address;
            customer.RewardPoints = updateCustomer.RewardPoints;
            customer.MembershipRank = updateCustomer.MembershipRank;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        // 6. DELETE: Chỉ Admin được xóa khách hàng
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var customer = await _context.Customers.FindAsync(id);

            if (customer == null)
            {
                return NotFound(new
                {
                    message = "Không tìm thấy khách hàng cần xóa!"
                });
            }

            _context.Customers.Remove(customer);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
