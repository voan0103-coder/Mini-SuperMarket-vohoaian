using System.Net.Http.Json;
using System.Windows.Forms;

namespace MiniSupermarket.WinForms
{
    public partial class FormCustomerManagement : Form
    {
        public FormCustomerManagement()
        {
            InitializeComponent();
        }

        // Cấu hình HttpClient có gắn kèm Bearer Token bảo mật
        private HttpClient GetAuthenticatedClient()
        {
            return ApiClientService.CreateAuthenticatedClient();
        }

        // Tự động tải danh sách khách hàng và phân quyền giao diện khi mở Form
        private async void FormCustomerManagement_Load(object sender, EventArgs e)
        {
            // Phân quyền giao diện: Chỉ Admin mới được phép thao tác nút Xóa khách hàng
            if (SessionManager.CurrentRole != "Admin")
            {
                btnDelete.Enabled = false;
                btnDelete.Text = "Xóa (Chỉ Admin)";
            }
            else
            {
                btnDelete.Enabled = true;
                btnDelete.Text = "Xóa";
            }

            // Hiển thị thông tin vai trò đang đăng nhập trên tiêu đề Form
            this.Text = $"Quản lý Khách hàng - Family Fresh | Quyền: {SessionManager.CurrentRole}";

            if (cboMembershipRank.Items.Count > 0 && cboMembershipRank.SelectedIndex < 0)
            {
                cboMembershipRank.SelectedIndex = 0;
            }
            await LoadCustomersAsync();
        }

