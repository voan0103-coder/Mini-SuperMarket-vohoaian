using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers
{
    [Route("api/[controller]")] // Định tuyến cơ sở: /api/users
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class UsersController : ControllerBase
    {
        private static readonly PasswordHasher<User> PasswordHasher = new();

        private static readonly string[] AllowedRoles =
        {
            "Admin", "Cashier", "Warehouse"
        };

        private readonly SupermarketDbContext _context;

        public UsersController(SupermarketDbContext context)
        {
            _context = context;
        }

        // 1. READ: Lấy danh sách tài khoản nhân viên (GET /api/users) — tuyệt đối không trả PasswordHash
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var users = await _context.Users
                .AsNoTracking()
                .OrderBy(u => u.UserId)
                .Select(u => new
                {
                    userId = u.UserId,
                    id = u.UserId,
                    username = u.Username,
                    fullName = u.FullName,
                    role = u.Role,
                    phoneNumber = u.PhoneNumber,
                    isActive = u.IsActive,
                    createdAt = u.CreatedAt
                })
                .ToListAsync();

            return Ok(users);
        }

        // 2. CREATE: Tạo tài khoản nhân viên mới (POST /api/users)
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateUserRequestDto? request)
        {
            if (request == null)
            {
                return BadRequest(new { message = "Dữ liệu tài khoản không hợp lệ!" });
            }

            var username = request.Username?.Trim() ?? string.Empty;
            if (string.IsNullOrEmpty(username))
            {
                return BadRequest(new { message = "Tên đăng nhập không được để trống!" });
            }

            if (username.Length > 50)
            {
                return BadRequest(new { message = "Tên đăng nhập không được vượt quá 50 ký tự!" });
            }

            if (string.IsNullOrEmpty(request.Password) || request.Password.Length < 6)
            {
                return BadRequest(new { message = "Mật khẩu phải có ít nhất 6 ký tự!" });
            }

            var fullName = request.FullName?.Trim() ?? string.Empty;
            if (string.IsNullOrEmpty(fullName))
            {
                return BadRequest(new { message = "Họ và tên nhân viên không được để trống!" });
            }

            if (fullName.Length > 100)
            {
                return BadRequest(new { message = "Họ và tên không được vượt quá 100 ký tự!" });
            }

            var roleInput = request.Role?.Trim() ?? string.Empty;
            var matchedRole = AllowedRoles.FirstOrDefault(r =>
                string.Equals(r, roleInput, StringComparison.OrdinalIgnoreCase));
            if (matchedRole == null)
            {
                return BadRequest(new { message = "Vai trò không hợp lệ! Chỉ chấp nhận: Admin, Cashier, Warehouse." });
            }

            string? phoneNumber = string.IsNullOrWhiteSpace(request.PhoneNumber)
                ? null
                : request.PhoneNumber.Trim();
            if (phoneNumber != null && phoneNumber.Length > 15)
            {
                return BadRequest(new { message = "Số điện thoại không được vượt quá 15 ký tự!" });
            }

            var usernameExists = await _context.Users.AnyAsync(u => u.Username == username);
            if (usernameExists)
            {
                return Conflict(new { message = "Tên đăng nhập này đã tồn tại trong hệ thống!" });
            }

            var user = new User
            {
                Username = username,
                FullName = fullName,
                Role = matchedRole,
                PhoneNumber = phoneNumber,
                IsActive = true,
                CreatedAt = DateTime.Now
            };
            user.PasswordHash = PasswordHasher.HashPassword(user, request.Password);

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            var response = new
            {
                userId = user.UserId,
                id = user.UserId,
                username = user.Username,
                fullName = user.FullName,
                role = user.Role,
                phoneNumber = user.PhoneNumber,
                isActive = user.IsActive,
                createdAt = user.CreatedAt
            };

            return Created($"/api/users/{user.UserId}", response);
        }

        // 3. RESET PASSWORD: Đặt lại mật khẩu tài khoản (PUT /api/users/{id}/reset-password)
        [HttpPut("{id}/reset-password")]
        public async Task<IActionResult> ResetPassword(
            int id,
            [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] ResetPasswordRequestDto? request = null)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null)
            {
                return NotFound(new { message = "Không tìm thấy tài khoản nhân viên!" });
            }

            string newPassword;
            if (request == null || string.IsNullOrWhiteSpace(request.NewPassword))
            {
                newPassword = "123456";
            }
            else
            {
                if (request.NewPassword.Length < 6)
                {
                    return BadRequest(new { message = "Mật khẩu mới phải có ít nhất 6 ký tự!" });
                }

                newPassword = request.NewPassword;
            }

            user.PasswordHash = PasswordHasher.HashPassword(user, newPassword);
            await _context.SaveChangesAsync();

            return Ok(new { message = $"Đã đặt lại mật khẩu cho tài khoản '{user.Username}' thành công!" });
        }

        // 4. TOGGLE LOCK: Khóa / Mở khóa tài khoản nhân viên (PUT /api/users/{id}/toggle-lock)
        [HttpPut("{id}/toggle-lock")]
        public async Task<IActionResult> ToggleLock(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null)
            {
                return NotFound(new { message = "Không tìm thấy tài khoản nhân viên!" });
            }

            if (user.Role == "Admin" && user.IsActive)
            {
                var activeAdmins = await _context.Users.CountAsync(u => u.Role == "Admin" && u.IsActive);
                if (activeAdmins <= 1)
                {
                    return Conflict(new { message = "Không thể khóa tài khoản Admin hoạt động cuối cùng!" });
                }
            }

            user.IsActive = !user.IsActive;
            await _context.SaveChangesAsync();

            var statusText = user.IsActive ? "mở khóa" : "khóa";
            return Ok(new
            {
                userId = user.UserId,
                username = user.Username,
                isActive = user.IsActive,
                message = $"Đã {statusText} tài khoản '{user.Username}' thành công!"
            });
        }
    }

    public class CreateUserRequestDto
    {
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public string? PhoneNumber { get; set; }
    }

    public class ResetPasswordRequestDto
    {
        public string? NewPassword { get; set; }
    }
}
