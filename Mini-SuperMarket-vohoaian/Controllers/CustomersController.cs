using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers
{
    [Route("api/[controller]")] // Định tuyến cơ sở: /api/customers
    [ApiController]
    [Authorize(Roles = "Admin,Cashier")] // Yêu cầu đăng nhập bằng quyền Admin hoặc Cashier
    public class CustomersController : ControllerBase
    {
        private static readonly string[] AllowedRanks = { "Chuẩn", "Bạc", "Vàng", "Bạch Kim" };
        private static readonly Regex PhoneRegex = new(@"^0\d{9}$", RegexOptions.Compiled);

        private readonly SupermarketDbContext _context;

        // Tiêm SupermarketDbContext thông qua Constructor Injection
        public CustomersController(SupermarketDbContext context)
        {
            _context = context;
        }

        // 1. READ: Lấy toàn bộ danh sách khách hàng từ MariaDB (GET /api/customers)
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var customers = await _context.Customers
                .AsNoTracking()
                .OrderBy(c => c.CustomerId)
                .ToListAsync();

            return Ok(customers);
        }

        // 2. READ: Lấy chi tiết một khách hàng theo ID (GET /api/customers/{id})
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var customer = await _context.Customers
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.CustomerId == id);

            if (customer == null)
            {
                return NotFound(new { message = "Không tìm thấy khách hàng!" });
            }

            return Ok(customer);
        }

        // 3. SEARCH: Tìm kiếm khách hàng theo Tên hoặc Số điện thoại trên MariaDB (GET /api/customers/search?keyword=...)
        [HttpGet("search")]
        public async Task<IActionResult> Search([FromQuery] string? keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
            {
                return BadRequest(new { message = "Vui lòng nhập tên hoặc số điện thoại cần tìm!" });
            }

            var trimmedKeyword = keyword.Trim();
            var result = await _context.Customers
                .AsNoTracking()
                .Where(c => c.CustomerName.Contains(trimmedKeyword) || c.PhoneNumber.Contains(trimmedKeyword))
                .OrderBy(c => c.CustomerId)
                .ToListAsync();

            return Ok(result);
        }

        // 4. CREATE: Thêm mới khách hàng vào MariaDB (POST /api/customers)
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Customer newCustomer)
        {
            var validationError = ValidateCustomerInput(newCustomer);
            if (validationError != null)
            {
                return BadRequest(new { message = validationError });
            }

            var normalizedPhone = newCustomer.PhoneNumber.Trim();

            // Kiểm tra trùng số điện thoại trong CSDL
            var phoneExists = await _context.Customers
                .AnyAsync(c => c.PhoneNumber == normalizedPhone);

            if (phoneExists)
            {
                return Conflict(new { message = "Số điện thoại này đã tồn tại trong hệ thống!" });
            }

            newCustomer.CustomerId = 0; // Đảm bảo MariaDB tự tăng AUTO_INCREMENT
            newCustomer.CustomerName = newCustomer.CustomerName.Trim();
            newCustomer.PhoneNumber = normalizedPhone;
            newCustomer.Address = string.IsNullOrWhiteSpace(newCustomer.Address) ? null : newCustomer.Address.Trim();
            newCustomer.MembershipRank = string.IsNullOrWhiteSpace(newCustomer.MembershipRank)
                ? "Chuẩn"
                : newCustomer.MembershipRank.Trim();

            _context.Customers.Add(newCustomer);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = newCustomer.CustomerId }, newCustomer);
        }

        // 5. UPDATE: Cập nhật thông tin khách hàng trong MariaDB (PUT /api/customers/{id})
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] Customer updateCustomer)
        {
            var customer = await _context.Customers.FindAsync(id);
            if (customer == null)
            {
                return NotFound(new { message = "Không tìm thấy khách hàng cần sửa!" });
            }

            var validationError = ValidateCustomerInput(updateCustomer);
            if (validationError != null)
            {
                return BadRequest(new { message = validationError });
            }

            var normalizedPhone = updateCustomer.PhoneNumber.Trim();

            // Kiểm tra trùng số điện thoại, loại trừ chính khách hàng đang cập nhật
            var duplicatePhone = await _context.Customers
                .AnyAsync(c => c.PhoneNumber == normalizedPhone && c.CustomerId != id);

            if (duplicatePhone)
            {
                return Conflict(new { message = "Số điện thoại này đã tồn tại ở một khách hàng khác!" });
            }

            customer.CustomerName = updateCustomer.CustomerName.Trim();
            customer.PhoneNumber = normalizedPhone;
            customer.Address = string.IsNullOrWhiteSpace(updateCustomer.Address) ? null : updateCustomer.Address.Trim();
            customer.RewardPoints = updateCustomer.RewardPoints;
            customer.MembershipRank = string.IsNullOrWhiteSpace(updateCustomer.MembershipRank)
                ? "Chuẩn"
                : updateCustomer.MembershipRank.Trim();

            await _context.SaveChangesAsync();
            return NoContent();
        }

        // 6. DELETE: Chỉ tài khoản có Role = Admin mới được phép xóa khách hàng (DELETE /api/customers/{id})
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var customer = await _context.Customers.FindAsync(id);
            if (customer == null)
            {
                return NotFound(new { message = "Không tìm thấy khách hàng cần xóa!" });
            }

            // Kiểm tra ràng buộc khóa ngoại Restrict: không xóa khách hàng đã phát sinh hóa đơn
            var hasOrders = await _context.Orders.AnyAsync(o => o.CustomerId == id);
            if (hasOrders)
            {
                return Conflict(new { message = "Không thể xóa khách hàng này vì đã có hóa đơn mua hàng liên kết!" });
            }

            _context.Customers.Remove(customer);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        // Hàm phụ trợ: Kiểm tra nghiệp vụ đầu vào của Customer theo quy tắc Entity
        private static string? ValidateCustomerInput(Customer input)
        {
            if (input == null)
            {
                return "Dữ liệu khách hàng không hợp lệ!";
            }

            var name = input.CustomerName?.Trim() ?? string.Empty;
            if (string.IsNullOrEmpty(name))
            {
                return "Họ và tên khách hàng không được để trống!";
            }

            if (name.Length > 100)
            {
                return "Tên khách hàng không được vượt quá 100 ký tự!";
            }

            var phone = input.PhoneNumber?.Trim() ?? string.Empty;
            if (string.IsNullOrEmpty(phone))
            {
                return "Số điện thoại không được để trống!";
            }

            if (!PhoneRegex.IsMatch(phone))
            {
                return "Số điện thoại phải gồm 10 chữ số và bắt đầu bằng số 0!";
            }

            if (!string.IsNullOrEmpty(input.Address) && input.Address.Trim().Length > 200)
            {
                return "Địa chỉ không được vượt quá 200 ký tự!";
            }

            if (input.RewardPoints < 0)
            {
                return "Điểm tích lũy không được âm!";
            }

            var rank = string.IsNullOrWhiteSpace(input.MembershipRank) ? "Chuẩn" : input.MembershipRank.Trim();
            if (!AllowedRanks.Contains(rank))
            {
                return "Hạng thẻ thành viên chỉ chấp nhận: Chuẩn, Bạc, Vàng hoặc Bạch Kim!";
            }

            return null;
        }
    }
}
