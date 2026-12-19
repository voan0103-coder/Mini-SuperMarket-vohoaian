using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers
{
    [Route("api/[controller]")] // Định tuyến cơ sở: /api/orders
    [ApiController]
    [Authorize(Roles = "Admin,Cashier")]
    public class OrdersController : ControllerBase
    {
        private static readonly string[] AllowedPaymentMethods =
        {
            "Tiền mặt", "Chuyển khoản", "Thẻ", "Ví MoMo"
        };

        private readonly SupermarketDbContext _context;

        public OrdersController(SupermarketDbContext context)
        {
            _context = context;
        }

        // 1. READ: Lấy danh sách hóa đơn (GET /api/orders)
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var orders = await _context.Orders
                .AsNoTracking()
                .Include(o => o.Customer)
                .Include(o => o.User)
                .Include(o => o.OrderDetails)
                .OrderByDescending(o => o.OrderDate)
                .ThenByDescending(o => o.OrderId)
                .Select(o => new
                {
                    o.OrderId,
                    o.OrderCode,
                    o.OrderDate,
                    o.CustomerId,
                    CustomerName = o.Customer != null ? o.Customer.CustomerName : "Khách vãng lai",
                    CustomerPhone = o.Customer != null ? o.Customer.PhoneNumber : null,
                    o.UserId,
                    CashierName = o.User != null ? o.User.FullName : string.Empty,
                    CashierUsername = o.User != null ? o.User.Username : string.Empty,
                    o.SubTotal,
                    o.DiscountAmount,
                    o.TotalAmount,
                    o.PaymentMethod,
                    o.Status,
                    ItemCount = o.OrderDetails.Count
                })
                .ToListAsync();

            return Ok(orders);
        }

        // 2. READ: Lấy chi tiết một hóa đơn kèm danh sách mặt hàng (GET /api/orders/{id})
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var order = await _context.Orders
                .AsNoTracking()
                .Include(o => o.Customer)
                .Include(o => o.User)
                .Include(o => o.OrderDetails)
                    .ThenInclude(od => od.Product)
                .FirstOrDefaultAsync(o => o.OrderId == id);

            if (order == null)
            {
                return NotFound(new { message = "Không tìm thấy hóa đơn!" });
            }

            return Ok(new
            {
                order.OrderId,
                order.OrderCode,
                order.OrderDate,
                order.CustomerId,
                CustomerName = order.Customer != null ? order.Customer.CustomerName : "Khách vãng lai",
                CustomerPhone = order.Customer != null ? order.Customer.PhoneNumber : null,
                order.UserId,
                CashierName = order.User != null ? order.User.FullName : string.Empty,
                CashierUsername = order.User != null ? order.User.Username : string.Empty,
                order.SubTotal,
                order.DiscountAmount,
                order.TotalAmount,
                order.PaymentMethod,
                order.Status,
                OrderDetails = order.OrderDetails
                    .OrderBy(od => od.OrderDetailId)
                    .Select(od => new
                    {
                        od.OrderDetailId,
                        od.OrderId,
                        od.ProductId,
                        Barcode = od.Product != null ? od.Product.Barcode : string.Empty,
                        ProductName = od.Product != null ? od.Product.ProductName : string.Empty,
                        od.Quantity,
                        od.UnitPrice,
                        od.DiscountAmount,
                        od.LineTotal
                    })
                    .ToList()
            });
        }

        // 3. READ DETAILS: Xem chi tiết các mặt hàng của một hóa đơn (GET /api/orders/{id}/details)
        [HttpGet("{id}/details")]
        public async Task<IActionResult> GetDetails(int id)
        {
            var orderExists = await _context.Orders.AnyAsync(o => o.OrderId == id);
            if (!orderExists)
            {
                return NotFound(new { message = "Không tìm thấy hóa đơn!" });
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
                    ProductName = od.Product != null ? od.Product.ProductName : string.Empty,
                    od.Quantity,
                    od.UnitPrice,
                    od.DiscountAmount,
                    od.LineTotal
                })
                .ToListAsync();

            return Ok(details);
        }

        // 4. SEARCH & FILTER: Tìm hóa đơn theo mã, khách hàng, khoảng thời gian, trạng thái (GET /api/orders/search)
        [HttpGet("search")]
        public async Task<IActionResult> Search(
            [FromQuery] string? keyword,
            [FromQuery] DateTime? fromDate,
            [FromQuery] DateTime? toDate,
            [FromQuery] string? status)
        {
            var query = _context.Orders
                .AsNoTracking()
                .Include(o => o.Customer)
                .Include(o => o.User)
                .Include(o => o.OrderDetails)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                var kw = keyword.Trim();
                query = query.Where(o =>
                    o.OrderCode.Contains(kw) ||
                    (o.Customer != null && (o.Customer.CustomerName.Contains(kw) || o.Customer.PhoneNumber.Contains(kw))) ||
                    (o.User != null && (o.User.FullName.Contains(kw) || o.User.Username.Contains(kw))));
            }

            if (fromDate.HasValue)
            {
                var start = fromDate.Value.Date;
                query = query.Where(o => o.OrderDate >= start);
            }

            if (toDate.HasValue)
            {
                var endExclusive = toDate.Value.Date.AddDays(1);
                query = query.Where(o => o.OrderDate < endExclusive);
            }

            if (!string.IsNullOrWhiteSpace(status))
            {
                var st = status.Trim();
                query = query.Where(o => o.Status == st);
            }

            var orders = await query
                .OrderByDescending(o => o.OrderDate)
                .ThenByDescending(o => o.OrderId)
                .Select(o => new
                {
                    o.OrderId,
                    o.OrderCode,
                    o.OrderDate,
                    o.CustomerId,
                    CustomerName = o.Customer != null ? o.Customer.CustomerName : "Khách vãng lai",
                    CustomerPhone = o.Customer != null ? o.Customer.PhoneNumber : null,
                    o.UserId,
                    CashierName = o.User != null ? o.User.FullName : string.Empty,
                    CashierUsername = o.User != null ? o.User.Username : string.Empty,
                    o.SubTotal,
                    o.DiscountAmount,
                    o.TotalAmount,
                    o.PaymentMethod,
                    o.Status,
                    ItemCount = o.OrderDetails.Count
                })
                .ToListAsync();

            return Ok(orders);
        }

        // 5. CREATE: Lập hóa đơn bán hàng POS với Database Transaction & trừ tồn kho an toàn đồng thời (POST /api/orders)
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateOrderRequestDto? request)
        {
            if (request == null || request.Items == null || request.Items.Count == 0)
            {
                return BadRequest(new { message = "Giỏ hàng không được để trống!" });
            }

            // 1. Lấy UserId trực tiếp từ JWT đã xác thực (tuyệt đối không tin UserId do client tự gửi)
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("userId");
            if (!int.TryParse(userIdClaim, out int currentUserId) || currentUserId <= 0)
            {
                return Unauthorized(new { message = "Không xác định được nhân viên từ JWT Token!" });
            }

            var currentUser = await _context.Users
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.UserId == currentUserId);

            if (currentUser == null || !currentUser.IsActive)
            {
                return Unauthorized(new { message = "Tài khoản nhân viên không tồn tại hoặc đã bị vô hiệu hóa!" });
            }

            // 2. Kiểm tra khách hàng (cho phép CustomerId = null cho khách vãng lai)
            if (request.CustomerId.HasValue)
            {
                if (request.CustomerId.Value <= 0)
                {
                    return BadRequest(new { message = "Mã khách hàng không hợp lệ!" });
                }

                var customerExists = await _context.Customers.AnyAsync(c => c.CustomerId == request.CustomerId.Value);
                if (!customerExists)
                {
                    return BadRequest(new { message = "Khách hàng không tồn tại trong hệ thống!" });
                }
            }

            // 3. Kiểm tra phương thức thanh toán và giảm giá hóa đơn
            var paymentMethod = string.IsNullOrWhiteSpace(request.PaymentMethod)
                ? "Tiền mặt"
                : request.PaymentMethod.Trim();

            if (!AllowedPaymentMethods.Contains(paymentMethod))
            {
                return BadRequest(new { message = "Phương thức thanh toán không hợp lệ! Chỉ chấp nhận: Tiền mặt, Chuyển khoản, Thẻ, Ví MoMo." });
            }

            if (request.DiscountAmount < 0m)
            {
                return BadRequest(new { message = "Số tiền giảm giá hóa đơn không được âm!" });
            }

            // 4. Kiểm tra từng dòng giỏ hàng và gộp các ProductId trùng nhau (sắp xếp theo ProductId để tránh deadlock)
            foreach (var rawItem in request.Items)
            {
                if (rawItem.ProductId <= 0)
                {
                    return BadRequest(new { message = "Mã sản phẩm không hợp lệ!" });
                }

                if (rawItem.Quantity <= 0)
                {
                    return BadRequest(new { message = "Số lượng sản phẩm bán phải lớn hơn 0!" });
                }

                if (rawItem.DiscountAmount < 0m)
                {
                    return BadRequest(new { message = "Số tiền giảm giá trên dòng sản phẩm không được âm!" });
                }
            }

            var mergedItems = request.Items
                .GroupBy(i => i.ProductId)
                .OrderBy(g => g.Key)
                .Select(g => new
                {
                    ProductId = g.Key,
                    Quantity = g.Sum(x => x.Quantity),
                    DiscountAmount = g.Sum(x => x.DiscountAmount)
                })
                .ToList();

            var productIds = mergedItems.Select(i => i.ProductId).ToList();

            // 5. Thực thi toàn bộ nghiệp vụ lập hóa đơn trong một Database Transaction
            await using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var productsMap = await _context.Products
                    .AsNoTracking()
                    .Where(p => productIds.Contains(p.ProductId))
                    .ToDictionaryAsync(p => p.ProductId);

                foreach (var item in mergedItems)
                {
                    if (!productsMap.ContainsKey(item.ProductId))
                    {
                        await transaction.RollbackAsync();
                        return BadRequest(new { message = $"Sản phẩm có mã ID = {item.ProductId} không tồn tại!" });
                    }
                }

                decimal subTotal = 0m;
                decimal totalItemDiscount = 0m;
                var orderDetails = new List<OrderDetail>(mergedItems.Count);

                foreach (var item in mergedItems)
                {
                    var product = productsMap[item.ProductId];

                    // Trừ tồn kho nguyên tử (atomic) trên MariaDB để chống bán âm kho khi nhiều thu ngân bán đồng thời
                    var affectedRows = await _context.Database.ExecuteSqlInterpolatedAsync(
                        $"UPDATE Products SET StockQuantity = StockQuantity - {item.Quantity} WHERE ProductId = {item.ProductId} AND StockQuantity >= {item.Quantity}");

                    if (affectedRows == 0)
                    {
                        await transaction.RollbackAsync();
                        return Conflict(new
                        {
                            message = $"Sản phẩm '{product.ProductName}' không đủ tồn kho để bán {item.Quantity} sản phẩm!"
                        });
                    }

                    // Luôn lấy giá bán thực tế từ Database và tính tiền bằng decimal
                    decimal unitPrice = product.Price;
                    decimal lineGross = unitPrice * item.Quantity;

                    if (item.DiscountAmount > lineGross)
                    {
                        await transaction.RollbackAsync();
                        return BadRequest(new
                        {
                            message = $"Giảm giá cho sản phẩm '{product.ProductName}' không được vượt quá thành tiền ({lineGross:N0} đ)!"
                        });
                    }

                    decimal lineTotal = lineGross - item.DiscountAmount;
                    subTotal += lineGross;
                    totalItemDiscount += item.DiscountAmount;

                    orderDetails.Add(new OrderDetail
                    {
                        ProductId = item.ProductId,
                        Quantity = item.Quantity,
                        UnitPrice = unitPrice,
                        DiscountAmount = item.DiscountAmount,
                        LineTotal = lineTotal
                    });
                }

                // Kiểm tra tổng giảm giá (không tính trùng và không để tổng tiền âm)
                decimal totalDiscount = totalItemDiscount + request.DiscountAmount;
                if (totalDiscount > subTotal)
                {
                    await transaction.RollbackAsync();
                    return BadRequest(new
                    {
                        message = $"Tổng giảm giá ({totalDiscount:N0} đ) không được vượt quá tạm tính ({subTotal:N0} đ)!"
                    });
                }

                decimal totalAmount = subTotal - totalDiscount;

                // Sinh mã hóa đơn duy nhất, an toàn đồng thời (tối đa 30 ký tự)
                string orderCode = $"HD{DateTime.Now:yyyyMMddHHmmss}{Guid.NewGuid().ToString("N")[..4].ToUpperInvariant()}";

                var order = new Order
                {
                    OrderCode = orderCode,
                    CustomerId = request.CustomerId,
                    UserId = currentUserId,
                    OrderDate = DateTime.Now,
                    SubTotal = subTotal,
                    DiscountAmount = totalDiscount,
                    TotalAmount = totalAmount,
                    PaymentMethod = paymentMethod,
                    Status = "Completed",
                    OrderDetails = orderDetails
                };

                _context.Orders.Add(order);
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return CreatedAtAction(nameof(GetById), new { id = order.OrderId }, new
                {
                    order.OrderId,
                    order.OrderCode,
                    order.OrderDate,
                    order.CustomerId,
                    order.UserId,
                    CashierName = currentUser.FullName,
                    order.SubTotal,
                    order.DiscountAmount,
                    order.TotalAmount,
                    order.PaymentMethod,
                    order.Status,
                    OrderDetails = order.OrderDetails.Select(od => new
                    {
                        od.OrderDetailId,
                        od.ProductId,
                        ProductName = productsMap[od.ProductId].ProductName,
                        od.Quantity,
                        od.UnitPrice,
                        od.DiscountAmount,
                        od.LineTotal
                    }).ToList()
                });
            }
            catch (Exception)
            {
                await transaction.RollbackAsync();
                return StatusCode(500, new { message = "Đã xảy ra lỗi khi lưu hóa đơn. Giao dịch đã được hoàn tác an toàn." });
            }
        }

        // 6. CANCEL: Hủy hóa đơn an toàn bằng trạng thái Status = "Cancelled" & hoàn kho (Chỉ Admin, chống hủy 2 lần)
        [HttpPut("{id}/cancel")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Cancel(int id)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                // Chuyển trạng thái nguyên tử để tránh hoàn kho hai lần khi bấm hủy đồng thời
                var updated = await _context.Database.ExecuteSqlInterpolatedAsync(
                    $"UPDATE Orders SET Status = 'Cancelled' WHERE OrderId = {id} AND Status <> 'Cancelled'");

                if (updated == 0)
                {
                    var exists = await _context.Orders.AnyAsync(o => o.OrderId == id);
                    await transaction.RollbackAsync();
                    if (!exists)
                    {
                        return NotFound(new { message = "Không tìm thấy hóa đơn cần hủy!" });
                    }
                    return Conflict(new { message = "Hóa đơn này đã được hủy trước đó!" });
                }

                var details = await _context.OrderDetails
                    .AsNoTracking()
                    .Where(od => od.OrderId == id)
                    .OrderBy(od => od.ProductId)
                    .ToListAsync();

                foreach (var detail in details)
                {
                    await _context.Database.ExecuteSqlInterpolatedAsync(
                        $"UPDATE Products SET StockQuantity = StockQuantity + {detail.Quantity} WHERE ProductId = {detail.ProductId}");
                }

                await transaction.CommitAsync();
                return Ok(new { message = "Hủy hóa đơn và hoàn tồn kho thành công!", orderId = id, status = "Cancelled" });
            }
            catch (Exception)
            {
                await transaction.RollbackAsync();
                return StatusCode(500, new { message = "Không thể hủy hóa đơn. Giao dịch đã được hoàn tác an toàn." });
            }
        }

        // 7. QUICK REPORT: Báo cáo nhanh doanh thu & sản phẩm bán chạy trong ngày (GET /api/orders/quick-report?date=yyyy-MM-dd)
        [HttpGet("quick-report")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetQuickReport([FromQuery] DateTime? date)
        {
            var targetDate = (date ?? DateTime.Today).Date;
            var nextDate = targetDate.AddDays(1);

            var completedOrders = await _context.Orders
                .AsNoTracking()
                .Where(o => o.Status == "Completed" && o.OrderDate >= targetDate && o.OrderDate < nextDate)
                .Select(o => new { o.OrderId, o.TotalAmount })
                .ToListAsync();

            var totalOrders = completedOrders.Count;
            var totalRevenue = completedOrders.Sum(o => o.TotalAmount);
            var bestSeller = "Chưa có dữ liệu";
            var bestSellerQuantity = 0;

            if (totalOrders > 0)
            {
                var orderIds = completedOrders.Select(o => o.OrderId).ToList();
                var topProduct = await _context.OrderDetails
                    .AsNoTracking()
                    .Where(od => orderIds.Contains(od.OrderId))
                    .GroupBy(od => od.ProductId)
                    .Select(g => new
                    {
                        ProductId = g.Key,
                        TotalQuantity = g.Sum(x => x.Quantity)
                    })
                    .OrderByDescending(x => x.TotalQuantity)
                    .ThenBy(x => x.ProductId)
                    .FirstOrDefaultAsync();

                if (topProduct != null)
                {
                    var productName = await _context.Products
                        .AsNoTracking()
                        .Where(p => p.ProductId == topProduct.ProductId)
                        .Select(p => p.ProductName)
                        .FirstOrDefaultAsync();

                    bestSeller = string.IsNullOrWhiteSpace(productName)
                        ? $"Sản phẩm #{topProduct.ProductId}"
                        : productName;
                    bestSellerQuantity = topProduct.TotalQuantity;
                }
            }

            return Ok(new
            {
                date = targetDate.ToString("yyyy-MM-dd"),
                totalOrders,
                totalRevenue,
                bestSeller,
                bestSellerQuantity
            });
        }
    }

    public class CreateOrderRequestDto
    {
        public int? CustomerId { get; set; }
        public decimal DiscountAmount { get; set; } = 0m;
        public string PaymentMethod { get; set; } = "Tiền mặt";
        public List<CreateOrderItemDto> Items { get; set; } = new();
    }

    public class CreateOrderItemDto
    {
        public int ProductId { get; set; }
        public int Quantity { get; set; }
        public decimal DiscountAmount { get; set; } = 0m;
    }
}
