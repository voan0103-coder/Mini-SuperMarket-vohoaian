using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers
{
    [Route("api/[controller]")] // Định tuyến cơ sở: /api/auth
    [ApiController]
    public class AuthController : ControllerBase
    {
        private static readonly PasswordHasher<User> PasswordHasher = new();

        private readonly SupermarketDbContext _context;
        private readonly IConfiguration _configuration;

        public AuthController(SupermarketDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        // Endpoint Đăng nhập: POST /api/auth/login
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequestDto? request)
        {
            if (request == null
                || string.IsNullOrWhiteSpace(request.Username)
                || string.IsNullOrEmpty(request.Password))
            {
                return BadRequest(new { success = false, message = "Vui lòng nhập đầy đủ tài khoản và mật khẩu!" });
            }

            var username = request.Username.Trim();

            // Truy vấn tài khoản theo Username từ MariaDB qua EF Core
            var user = await _context.Users
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.Username == username);

            if (user == null)
            {
                return Unauthorized(new { success = false, message = "Sai tài khoản hoặc mật khẩu!" });
            }

            // Kiểm tra trạng thái hoạt động của tài khoản trước khi cấp phiên
            if (!user.IsActive)
            {
                return Unauthorized(new { success = false, message = "Tài khoản đã bị khóa hoặc ngừng hoạt động!" });
            }

            // Xác minh mật khẩu băm chuẩn ASP.NET Core Identity V3 (PBKDF2-HMAC-SHA512)
            var verificationResult = PasswordHasher.VerifyHashedPassword(user, user.PasswordHash, request.Password);
            if (verificationResult == PasswordVerificationResult.Failed)
            {
                return Unauthorized(new { success = false, message = "Sai tài khoản hoặc mật khẩu!" });
            }

            // Sinh JWT chứa UserId, Username và Role lấy trực tiếp từ Database (tuyệt đối không trả PasswordHash)
            var token = GenerateJwtToken(user);
            return Ok(new { success = true, token = token, role = user.Role });
        }

        // Hàm phụ trợ: Sinh chuỗi JWT Token có chữ ký bảo mật HS256
        private string GenerateJwtToken(User user)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(
                _configuration["JwtSettings:Secret"] ?? "SupermarketSecretKeyDoAnMonHoc2026SecureString!!");

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[]
                {
                    new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
                    new Claim("userId", user.UserId.ToString()),
                    new Claim(ClaimTypes.Name, user.Username),
                    new Claim(ClaimTypes.Role, user.Role)
                }),
                Expires = DateTime.UtcNow.AddHours(2), // Giữ nguyên thời hạn sống 2 tiếng
                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(key),
                    SecurityAlgorithms.HmacSha256Signature)
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }
    }

    // Lớp DTO hứng dữ liệu đăng nhập từ Client gửi lên
    public class LoginRequestDto
    {
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }
}
