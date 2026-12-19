using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class UsersController : ControllerBase
    {
        private readonly SupermarketDbContext _context;
        private static readonly string[] ValidRoles = { "Admin", "Cashier", "Warehouse" };

        public UsersController(SupermarketDbContext context)
        {
            _context = context;
        }

        // 1. READ: Danh sách tài khoản (không trả về PasswordHash)
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var users = await _context.Users
                .AsNoTracking()
                .OrderBy(u => u.UserId)
                .Select(u => new
                {
                    Id = u.UserId,
                    u.Username,
                    u.FullName,
                    u.Role,
                    u.IsActive,
                    u.CreatedAt
                })
                .ToListAsync();

            return Ok(users);
        }

        // 2. CREATE: Thêm tài khoản nhân viên mới
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateUserDto request)
        {
            if (request == null ||
                string.IsNullOrWhiteSpace(request.Username) ||
                string.IsNullOrWhiteSpace(request.Password) ||
                string.IsNullOrWhiteSpace(request.FullName))
            {
                return BadRequest(new { message = "Vui lòng nhập đầy đủ Tên đăng nhập, Mật khẩu và Họ tên!" });
            }

            string username = request.Username.Trim();
            string role = ValidRoles.FirstOrDefault(r => r.Equals(request.Role?.Trim(), StringComparison.OrdinalIgnoreCase)) ?? string.Empty;

            if (string.IsNullOrEmpty(role))
            {
                return BadRequest(new { message = "Vai trò không hợp lệ! Chỉ chấp nhận: Admin, Cashier, Warehouse." });
            }

            bool exists = await _context.Users.AnyAsync(u => u.Username == username);
            if (exists)
            {
                return Conflict(new { message = "Tên đăng nhập đã tồn tại!" });
            }

            var user = new User
            {
                Username = username,
                PasswordHash = request.Password.Trim(),
                FullName = request.FullName.Trim(),
                Role = role,
                IsActive = true,
                CreatedAt = DateTime.Now
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                Id = user.UserId,
                user.Username,
                user.FullName,
                user.Role,
                user.IsActive,
                user.CreatedAt
            });
        }

        // 3. RESET PASSWORD: Đặt lại mật khẩu nhân viên
        [HttpPut("{id}/reset-password")]
        public async Task<IActionResult> ResetPassword(int id, [FromBody] ResetPasswordDto? request)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null)
            {
                return NotFound(new { message = "Không tìm thấy tài khoản!" });
            }

            string newPassword = string.IsNullOrWhiteSpace(request?.NewPassword) ? "123456" : request!.NewPassword!.Trim();
            user.PasswordHash = newPassword;
            await _context.SaveChangesAsync();

            return Ok(new { message = $"Đã đặt lại mật khẩu cho tài khoản '{user.Username}' thành công!" });
        }

        // 4. TOGGLE LOCK: Khóa / Mở khóa tài khoản
        [HttpPut("{id}/toggle-lock")]
        public async Task<IActionResult> ToggleLock(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null)
            {
                return NotFound(new { message = "Không tìm thấy tài khoản!" });
            }

            string? currentUsername = User.Identity?.Name;
            if (!string.IsNullOrEmpty(currentUsername) && user.Username.Equals(currentUsername, StringComparison.OrdinalIgnoreCase))
            {
                return BadRequest(new { message = "Bạn không thể tự khóa tài khoản đang đăng nhập!" });
            }

            user.IsActive = !user.IsActive;
            await _context.SaveChangesAsync();

            return Ok(new
            {
                id = user.UserId,
                username = user.Username,
                isActive = user.IsActive,
                message = user.IsActive ? "Đã mở khóa tài khoản!" : "Đã khóa tài khoản!"
            });
        }
    }

    public class CreateUserDto
    {
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Role { get; set; } = "Cashier";
    }

    public class ResetPasswordDto
    {
        public string? NewPassword { get; set; }
    }
}
