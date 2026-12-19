using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers
{
    [Route("api/[controller]")] // Định tuyến cơ sở: /api/products
    [ApiController]
    [Authorize(Roles = "Admin,Cashier,Warehouse")]
    public class ProductsController : ControllerBase
    {
        private readonly SupermarketDbContext _context;

        public ProductsController(SupermarketDbContext context)
        {
            _context = context;
        }

        // 1. READ: Lấy danh sách toàn bộ sản phẩm từ MariaDB (GET /api/products)
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var products = await _context.Products
                .AsNoTracking()
                .Include(p => p.Category)
                .OrderBy(p => p.ProductId)
                .ToListAsync();

            return Ok(products);
        }

        // 2. READ: Lấy chi tiết một sản phẩm theo ID (GET /api/products/{id})
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var product = await _context.Products
                .AsNoTracking()
                .Include(p => p.Category)
                .FirstOrDefaultAsync(p => p.ProductId == id);

            if (product == null)
            {
                return NotFound(new { message = "Không tìm thấy sản phẩm!" });
            }

            return Ok(product);
        }

        // 3. SEARCH: Tìm kiếm sản phẩm theo Tên hoặc Barcode (GET /api/products/search?keyword=...)
        [HttpGet("search")]
        public async Task<IActionResult> Search([FromQuery] string? keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
            {
                return BadRequest(new { message = "Vui lòng nhập tên sản phẩm hoặc mã vạch cần tìm!" });
            }

            var trimmedKeyword = keyword.Trim();
            var result = await _context.Products
                .AsNoTracking()
                .Include(p => p.Category)
                .Where(p => p.ProductName.Contains(trimmedKeyword) || p.Barcode.Contains(trimmedKeyword))
                .OrderBy(p => p.ProductId)
                .ToListAsync();

            return Ok(result);
        }

        // 4. FILTER: Lọc sản phẩm theo CategoryId (GET /api/products/category/{categoryId})
        [HttpGet("category/{categoryId}")]
        public async Task<IActionResult> GetByCategory(int categoryId)
        {
            var categoryExists = await _context.Categories.AnyAsync(c => c.CategoryId == categoryId);
            if (!categoryExists)
            {
                return NotFound(new { message = "Không tìm thấy nhóm hàng!" });
            }

            var products = await _context.Products
                .AsNoTracking()
                .Include(p => p.Category)
                .Where(p => p.CategoryId == categoryId)
                .OrderBy(p => p.ProductId)
                .ToListAsync();

            return Ok(products);
        }

        // 4b. READ BY BARCODE: Tra cứu chính xác sản phẩm theo mã vạch (GET /api/products/barcode/{barcode})
        [HttpGet("barcode/{barcode}")]
        [Authorize(Roles = "Admin,Cashier,Warehouse")]
        public async Task<IActionResult> GetByBarcode(string barcode)
        {
            var normalized = barcode?.Trim() ?? string.Empty;
            if (string.IsNullOrEmpty(normalized))
            {
                return BadRequest(new { message = "Vui lòng nhập mã vạch cần tra cứu!" });
            }

            var product = await _context.Products
                .AsNoTracking()
                .Include(p => p.Category)
                .FirstOrDefaultAsync(p => p.Barcode == normalized);

            if (product == null)
            {
                return NotFound(new { message = "Không tìm thấy sản phẩm với mã vạch này!" });
            }

            return Ok(product);
        }

        // 5. CREATE: Thêm sản phẩm mới vào MariaDB (POST /api/products)
        [HttpPost]
        [Authorize(Roles = "Admin,Warehouse")]
        public async Task<IActionResult> Create([FromBody] Product newProduct)
        {
            var validationError = ValidateProductInput(newProduct);
            if (validationError != null)
            {
                return BadRequest(new { message = validationError });
            }

            var normalizedBarcode = newProduct.Barcode.Trim();

            // Kiểm tra CategoryId tồn tại
            var categoryExists = await _context.Categories.AnyAsync(c => c.CategoryId == newProduct.CategoryId);
            if (!categoryExists)
            {
                return BadRequest(new { message = "Nhóm hàng (CategoryId) không tồn tại trong hệ thống!" });
            }

            // Kiểm tra Barcode duy nhất
            var barcodeExists = await _context.Products.AnyAsync(p => p.Barcode == normalizedBarcode);
            if (barcodeExists)
            {
                return Conflict(new { message = "Mã vạch (Barcode) này đã tồn tại trong hệ thống!" });
            }

            newProduct.ProductId = 0; // Đảm bảo MariaDB tự sinh AUTO_INCREMENT
            newProduct.Barcode = normalizedBarcode;
            newProduct.ProductName = newProduct.ProductName.Trim();
            newProduct.Category = null; // Tránh EF Core vô tình gắn thực thể Category từ payload

            _context.Products.Add(newProduct);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = newProduct.ProductId }, newProduct);
        }

        // 6. UPDATE: Cập nhật thông tin sản phẩm trong MariaDB (PUT /api/products/{id})
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin,Warehouse")]
        public async Task<IActionResult> Update(int id, [FromBody] Product updateProduct)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null)
            {
                return NotFound(new { message = "Không tìm thấy sản phẩm cần sửa!" });
            }

            var validationError = ValidateProductInput(updateProduct);
            if (validationError != null)
            {
                return BadRequest(new { message = validationError });
            }

            var normalizedBarcode = updateProduct.Barcode.Trim();

            // Kiểm tra CategoryId tồn tại
            var categoryExists = await _context.Categories.AnyAsync(c => c.CategoryId == updateProduct.CategoryId);
            if (!categoryExists)
            {
                return BadRequest(new { message = "Nhóm hàng (CategoryId) không tồn tại trong hệ thống!" });
            }

            // Kiểm tra trùng Barcode, loại trừ chính sản phẩm đang sửa
            var duplicateBarcode = await _context.Products
                .AnyAsync(p => p.Barcode == normalizedBarcode && p.ProductId != id);
            if (duplicateBarcode)
            {
                return Conflict(new { message = "Mã vạch (Barcode) này đã thuộc về một sản phẩm khác!" });
            }

            product.Barcode = normalizedBarcode;
            product.ProductName = updateProduct.ProductName.Trim();
            product.Price = updateProduct.Price;
            product.StockQuantity = updateProduct.StockQuantity;
            product.CategoryId = updateProduct.CategoryId;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        // 7. DELETE: Chỉ Admin mới được phép xóa sản phẩm (DELETE /api/products/{id})
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null)
            {
                return NotFound(new { message = "Không tìm thấy sản phẩm cần xóa!" });
            }

            // Kiểm tra ràng buộc khóa ngoại Restrict: không cho xóa sản phẩm đã xuất hiện trong OrderDetails
            var hasOrderDetails = await _context.OrderDetails.AnyAsync(od => od.ProductId == id);
            if (hasOrderDetails)
            {
                return Conflict(new { message = "Không thể xóa sản phẩm này vì đã xuất hiện trong chi tiết hóa đơn!" });
            }

            _context.Products.Remove(product);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        private static string? ValidateProductInput(Product input)
        {
            if (input == null)
            {
                return "Dữ liệu sản phẩm không hợp lệ!";
            }

            var barcode = input.Barcode?.Trim() ?? string.Empty;
            if (string.IsNullOrEmpty(barcode))
            {
                return "Mã vạch sản phẩm không được trống!";
            }

            if (barcode.Length > 50)
            {
                return "Mã vạch sản phẩm không được vượt quá 50 ký tự!";
            }

            var name = input.ProductName?.Trim() ?? string.Empty;
            if (string.IsNullOrEmpty(name))
            {
                return "Tên sản phẩm không được trống!";
            }

            if (name.Length > 150)
            {
                return "Tên sản phẩm không được vượt quá 150 ký tự!";
            }

            if (input.Price < 0)
            {
                return "Giá bán sản phẩm không được âm!";
            }

            if (input.StockQuantity < 0)
            {
                return "Số lượng tồn kho không được âm!";
            }

            if (input.CategoryId <= 0)
            {
                return "Mã nhóm hàng (CategoryId) không hợp lệ!";
            }

            return null;
        }
    }
}
