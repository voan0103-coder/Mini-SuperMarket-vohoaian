using System.Net.Http.Json;

namespace MiniSupermarket.WinForms
{
    public partial class FormProductManagement : Form
    {
        private List<CategoryDto> _categories = new();
        private bool _isLoadingCategories = false;

        public FormProductManagement()
        {
            InitializeComponent();
        }

        private HttpClient GetAuthenticatedClient()
        {
            return ApiClientService.CreateAuthenticatedClient();
        }

        private async void FormProductManagement_Load(object sender, EventArgs e)
        {
            bool canEdit = SessionManager.CurrentRole == "Admin" || SessionManager.CurrentRole == "Warehouse";
            bool canDelete = SessionManager.CurrentRole == "Admin";

            btnAdd.Enabled = canEdit;
            btnUpdate.Enabled = canEdit;

            if (!canDelete)
            {
                btnDelete.Enabled = false;
                btnDelete.Text = "Xóa (Chỉ Admin)";
            }
            else
            {
                btnDelete.Enabled = true;
                btnDelete.Text = "Xóa";
            }

            this.Text = $"Quản lý Sản phẩm - Family Fresh | Quyền: {SessionManager.CurrentRole}";
            await LoadCategoriesAsync();
            await LoadProductsAsync();
        }

        private async Task LoadCategoriesAsync()
        {
            _isLoadingCategories = true;
            try
            {
                using var client = GetAuthenticatedClient();
                var response = await client.GetAsync("categories");
                if (response.IsSuccessStatusCode)
                {
                    _categories = await response.Content.ReadFromJsonAsync<List<CategoryDto>>() ?? new List<CategoryDto>();

                    cboCategory.DataSource = null;
                    cboCategory.DisplayMember = "CategoryName";
                    cboCategory.ValueMember = "CategoryId";
                    cboCategory.DataSource = new List<CategoryDto>(_categories);

                    var filterList = new List<CategoryDto>
                    {
                        new CategoryDto { CategoryId = 0, CategoryName = "-- Tất cả danh mục --" }
                    };
                    filterList.AddRange(_categories);

                    cboFilterCategory.DataSource = null;
                    cboFilterCategory.DisplayMember = "CategoryName";
                    cboFilterCategory.ValueMember = "CategoryId";
                    cboFilterCategory.DataSource = filterList;
                }
                else
                {
                    string err = await ApiClientService.GetFriendlyErrorMessageAsync(response, "Không thể tải danh sách danh mục!");
                    MessageBox.Show(err, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (TaskCanceledException)
            {
                MessageBox.Show("Hết thời gian chờ kết nối API (Timeout). Vui lòng kiểm tra Server!", "Lỗi kết nối", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (HttpRequestException)
            {
                MessageBox.Show("Không thể kết nối đến Backend API (https://localhost:7246). Vui lòng kiểm tra Server!", "Lỗi kết nối", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi hệ thống: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _isLoadingCategories = false;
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
                    var products = await response.Content.ReadFromJsonAsync<List<ProductApiDto>>() ?? new List<ProductApiDto>();
                    BindProductsGrid(products);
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
                MessageBox.Show("Không thể kết nối đến Backend API (https://localhost:7246). Vui lòng kiểm tra Server!", "Lỗi kết nối", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi hệ thống: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BindProductsGrid(List<ProductApiDto> products)
        {
            var rows = products.Select(p => new ProductGridRow
            {
                ProductId = p.ProductId,
                Barcode = p.Barcode,
                ProductName = p.ProductName,
                CategoryId = p.CategoryId,
                CategoryName = p.Category?.CategoryName ?? string.Empty,
                Price = p.Price,
                StockQuantity = p.StockQuantity
            }).ToList();

            dgvProducts.DataSource = rows;
            if (dgvProducts.Columns["Price"] != null)
            {
                dgvProducts.Columns["Price"]!.DefaultCellStyle.Format = "N0";
                dgvProducts.Columns["Price"]!.HeaderText = "Giá bán (VNĐ)";
            }
            if (dgvProducts.Columns["ProductId"] != null) dgvProducts.Columns["ProductId"]!.HeaderText = "Mã SP";
            if (dgvProducts.Columns["Barcode"] != null) dgvProducts.Columns["Barcode"]!.HeaderText = "Mã vạch";
            if (dgvProducts.Columns["ProductName"] != null) dgvProducts.Columns["ProductName"]!.HeaderText = "Tên sản phẩm";
            if (dgvProducts.Columns["CategoryName"] != null) dgvProducts.Columns["CategoryName"]!.HeaderText = "Nhóm hàng";
            if (dgvProducts.Columns["StockQuantity"] != null) dgvProducts.Columns["StockQuantity"]!.HeaderText = "Tồn kho";
            if (dgvProducts.Columns["CategoryId"] != null) dgvProducts.Columns["CategoryId"]!.Visible = false;
        }

        private void dgvProducts_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var row = dgvProducts.Rows[e.RowIndex];
                txtProductId.Text = row.Cells["ProductId"].Value?.ToString() ?? string.Empty;
                txtBarcode.Text = row.Cells["Barcode"].Value?.ToString() ?? string.Empty;
                txtProductName.Text = row.Cells["ProductName"].Value?.ToString() ?? string.Empty;
                txtPrice.Text = row.Cells["Price"].Value is decimal price ? price.ToString("0.##") : string.Empty;
                txtStockQuantity.Text = row.Cells["StockQuantity"].Value?.ToString() ?? "0";
                if (row.Cells["CategoryId"].Value is int catId)
                {
                    cboCategory.SelectedValue = catId;
                }
            }
        }

        private async void btnLoad_Click(object sender, EventArgs e)
        {
            txtKeyword.Clear();
            _isLoadingCategories = true;
            if (cboFilterCategory.Items.Count > 0) cboFilterCategory.SelectedIndex = 0;
            _isLoadingCategories = false;
            await LoadProductsAsync();
        }

        private async void btnSearch_Click(object sender, EventArgs e)
        {
            string keyword = txtKeyword.Text.Trim();
            if (string.IsNullOrEmpty(keyword))
            {
                await LoadProductsAsync();
                return;
            }

            try
            {
                using var client = GetAuthenticatedClient();
                var response = await client.GetAsync($"products/search?keyword={Uri.EscapeDataString(keyword)}");
                if (response.IsSuccessStatusCode)
                {
                    var products = await response.Content.ReadFromJsonAsync<List<ProductApiDto>>() ?? new List<ProductApiDto>();
                    BindProductsGrid(products);
                }
                else
                {
                    string err = await ApiClientService.GetFriendlyErrorMessageAsync(response, "Không tìm thấy sản phẩm phù hợp!");
                    MessageBox.Show(err, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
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

        private async void cboFilterCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_isLoadingCategories) return;
            if (cboFilterCategory.SelectedValue is not int categoryId) return;

            if (categoryId == 0)
            {
                await LoadProductsAsync();
                return;
            }

            try
            {
                using var client = GetAuthenticatedClient();
                var response = await client.GetAsync($"products/category/{categoryId}");
                if (response.IsSuccessStatusCode)
                {
                    var products = await response.Content.ReadFromJsonAsync<List<ProductApiDto>>() ?? new List<ProductApiDto>();
                    BindProductsGrid(products);
                }
                else
                {
                    string err = await ApiClientService.GetFriendlyErrorMessageAsync(response, "Không thể lọc sản phẩm theo nhóm hàng!");
                    MessageBox.Show(err, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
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

        private bool TryValidateInputs(out string barcode, out string productName, out decimal price, out int stock, out int categoryId)
        {
            barcode = txtBarcode.Text.Trim();
            productName = txtProductName.Text.Trim();
            price = 0m;
            stock = 0;
            categoryId = 0;

            if (string.IsNullOrEmpty(barcode))
            {
                MessageBox.Show("Mã vạch (Barcode) không được để trống!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (string.IsNullOrEmpty(productName))
            {
                MessageBox.Show("Tên sản phẩm không được để trống!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!decimal.TryParse(txtPrice.Text.Trim(), out price) || price < 0m)
            {
                MessageBox.Show("Giá bán phải là số hợp lệ và không âm!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!int.TryParse(txtStockQuantity.Text.Trim(), out stock) || stock < 0)
            {
                MessageBox.Show("Số lượng tồn kho phải là số nguyên không âm!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (cboCategory.SelectedValue is not int selectedCat || selectedCat <= 0)
            {
                MessageBox.Show("Vui lòng chọn nhóm hàng hợp lệ!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            categoryId = selectedCat;
            return true;
        }

        private async void btnAdd_Click(object sender, EventArgs e)
        {
            if (SessionManager.CurrentRole != "Admin" && SessionManager.CurrentRole != "Warehouse")
            {
                MessageBox.Show("Chỉ tài khoản Admin hoặc Warehouse mới được phép thêm sản phẩm!", "Phân quyền", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!TryValidateInputs(out var barcode, out var productName, out var price, out var stock, out var categoryId))
                return;

            var payload = new
            {
                Barcode = barcode,
                ProductName = productName,
                Price = price,
                StockQuantity = stock,
                CategoryId = categoryId
            };

            try
            {
                using var client = GetAuthenticatedClient();
                var response = await client.PostAsJsonAsync("products", payload);
                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Thêm sản phẩm thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    await LoadProductsAsync();
                    ClearInputs();
                }
                else
                {
                    string err = await ApiClientService.GetFriendlyErrorMessageAsync(response, "Thêm sản phẩm thất bại!");
                    MessageBox.Show(err, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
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

        private async void btnUpdate_Click(object sender, EventArgs e)
        {
            if (SessionManager.CurrentRole != "Admin" && SessionManager.CurrentRole != "Warehouse")
            {
                MessageBox.Show("Chỉ tài khoản Admin hoặc Warehouse mới được phép cập nhật sản phẩm!", "Phân quyền", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrEmpty(txtProductId.Text) || !int.TryParse(txtProductId.Text, out int id))
            {
                MessageBox.Show("Vui lòng chọn sản phẩm cần sửa!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!TryValidateInputs(out var barcode, out var productName, out var price, out var stock, out var categoryId))
                return;

            var payload = new
            {
                ProductId = id,
                Barcode = barcode,
                ProductName = productName,
                Price = price,
                StockQuantity = stock,
                CategoryId = categoryId
            };

            try
            {
                using var client = GetAuthenticatedClient();
                var response = await client.PutAsJsonAsync($"products/{id}", payload);
                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Cập nhật sản phẩm thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    await LoadProductsAsync();
                    ClearInputs();
                }
                else
                {
                    string err = await ApiClientService.GetFriendlyErrorMessageAsync(response, "Cập nhật sản phẩm thất bại!");
                    MessageBox.Show(err, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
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

        private async void btnDelete_Click(object sender, EventArgs e)
        {
            if (SessionManager.CurrentRole != "Admin")
            {
                MessageBox.Show("Chỉ tài khoản Admin mới được phép xóa sản phẩm!", "Phân quyền", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrEmpty(txtProductId.Text) || !int.TryParse(txtProductId.Text, out int id))
            {
                MessageBox.Show("Vui lòng chọn sản phẩm cần xóa!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirm = MessageBox.Show($"Bạn có chắc muốn xóa sản phẩm ID = {id}?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes) return;

            try
            {
                using var client = GetAuthenticatedClient();
                var response = await client.DeleteAsync($"products/{id}");
                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Xóa sản phẩm thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    await LoadProductsAsync();
                    ClearInputs();
                }
                else
                {
                    string err = await ApiClientService.GetFriendlyErrorMessageAsync(response, "Xóa sản phẩm thất bại!");
                    MessageBox.Show(err, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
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

        private void ClearInputs()
        {
            txtProductId.Clear();
            txtBarcode.Clear();
            txtProductName.Clear();
            txtPrice.Clear();
            txtStockQuantity.Text = "0";
            if (cboCategory.Items.Count > 0) cboCategory.SelectedIndex = 0;
        }
    }

    public class ProductApiDto
    {
        public int ProductId { get; set; }
        public string Barcode { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int StockQuantity { get; set; }
        public int CategoryId { get; set; }
        public CategoryDto? Category { get; set; }
    }

    public class ProductGridRow
    {
        public int ProductId { get; set; }
        public string Barcode { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public string CategoryName { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int StockQuantity { get; set; }
        public int CategoryId { get; set; }
    }
}
