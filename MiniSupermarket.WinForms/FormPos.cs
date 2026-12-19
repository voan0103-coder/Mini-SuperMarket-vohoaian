using System.ComponentModel;
using System.Net.Http.Json;
using System.Text.Json;

namespace MiniSupermarket.WinForms
{
    public partial class FormPos : Form
    {
        private List<ProductApiDto> _allProducts = new();
        private readonly BindingList<PosCartItem> _cartItems = new();
        private bool _isCheckingOut = false;

        public FormPos()
        {
            InitializeComponent();
        }

        private HttpClient GetAuthenticatedClient()
        {
            return ApiClientService.CreateAuthenticatedClient();
        }

        private async void FormPos_Load(object sender, EventArgs e)
        {
            this.Text = $"Bán hàng (POS) - Family Fresh | {SessionManager.CurrentUsername} [{SessionManager.CurrentRole}]";

            cboPaymentMethod.Items.Clear();
            cboPaymentMethod.Items.AddRange(new object[] { "Tiền mặt", "Chuyển khoản", "Thẻ", "Ví MoMo" });
            cboPaymentMethod.SelectedIndex = 0;

            dgvCart.DataSource = _cartItems;
            FormatCartGrid();

            await LoadProductsAsync();
            await LoadCustomersAsync();
            RecalculateTotals();
        }

