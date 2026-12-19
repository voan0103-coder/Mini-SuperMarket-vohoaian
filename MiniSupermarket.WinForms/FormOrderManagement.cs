using System.Net.Http.Json;

namespace MiniSupermarket.WinForms
{
    public partial class FormOrderManagement : Form
    {
        public FormOrderManagement()
        {
            InitializeComponent();
        }

        private HttpClient GetAuthenticatedClient()
        {
            return ApiClientService.CreateAuthenticatedClient();
        }

        private async void FormOrderManagement_Load(object sender, EventArgs e)
        {
            this.Text = $"Quản lý Hóa đơn - Family Fresh | Quyền: {SessionManager.CurrentRole}";

            if (SessionManager.CurrentRole != "Admin")
            {
                btnCancelOrder.Enabled = false;
                btnCancelOrder.Text = "Hủy hóa đơn (Chỉ Admin)";
            }
            else
            {
                btnCancelOrder.Enabled = true;
                btnCancelOrder.Text = "Hủy hóa đơn & Hoàn kho";
            }

            cboStatus.Items.Clear();
            cboStatus.Items.AddRange(new object[] { "Tất cả", "Completed", "Cancelled" });
            cboStatus.SelectedIndex = 0;

            dtpFromDate.Value = DateTime.Today.AddMonths(-1);
            dtpToDate.Value = DateTime.Today;

            await LoadOrdersAsync();
        }

