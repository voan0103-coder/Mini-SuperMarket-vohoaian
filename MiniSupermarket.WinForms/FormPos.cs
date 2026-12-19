using System.ComponentModel;
using System.Net.Http.Json;
using System.Text.Json;

namespace MiniSupermarket.WinForms
{
    public partial class FormPos : Form
    {
        private List<ProductApiDto> _allProducts = new();
        private List<CustomerLookupItem> _customerOptions = new();
        private readonly BindingList<PosCartItem> _cartItems = new();
        private bool _isCheckingOut = false;
        private bool _isSyncingCustomer = false;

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
            txtBarcode.Focus();
        }

        private void FormPos_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F9)
            {
                e.Handled = true;
                if (btnCheckout.Enabled && !_isCheckingOut)
                {
                    btnCheckout.PerformClick();
                }
            }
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
            _isSyncingCustomer = true;
            try
            {
                using var client = GetAuthenticatedClient();
                var response = await client.GetAsync("customers");
                if (response.IsSuccessStatusCode)
                {
                    var customers = await response.Content.ReadFromJsonAsync<List<CustomerDto>>() ?? new List<CustomerDto>();
                    _customerOptions = new List<CustomerLookupItem>
                    {
                        new CustomerLookupItem
                        {
                            CustomerId = null,
                            CustomerName = "Khách vãng lai",
                            PhoneNumber = string.Empty,
                            MembershipRank = string.Empty,
                            DisplayName = "Khách vãng lai (Không tích điểm)"
                        }
                    };
                    _customerOptions.AddRange(customers.Select(c => new CustomerLookupItem
                    {
                        CustomerId = c.CustomerId,
                        CustomerName = c.CustomerName,
                        PhoneNumber = c.PhoneNumber,
                        MembershipRank = c.MembershipRank,
                        DisplayName = $"{c.CustomerName} - {c.PhoneNumber} ({c.MembershipRank})"
                    }));

                    BindCustomerComboBox();
                    cboCustomer.SelectedIndex = 0;
                    UpdateCustomerNameLabel(cboCustomer.SelectedItem as CustomerLookupItem);
                }
            }
            catch
            {
                // Nếu tải khách hàng thất bại vẫn cho phép bán khách vãng lai
                _customerOptions = new List<CustomerLookupItem>
                {
                    new CustomerLookupItem
                    {
                        CustomerId = null,
                        CustomerName = "Khách vãng lai",
                        DisplayName = "Khách vãng lai"
                    }
                };
                BindCustomerComboBox();
                cboCustomer.SelectedIndex = 0;
                UpdateCustomerNameLabel(cboCustomer.SelectedItem as CustomerLookupItem);
            }
            finally
            {
                _isSyncingCustomer = false;
            }
        }

        private void BindCustomerComboBox()
        {
            cboCustomer.DataSource = null;
            cboCustomer.DisplayMember = "DisplayName";
            cboCustomer.ValueMember = "CustomerId";
            cboCustomer.DataSource = new List<CustomerLookupItem>(_customerOptions);
        }

        private void UpdateCustomerNameLabel(CustomerLookupItem? item)
        {
            if (item == null || item.CustomerId == null)
            {
                lblCustomerName.Text = "Khách vãng lai";
                lblCustomerName.ForeColor = Color.DimGray;
            }
            else
            {
                lblCustomerName.Text = string.IsNullOrWhiteSpace(item.MembershipRank)
                    ? item.CustomerName
                    : $"{item.CustomerName} ({item.MembershipRank})";
                lblCustomerName.ForeColor = Color.DarkGreen;
            }
        }

        private async void txtBarcode_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter) return;
            e.SuppressKeyPress = true;

            string barcode = txtBarcode.Text.Trim();
            if (string.IsNullOrEmpty(barcode)) return;

            try
            {
                using var client = GetAuthenticatedClient();
                var response = await client.GetAsync($"products/barcode/{Uri.EscapeDataString(barcode)}");
                if (response.IsSuccessStatusCode)
                {
                    var product = await response.Content.ReadFromJsonAsync<ProductApiDto>();
                    if (product != null)
                    {
                        if (AddProductToCart(product.ProductId, product.Barcode, product.ProductName, product.Price, product.StockQuantity, 1))
                        {
                            txtBarcode.Clear();
                            txtBarcode.Focus();
                        }
                    }
                }
                else
                {
                    string err = await ApiClientService.GetFriendlyErrorMessageAsync(response, $"Không tìm thấy sản phẩm có mã vạch '{barcode}'!");
                    MessageBox.Show(err, "Quét mã vạch", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtBarcode.SelectAll();
                    txtBarcode.Focus();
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

        private async void txtCustomerPhone_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter) return;
            e.SuppressKeyPress = true;
            await FindCustomerByPhoneAsync();
        }

        private async void btnFindCustomer_Click(object sender, EventArgs e)
        {
            await FindCustomerByPhoneAsync();
        }

        private async Task FindCustomerByPhoneAsync()
        {
            string phone = txtCustomerPhone.Text.Trim();
            if (string.IsNullOrEmpty(phone))
            {
                _isSyncingCustomer = true;
                if (cboCustomer.Items.Count > 0) cboCustomer.SelectedIndex = 0;
                UpdateCustomerNameLabel(cboCustomer.SelectedItem as CustomerLookupItem);
                _isSyncingCustomer = false;
                return;
            }

            try
            {
                using var client = GetAuthenticatedClient();
                var response = await client.GetAsync($"customers/search?keyword={Uri.EscapeDataString(phone)}");
                if (response.IsSuccessStatusCode)
                {
                    var found = await response.Content.ReadFromJsonAsync<List<CustomerDto>>() ?? new List<CustomerDto>();
                    var matched = found.FirstOrDefault(c => string.Equals(c.PhoneNumber, phone, StringComparison.OrdinalIgnoreCase))
                                  ?? found.FirstOrDefault();

                    if (matched == null)
                    {
                        lblCustomerName.Text = "Không tìm thấy KH!";
                        lblCustomerName.ForeColor = Color.DarkRed;
                        _isSyncingCustomer = true;
                        if (cboCustomer.Items.Count > 0) cboCustomer.SelectedIndex = 0;
                        _isSyncingCustomer = false;
                        return;
                    }

                    _isSyncingCustomer = true;
                    var existingOption = _customerOptions.FirstOrDefault(x => x.CustomerId == matched.CustomerId);
                    if (existingOption == null)
                    {
                        existingOption = new CustomerLookupItem
                        {
                            CustomerId = matched.CustomerId,
                            CustomerName = matched.CustomerName,
                            PhoneNumber = matched.PhoneNumber,
                            MembershipRank = matched.MembershipRank,
                            DisplayName = $"{matched.CustomerName} - {matched.PhoneNumber} ({matched.MembershipRank})"
                        };
                        _customerOptions.Add(existingOption);
                        BindCustomerComboBox();
                    }

                    cboCustomer.SelectedValue = matched.CustomerId;
                    UpdateCustomerNameLabel(existingOption);
                    _isSyncingCustomer = false;
                }
                else
                {
                    string err = await ApiClientService.GetFriendlyErrorMessageAsync(response, "Không thể tra cứu khách hàng!");
                    MessageBox.Show(err, "Tra cứu khách hàng", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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

        private void cboCustomer_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_isSyncingCustomer) return;
            var selected = cboCustomer.SelectedItem as CustomerLookupItem;
            UpdateCustomerNameLabel(selected);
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
            if (AddProductToCart(selected.ProductId, selected.Barcode, selected.ProductName, selected.Price, selected.StockQuantity, qtyToAdd))
            {
                nudQuantity.Value = 1;
            }
        }

        private bool AddProductToCart(int productId, string barcode, string productName, decimal unitPrice, int stockQuantity, int qtyToAdd)
        {
            if (qtyToAdd <= 0)
            {
                MessageBox.Show("Số lượng phải lớn hơn 0!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            var existing = _cartItems.FirstOrDefault(x => x.ProductId == productId);
            int currentQtyInCart = existing?.Quantity ?? 0;
            if (currentQtyInCart + qtyToAdd > stockQuantity)
            {
                MessageBox.Show($"Sản phẩm '{productName}' chỉ còn {stockQuantity} trong kho!", "Vượt tồn kho", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (existing != null)
            {
                existing.Quantity += qtyToAdd;
                existing.AvailableStock = stockQuantity;
                _cartItems.ResetBindings();
            }
            else
            {
                _cartItems.Add(new PosCartItem
                {
                    ProductId = productId,
                    Barcode = barcode,
                    ProductName = productName,
                    UnitPrice = unitPrice,
                    Quantity = qtyToAdd,
                    AvailableStock = stockQuantity
                });
            }

            FormatCartGrid();
            RecalculateTotals();
            return true;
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

        private void txtCashReceived_TextChanged(object sender, EventArgs e)
        {
            RecalculateTotals();
        }

        private void cboPaymentMethod_SelectedIndexChanged(object sender, EventArgs e)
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
            lblTotalAmount.Text = $"{total:N0} đ";

            UpdateChangeDisplay(total);
        }

        private void UpdateChangeDisplay(decimal total)
        {
            string cashText = txtCashReceived.Text.Trim();
            if (string.IsNullOrEmpty(cashText))
            {
                lblChange.Text = "0 đ";
                lblChange.ForeColor = Color.DimGray;
                return;
            }

            if (!decimal.TryParse(cashText, out decimal cashReceived) || cashReceived < 0m)
            {
                lblChange.Text = "Số tiền không hợp lệ!";
                lblChange.ForeColor = Color.Red;
                return;
            }

            if (cashReceived < total)
            {
                lblChange.Text = $"Chưa đủ tiền! (Thiếu {(total - cashReceived):N0} đ)";
                lblChange.ForeColor = Color.Red;
            }
            else
            {
                decimal change = cashReceived - total;
                lblChange.Text = $"{change:N0} đ";
                lblChange.ForeColor = Color.DarkGreen;
            }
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
            decimal expectedTotal = subTotal - orderDiscount;
            decimal? cashReceivedAmount = null;

            if (paymentMethod == "Tiền mặt" && !string.IsNullOrWhiteSpace(txtCashReceived.Text))
            {
                if (!decimal.TryParse(txtCashReceived.Text.Trim(), out decimal cashReceived) || cashReceived < 0m)
                {
                    MessageBox.Show("Số tiền khách đưa không hợp lệ!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtCashReceived.Focus();
                    return;
                }

                if (cashReceived < expectedTotal)
                {
                    MessageBox.Show(
                        $"Chưa đủ tiền!\nTiền khách đưa ({cashReceived:N0} đ) nhỏ hơn tổng thanh toán ({expectedTotal:N0} đ).\nThiếu: {(expectedTotal - cashReceived):N0} đ.",
                        "Chưa đủ tiền thanh toán",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    txtCashReceived.Focus();
                    return;
                }

                cashReceivedAmount = cashReceived;
            }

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

                    string changeLine = cashReceivedAmount.HasValue
                        ? $"\nTiền khách đưa: {cashReceivedAmount.Value:N0} đ\nTiền thừa trả khách: {(cashReceivedAmount.Value - totalAmount):N0} đ"
                        : string.Empty;

                    MessageBox.Show(
                        $"Thanh toán thành công!\n\nMã hóa đơn: {orderCode}\nTổng thanh toán: {totalAmount:N0} đ\nPhương thức: {paymentMethod}{changeLine}",
                        "Hóa đơn đã lưu",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    // Xóa giỏ hàng và làm mới tồn kho từ MariaDB sau khi lập hóa đơn thành công
                    _cartItems.Clear();
                    txtDiscount.Text = "0";
                    txtCashReceived.Clear();
                    txtCustomerPhone.Clear();
                    _isSyncingCustomer = true;
                    if (cboCustomer.Items.Count > 0) cboCustomer.SelectedIndex = 0;
                    UpdateCustomerNameLabel(cboCustomer.SelectedItem as CustomerLookupItem);
                    _isSyncingCustomer = false;
                    RecalculateTotals();
                    await LoadProductsAsync();
                    txtBarcode.Focus();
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
                btnCheckout.Text = "THANH TOÁN & LẬP HÓA ĐƠN (F9)";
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
        public string CustomerName { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string MembershipRank { get; set; } = string.Empty;
        public string DisplayName { get; set; } = string.Empty;
    }
}