        // Hàm dùng chung: Gọi API GET lấy danh sách khách hàng đổ lên DataGridView
        private async Task LoadCustomersAsync()
        {
            try
            {
                using var client = GetAuthenticatedClient();
                var response = await client.GetAsync("customers");
                if (response.IsSuccessStatusCode)
                {
                    var customers = await response.Content.ReadFromJsonAsync<List<CustomerDto>>();
                    dgvCustomers.DataSource = customers;
                }
                else
                {
                    string err = await ApiClientService.GetFriendlyErrorMessageAsync(response, "Không thể tải danh sách khách hàng!");
                    MessageBox.Show(err, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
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

        // Nút Tải lại danh sách
        private async void btnLoad_Click(object sender, EventArgs e)
        {
            await LoadCustomersAsync();
        }

        // Khi click vào một dòng trên DataGridView: Hiển thị dữ liệu lên các ô nhập liệu
        private void dgvCustomers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvCustomers.Rows[e.RowIndex];
                txtCustomerId.Text = row.Cells["CustomerId"].Value?.ToString() ?? string.Empty;
                txtCustomerName.Text = row.Cells["CustomerName"].Value?.ToString() ?? string.Empty;
                txtPhoneNumber.Text = row.Cells["PhoneNumber"].Value?.ToString() ?? string.Empty;
                txtAddress.Text = row.Cells["Address"].Value?.ToString() ?? string.Empty;
                txtRewardPoints.Text = row.Cells["RewardPoints"].Value?.ToString() ?? "0";
                cboMembershipRank.Text = row.Cells["MembershipRank"].Value?.ToString() ?? "Chuẩn";
            }
        }

        // Nút THÊM MỚI (CREATE)
        private async void btnAdd_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtRewardPoints.Text.Trim(), out int points))
            {
                MessageBox.Show("Điểm tích lũy phải là số nguyên hợp lệ!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var newCustomer = new
            {
                CustomerName = txtCustomerName.Text.Trim(),
                PhoneNumber = txtPhoneNumber.Text.Trim(),
                Address = txtAddress.Text.Trim(),
                RewardPoints = points,
                MembershipRank = string.IsNullOrWhiteSpace(cboMembershipRank.Text) ? "Chuẩn" : cboMembershipRank.Text
            };

            try
            {
                using var client = GetAuthenticatedClient();
                var response = await client.PostAsJsonAsync("customers", newCustomer);
                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Thêm khách hàng mới thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    await LoadCustomersAsync();
                    ClearInputs();
                }
                else
                {
                    string err = await ApiClientService.GetFriendlyErrorMessageAsync(response, "Thêm mới khách hàng thất bại!");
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

        // Nút CẬP NHẬT (UPDATE)
        private async void btnUpdate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtCustomerId.Text))
            {
                MessageBox.Show("Vui lòng chọn khách hàng cần sửa!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txtRewardPoints.Text.Trim(), out int points))
            {
                MessageBox.Show("Điểm tích lũy phải là số nguyên hợp lệ!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int id = int.Parse(txtCustomerId.Text);
            var updateCustomer = new
            {
                CustomerId = id,
                CustomerName = txtCustomerName.Text.Trim(),
                PhoneNumber = txtPhoneNumber.Text.Trim(),
                Address = txtAddress.Text.Trim(),
                RewardPoints = points,
                MembershipRank = string.IsNullOrWhiteSpace(cboMembershipRank.Text) ? "Chuẩn" : cboMembershipRank.Text
            };

            try
            {
                using var client = GetAuthenticatedClient();
                var response = await client.PutAsJsonAsync($"customers/{id}", updateCustomer);
                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Cập nhật khách hàng thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    await LoadCustomersAsync();
                    ClearInputs();
                }
                else
                {
                    string err = await ApiClientService.GetFriendlyErrorMessageAsync(response, "Cập nhật khách hàng thất bại!");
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

        // Nút XÓA (DELETE)
        private async void btnDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtCustomerId.Text))
            {
                MessageBox.Show("Vui lòng chọn khách hàng cần xóa!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int id = int.Parse(txtCustomerId.Text);
            var confirm = MessageBox.Show($"Bạn có chắc muốn xóa khách hàng ID = {id}?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm == DialogResult.Yes)
            {
                try
                {
                    using var client = GetAuthenticatedClient();
                    var response = await client.DeleteAsync($"customers/{id}");
                    if (response.IsSuccessStatusCode)
                    {
                        MessageBox.Show("Xóa khách hàng thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        await LoadCustomersAsync();
                        ClearInputs();
                    }
                    else
                    {
                        string err = await ApiClientService.GetFriendlyErrorMessageAsync(response, "Xóa khách hàng thất bại!");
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

        // Nút TÌM KIẾM (SEARCH theo Tên hoặc Số điện thoại)
        private async void btnSearch_Click(object sender, EventArgs e)
        {
            string keyword = txtKeyword.Text.Trim();
            if (string.IsNullOrEmpty(keyword))
            {
                await LoadCustomersAsync();
                return;
            }

            try
            {
                using var client = GetAuthenticatedClient();
                var response = await client.GetAsync($"customers/search?keyword={Uri.EscapeDataString(keyword)}");
                if (response.IsSuccessStatusCode)
                {
                    var result = await response.Content.ReadFromJsonAsync<List<CustomerDto>>();
                    dgvCustomers.DataSource = result;
                }
                else
                {
                    string err = await ApiClientService.GetFriendlyErrorMessageAsync(response, "Không tìm thấy khách hàng phù hợp!");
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

        // Hàm phụ trợ: Xóa trắng các ô nhập liệu
        private void ClearInputs()
        {
            txtCustomerId.Text = "";
            txtCustomerName.Text = "";
            txtPhoneNumber.Text = "";
            txtAddress.Text = "";
            txtRewardPoints.Text = "0";
            if (cboMembershipRank.Items.Count > 0)
            {
                cboMembershipRank.SelectedIndex = 0;
            }
        }
    }

    // Lớp DTO trung gian tại Client hứng dữ liệu JSON trả về từ Server
    public class CustomerDto
    {
        public int CustomerId { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string? Address { get; set; }
        public int RewardPoints { get; set; }
        public string MembershipRank { get; set; } = "Chuẩn";
    }
}