        private async Task LoadProductsAsync()
        {
            try
            {
                using var client = GetAuthenticatedClient();
                var response = await client.GetAsync("products");
                if (response.IsSuccessStatusCode)
                {
                    _allProducts = await response.Content.ReadFromJsonAsync<List<ProductApiDto>>() ?? new List<ProductApiDto>();
                    BindProductsGrid(_allProducts);
                }
                else
                {
                    string err = await ApiClientService.GetFriendlyErrorMessageAsync(response, "Không thể tải danh sách sản phẩm!");
                    MessageBox.Show(err, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (TaskCanceledException)
            {
                MessageBox.Show("Hết thời gian chờ kết nối API (Timeout).", "Lỗi kết nối", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (HttpRequestException)
            {
                MessageBox.Show("Không thể kết nối đến Backend API (https://localhost:7246).", "Lỗi kết nối", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi hệ thống: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task LoadCustomersAsync()
        {
            try
            {
                using var client = GetAuthenticatedClient();
                var response = await client.GetAsync("customers");
                if (response.IsSuccessStatusCode)
                {
                    var customers = await response.Content.ReadFromJsonAsync<List<CustomerDto>>() ?? new List<CustomerDto>();
                    var options = new List<CustomerLookupItem>
                    {
                        new CustomerLookupItem { CustomerId = null, DisplayName = "Khách vãng lai (Không tích điểm)" }
                    };
                    options.AddRange(customers.Select(c => new CustomerLookupItem
                    {
                        CustomerId = c.CustomerId,
                        DisplayName = $"{c.CustomerName} - {c.PhoneNumber} ({c.MembershipRank})"
                    }));

                    cboCustomer.DataSource = null;
                    cboCustomer.DisplayMember = "DisplayName";
                    cboCustomer.ValueMember = "CustomerId";
                    cboCustomer.DataSource = options;
                    cboCustomer.SelectedIndex = 0;
                }
            }
            catch
            {
                // Nếu tải khách hàng thất bại vẫn cho phép bán khách vãng lai
                cboCustomer.DataSource = new List<CustomerLookupItem>
                {
                    new CustomerLookupItem { CustomerId = null, DisplayName = "Khách vãng lai" }
                };
            }
        }

        private void BindProductsGrid(List<ProductApiDto> products)
        {
            var rows = products.Select(p => new ProductGridRow
            {
                ProductId = p.ProductId,
                Barcode = p.Barcode,
                ProductName = p.ProductName,
                CategoryName = p.Category?.CategoryName ?? string.Empty,
                Price = p.Price,
                StockQuantity = p.StockQuantity,
                CategoryId = p.CategoryId
            }).ToList();

            dgvProducts.DataSource = rows;
            if (dgvProducts.Columns["ProductId"] != null) dgvProducts.Columns["ProductId"]!.HeaderText = "ID";
            if (dgvProducts.Columns["Barcode"] != null) dgvProducts.Columns["Barcode"]!.HeaderText = "Mã vạch";
            if (dgvProducts.Columns["ProductName"] != null) dgvProducts.Columns["ProductName"]!.HeaderText = "Tên sản phẩm";
            if (dgvProducts.Columns["CategoryName"] != null) dgvProducts.Columns["CategoryName"]!.HeaderText = "Nhóm hàng";
            if (dgvProducts.Columns["Price"] != null)
            {
                dgvProducts.Columns["Price"]!.HeaderText = "Đơn giá";
                dgvProducts.Columns["Price"]!.DefaultCellStyle.Format = "N0";
            }
            if (dgvProducts.Columns["StockQuantity"] != null) dgvProducts.Columns["StockQuantity"]!.HeaderText = "Tồn kho";
            if (dgvProducts.Columns["CategoryId"] != null) dgvProducts.Columns["CategoryId"]!.Visible = false;
        }

        private void FormatCartGrid()
        {
            if (dgvCart.Columns["ProductId"] != null) dgvCart.Columns["ProductId"]!.Visible = false;
            if (dgvCart.Columns["AvailableStock"] != null) dgvCart.Columns["AvailableStock"]!.Visible = false;
            if (dgvCart.Columns["Barcode"] != null) dgvCart.Columns["Barcode"]!.HeaderText = "Mã vạch";
            if (dgvCart.Columns["ProductName"] != null) dgvCart.Columns["ProductName"]!.HeaderText = "Sản phẩm";
            if (dgvCart.Columns["Quantity"] != null) dgvCart.Columns["Quantity"]!.HeaderText = "SL";
            if (dgvCart.Columns["UnitPrice"] != null)
            {
                dgvCart.Columns["UnitPrice"]!.HeaderText = "Đơn giá";
                dgvCart.Columns["UnitPrice"]!.DefaultCellStyle.Format = "N0";
            }
            if (dgvCart.Columns["LineTotal"] != null)
            {
                dgvCart.Columns["LineTotal"]!.HeaderText = "Thành tiền";
                dgvCart.Columns["LineTotal"]!.DefaultCellStyle.Format = "N0";
            }
        }

        private async void btnSearchProduct_Click(object sender, EventArgs e)
        {
            string kw = txtProductSearch.Text.Trim();
            if (string.IsNullOrEmpty(kw))
            {
                await LoadProductsAsync();
                return;
            }

            try
            {
                using var client = GetAuthenticatedClient();
                var response = await client.GetAsync($"products/search?keyword={Uri.EscapeDataString(kw)}");
                if (response.IsSuccessStatusCode)
                {
                    var found = await response.Content.ReadFromJsonAsync<List<ProductApiDto>>() ?? new List<ProductApiDto>();
                    BindProductsGrid(found);
                }
                else
                {
                    string err = await ApiClientService.GetFriendlyErrorMessageAsync(response, "Không tìm thấy sản phẩm!");
                    MessageBox.Show(err, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (TaskCanceledException)
            {
                MessageBox.Show("Hết thời gian chờ kết nối API (Timeout).", "Lỗi kết nối", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (HttpRequestException)
            {
                MessageBox.Show("Không thể kết nối đến Backend API (https://localhost:7246).", "Lỗi kết nối", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi hệ thống: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnRefreshProducts_Click(object sender, EventArgs e)
        {
            txtProductSearch.Clear();
            await LoadProductsAsync();
        }

        private void btnAddToCart_Click(object sender, EventArgs e)
        {
            if (dgvProducts.CurrentRow?.DataBoundItem is not ProductGridRow selected)
            {
                MessageBox.Show("Vui lòng chọn một sản phẩm để thêm vào giỏ!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int qtyToAdd = (int)nudQuantity.Value;
            if (qtyToAdd <= 0)
            {
                MessageBox.Show("Số lượng phải lớn hơn 0!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var existing = _cartItems.FirstOrDefault(x => x.ProductId == selected.ProductId);
            int currentQtyInCart = existing?.Quantity ?? 0;
            if (currentQtyInCart + qtyToAdd > selected.StockQuantity)
            {
                MessageBox.Show($"Sản phẩm '{selected.ProductName}' chỉ còn {selected.StockQuantity} trong kho!", "Vượt tồn kho", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (existing != null)
            {
                existing.Quantity += qtyToAdd;
                existing.AvailableStock = selected.StockQuantity;
                _cartItems.ResetBindings();
            }
            else
            {
                _cartItems.Add(new PosCartItem
                {
                    ProductId = selected.ProductId,
                    Barcode = selected.Barcode,
                    ProductName = selected.ProductName,
                    UnitPrice = selected.Price,
                    Quantity = qtyToAdd,
                    AvailableStock = selected.StockQuantity
                });
            }

            nudQuantity.Value = 1;
            FormatCartGrid();
            RecalculateTotals();
        }

        private void btnIncreaseQty_Click(object sender, EventArgs e)
        {
            if (dgvCart.CurrentRow?.DataBoundItem is not PosCartItem item) return;

            if (item.Quantity + 1 > item.AvailableStock)
            {
                MessageBox.Show($"Đã đạt tối đa tồn kho ({item.AvailableStock}) cho sản phẩm '{item.ProductName}'!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            item.Quantity++;
            _cartItems.ResetBindings();
            RecalculateTotals();
        }

        private void btnDecreaseQty_Click(object sender, EventArgs e)
        {
            if (dgvCart.CurrentRow?.DataBoundItem is not PosCartItem item) return;

            if (item.Quantity > 1)
            {
                item.Quantity--;
                _cartItems.ResetBindings();
            }
            else
            {
                _cartItems.Remove(item);
            }
            RecalculateTotals();
        }

        private void btnRemoveItem_Click(object sender, EventArgs e)
        {
            if (dgvCart.CurrentRow?.DataBoundItem is not PosCartItem item) return;
            _cartItems.Remove(item);
            RecalculateTotals();
        }

        private void btnClearCart_Click(object sender, EventArgs e)
        {
            if (_cartItems.Count == 0) return;
            if (MessageBox.Show("Xóa toàn bộ sản phẩm trong giỏ hàng?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                _cartItems.Clear();
                txtDiscount.Text = "0";
                RecalculateTotals();
            }
        }

        private void txtDiscount_TextChanged(object sender, EventArgs e)
        {
            RecalculateTotals();
        }

        private void RecalculateTotals()
        {
            decimal subTotal = _cartItems.Sum(x => x.LineTotal);
            decimal discount = 0m;
            if (!string.IsNullOrWhiteSpace(txtDiscount.Text))
            {
                decimal.TryParse(txtDiscount.Text.Trim(), out discount);
            }

            if (discount < 0m) discount = 0m;
            decimal total = subTotal - discount;
            if (total < 0m) total = 0m;

            lblSubTotalValue.Text = $"{subTotal:N0} đ";
            lblDiscountValue.Text = $"{discount:N0} đ";
            lblTotalValue.Text = $"{total:N0} đ";
        }

        private async void btnCheckout_Click(object sender, EventArgs e)
        {
            if (_isCheckingOut) return;

            if (_cartItems.Count == 0)
            {
                MessageBox.Show("Giỏ hàng đang trống! Vui lòng thêm sản phẩm trước khi thanh toán.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(string.IsNullOrWhiteSpace(txtDiscount.Text) ? "0" : txtDiscount.Text.Trim(), out decimal orderDiscount) || orderDiscount < 0m)
            {
                MessageBox.Show("Số tiền giảm giá phải là số không âm hợp lệ!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal subTotal = _cartItems.Sum(x => x.LineTotal);
            if (orderDiscount > subTotal)
            {
                MessageBox.Show($"Số tiền giảm giá ({orderDiscount:N0} đ) không được vượt quá tạm tính ({subTotal:N0} đ)!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int? customerId = (cboCustomer.SelectedItem as CustomerLookupItem)?.CustomerId;
            string paymentMethod = cboPaymentMethod.SelectedItem?.ToString() ?? "Tiền mặt";

            var payload = new
            {
                CustomerId = customerId,
                DiscountAmount = orderDiscount,
                PaymentMethod = paymentMethod,
                Items = _cartItems.Select(i => new
                {
                    i.ProductId,
                    i.Quantity,
                    DiscountAmount = 0m
                }).ToList()
            };

            _isCheckingOut = true;
            btnCheckout.Enabled = false;
            btnCheckout.Text = "Đang xử lý...";

            try
            {
                using var client = GetAuthenticatedClient();
                var response = await client.PostAsJsonAsync("orders", payload);

                if (response.IsSuccessStatusCode)
                {
                    string rawJson = await response.Content.ReadAsStringAsync();
                    string orderCode = "(Đã tạo)";
                    decimal totalAmount = subTotal - orderDiscount;

                    try
                    {
                        using var doc = JsonDocument.Parse(rawJson);
                        if (doc.RootElement.TryGetProperty("orderCode", out var codeProp))
                            orderCode = codeProp.GetString() ?? orderCode;
                        if (doc.RootElement.TryGetProperty("totalAmount", out var totalProp))
                            totalAmount = totalProp.GetDecimal();
                    }
                    catch { }

                    MessageBox.Show(
                        $"Thanh toán thành công!\n\nMã hóa đơn: {orderCode}\nTổng thanh toán: {totalAmount:N0} đ\nPhương thức: {paymentMethod}",
                        "Hóa đơn đã lưu",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    // Xóa giỏ hàng và làm mới tồn kho từ MariaDB sau khi lập hóa đơn thành công
                    _cartItems.Clear();
                    txtDiscount.Text = "0";
                    if (cboCustomer.Items.Count > 0) cboCustomer.SelectedIndex = 0;
                    RecalculateTotals();
                    await LoadProductsAsync();
                }
                else
                {
                    // Giữ nguyên giỏ hàng khi thanh toán thất bại để thu ngân điều chỉnh
                    string err = await ApiClientService.GetFriendlyErrorMessageAsync(response, "Lập hóa đơn thất bại!");
                    MessageBox.Show(err, "Thanh toán thất bại", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (TaskCanceledException)
            {
                MessageBox.Show("Hết thời gian chờ phản hồi từ Server (Timeout). Giỏ hàng vẫn được giữ nguyên.", "Lỗi kết nối", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (HttpRequestException)
            {
                MessageBox.Show("Không thể kết nối đến Backend API (https://localhost:7246). Giỏ hàng vẫn được giữ nguyên.", "Lỗi kết nối", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi hệ thống: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _isCheckingOut = false;
                btnCheckout.Enabled = true;
                btnCheckout.Text = "THANH TOÁN & LẬP HÓA ĐƠN";
            }
        }
    }

    public class PosCartItem
    {
        public int ProductId { get; set; }
        public string Barcode { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public decimal UnitPrice { get; set; }
        public int Quantity { get; set; }
        public int AvailableStock { get; set; }
        public decimal LineTotal => UnitPrice * Quantity;
    }

    public class CustomerLookupItem
    {
        public int? CustomerId { get; set; }
        public string DisplayName { get; set; } = string.Empty;
    }
}