        private async Task LoadOrdersAsync(string? endpoint = null)
        {
            try
            {
                using var client = GetAuthenticatedClient();
                var response = await client.GetAsync(endpoint ?? "orders");
                if (response.IsSuccessStatusCode)
                {
                    var orders = await response.Content.ReadFromJsonAsync<List<OrderSummaryDto>>() ?? new List<OrderSummaryDto>();
                    dgvOrders.DataSource = orders;
                    FormatOrdersGrid();
                    dgvOrderDetails.DataSource = null;
                }
                else
                {
                    string err = await ApiClientService.GetFriendlyErrorMessageAsync(response, "Không thể tải danh sách hóa đơn!");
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

        private void FormatOrdersGrid()
        {
            if (dgvOrders.Columns["OrderId"] != null) dgvOrders.Columns["OrderId"]!.HeaderText = "ID";
            if (dgvOrders.Columns["OrderCode"] != null) dgvOrders.Columns["OrderCode"]!.HeaderText = "Mã hóa đơn";
            if (dgvOrders.Columns["OrderDate"] != null)
            {
                dgvOrders.Columns["OrderDate"]!.HeaderText = "Ngày lập";
                dgvOrders.Columns["OrderDate"]!.DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
            }
            if (dgvOrders.Columns["CustomerName"] != null) dgvOrders.Columns["CustomerName"]!.HeaderText = "Khách hàng";
            if (dgvOrders.Columns["CashierName"] != null) dgvOrders.Columns["CashierName"]!.HeaderText = "Nhân viên";
            if (dgvOrders.Columns["SubTotal"] != null)
            {
                dgvOrders.Columns["SubTotal"]!.HeaderText = "Tạm tính";
                dgvOrders.Columns["SubTotal"]!.DefaultCellStyle.Format = "N0";
            }
            if (dgvOrders.Columns["DiscountAmount"] != null)
            {
                dgvOrders.Columns["DiscountAmount"]!.HeaderText = "Giảm giá";
                dgvOrders.Columns["DiscountAmount"]!.DefaultCellStyle.Format = "N0";
            }
            if (dgvOrders.Columns["TotalAmount"] != null)
            {
                dgvOrders.Columns["TotalAmount"]!.HeaderText = "Tổng tiền (VNĐ)";
                dgvOrders.Columns["TotalAmount"]!.DefaultCellStyle.Format = "N0";
            }
            if (dgvOrders.Columns["PaymentMethod"] != null) dgvOrders.Columns["PaymentMethod"]!.HeaderText = "Thanh toán";
            if (dgvOrders.Columns["Status"] != null) dgvOrders.Columns["Status"]!.HeaderText = "Trạng thái";
            if (dgvOrders.Columns["ItemCount"] != null) dgvOrders.Columns["ItemCount"]!.HeaderText = "Số dòng";
            if (dgvOrders.Columns["CustomerId"] != null) dgvOrders.Columns["CustomerId"]!.Visible = false;
            if (dgvOrders.Columns["CustomerPhone"] != null) dgvOrders.Columns["CustomerPhone"]!.Visible = false;
            if (dgvOrders.Columns["UserId"] != null) dgvOrders.Columns["UserId"]!.Visible = false;
            if (dgvOrders.Columns["CashierUsername"] != null) dgvOrders.Columns["CashierUsername"]!.Visible = false;
        }

        private async void dgvOrders_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (dgvOrders.Rows[e.RowIndex].DataBoundItem is not OrderSummaryDto order) return;

            await LoadOrderDetailsAsync(order.OrderId);
        }

        private async Task LoadOrderDetailsAsync(int orderId)
        {
            try
            {
                using var client = GetAuthenticatedClient();
                var response = await client.GetAsync($"orders/{orderId}/details");
                if (response.IsSuccessStatusCode)
                {
                    var details = await response.Content.ReadFromJsonAsync<List<OrderDetailItemDto>>() ?? new List<OrderDetailItemDto>();
                    dgvOrderDetails.DataSource = details;

                    if (dgvOrderDetails.Columns["OrderDetailId"] != null) dgvOrderDetails.Columns["OrderDetailId"]!.Visible = false;
                    if (dgvOrderDetails.Columns["OrderId"] != null) dgvOrderDetails.Columns["OrderId"]!.Visible = false;
                    if (dgvOrderDetails.Columns["ProductId"] != null) dgvOrderDetails.Columns["ProductId"]!.HeaderText = "Mã SP";
                    if (dgvOrderDetails.Columns["Barcode"] != null) dgvOrderDetails.Columns["Barcode"]!.HeaderText = "Mã vạch";
                    if (dgvOrderDetails.Columns["ProductName"] != null) dgvOrderDetails.Columns["ProductName"]!.HeaderText = "Tên sản phẩm";
                    if (dgvOrderDetails.Columns["Quantity"] != null) dgvOrderDetails.Columns["Quantity"]!.HeaderText = "Số lượng";
                    if (dgvOrderDetails.Columns["UnitPrice"] != null)
                    {
                        dgvOrderDetails.Columns["UnitPrice"]!.HeaderText = "Đơn giá";
                        dgvOrderDetails.Columns["UnitPrice"]!.DefaultCellStyle.Format = "N0";
                    }
                    if (dgvOrderDetails.Columns["DiscountAmount"] != null)
                    {
                        dgvOrderDetails.Columns["DiscountAmount"]!.HeaderText = "Giảm giá";
                        dgvOrderDetails.Columns["DiscountAmount"]!.DefaultCellStyle.Format = "N0";
                    }
                    if (dgvOrderDetails.Columns["LineTotal"] != null)
                    {
                        dgvOrderDetails.Columns["LineTotal"]!.HeaderText = "Thành tiền";
                        dgvOrderDetails.Columns["LineTotal"]!.DefaultCellStyle.Format = "N0";
                    }
                }
                else
                {
                    string err = await ApiClientService.GetFriendlyErrorMessageAsync(response, "Không thể tải chi tiết hóa đơn!");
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

        private async void btnSearch_Click(object sender, EventArgs e)
        {
            var queryParts = new List<string>();
            string kw = txtKeyword.Text.Trim();
            if (!string.IsNullOrEmpty(kw))
            {
                queryParts.Add($"keyword={Uri.EscapeDataString(kw)}");
            }

            if (chkUseDateFilter.Checked)
            {
                queryParts.Add($"fromDate={dtpFromDate.Value:yyyy-MM-dd}");
                queryParts.Add($"toDate={dtpToDate.Value:yyyy-MM-dd}");
            }

            string status = cboStatus.SelectedItem?.ToString() ?? "Tất cả";
            if (status != "Tất cả")
            {
                queryParts.Add($"status={Uri.EscapeDataString(status)}");
            }

            string endpoint = queryParts.Count > 0 ? "orders/search?" + string.Join("&", queryParts) : "orders";
            await LoadOrdersAsync(endpoint);
        }

        private async void btnLoad_Click(object sender, EventArgs e)
        {
            txtKeyword.Clear();
            chkUseDateFilter.Checked = false;
            cboStatus.SelectedIndex = 0;
            await LoadOrdersAsync();
        }

        private async void btnCancelOrder_Click(object sender, EventArgs e)
        {
            if (SessionManager.CurrentRole != "Admin")
            {
                MessageBox.Show("Chỉ Admin mới có quyền hủy hóa đơn!", "Phân quyền", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (dgvOrders.CurrentRow?.DataBoundItem is not OrderSummaryDto selectedOrder)
            {
                MessageBox.Show("Vui lòng chọn hóa đơn cần hủy!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirm = MessageBox.Show(
                $"Bạn có chắc muốn hủy hóa đơn '{selectedOrder.OrderCode}' và hoàn trả tồn kho?",
                "Xác nhận hủy hóa đơn",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes) return;

            try
            {
                using var client = GetAuthenticatedClient();
                var response = await client.PutAsync($"orders/{selectedOrder.OrderId}/cancel", null);
                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Hủy hóa đơn và hoàn kho thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    await LoadOrdersAsync();
                }
                else
                {
                    string err = await ApiClientService.GetFriendlyErrorMessageAsync(response, "Hủy hóa đơn thất bại!");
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
    }

    public class OrderSummaryDto
    {
        public int OrderId { get; set; }
        public string OrderCode { get; set; } = string.Empty;
        public DateTime OrderDate { get; set; }
        public int? CustomerId { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public string? CustomerPhone { get; set; }
        public int UserId { get; set; }
        public string CashierName { get; set; } = string.Empty;
        public string CashierUsername { get; set; } = string.Empty;
        public decimal SubTotal { get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal TotalAmount { get; set; }
        public string PaymentMethod { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public int ItemCount { get; set; }
    }

    public class OrderDetailItemDto
    {
        public int OrderDetailId { get; set; }
        public int OrderId { get; set; }
        public int ProductId { get; set; }
        public string Barcode { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal LineTotal { get; set; }
    }
}
