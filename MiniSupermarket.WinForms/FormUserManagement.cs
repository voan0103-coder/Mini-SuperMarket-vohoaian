using System.Net.Http.Json;
using System.Text;

namespace MiniSupermarket.WinForms
{
    public partial class FormUserManagement : Form
    {
        public FormUserManagement()
        {
            InitializeComponent();
            cboRole.SelectedIndex = 1; // Mặc định Cashier
        }

        private async void FormUserManagement_Load(object? sender, EventArgs e)
        {
            if (!string.Equals(SessionManager.CurrentRole?.Trim(), "Admin", StringComparison.OrdinalIgnoreCase))
            {
                btnAddUser.Enabled = false;
                btnResetPassword.Enabled = false;
                btnToggleLock.Enabled = false;
                btnRefresh.Enabled = false;
                MessageBox.Show(
                    "Chỉ tài khoản Admin mới có quyền truy cập Quản lý người dùng!",
                    "Truy cập bị từ chối",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Stop);
                return;
            }

            await LoadUsersAsync();
        }

        private async Task LoadUsersAsync()
        {
            try
            {
                using var client = ApiClientService.CreateAuthenticatedClient();
                var response = await client.GetAsync("users");

                if (response.IsSuccessStatusCode)
                {
                    var users = await response.Content.ReadFromJsonAsync<List<UserDto>>() ?? new List<UserDto>();
                    dgvUsers.DataSource = users;
                    ConfigureGridColumns();
                }
                else
                {
                    string err = await ApiClientService.GetFriendlyErrorMessageAsync(response, "Không thể tải danh sách người dùng!");
                    MessageBox.Show(err, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (HttpRequestException)
            {
                MessageBox.Show(
                    "Không thể kết nối đến Backend API (https://localhost:7246). Vui lòng kiểm tra Server!",
                    "Lỗi kết nối",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi hệ thống: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ConfigureGridColumns()
        {
            if (dgvUsers.Columns["UserId"] != null)
            {
                dgvUsers.Columns["UserId"]!.HeaderText = "Mã NV";
                dgvUsers.Columns["UserId"]!.FillWeight = 10;
            }
            if (dgvUsers.Columns["Username"] != null)
            {
                dgvUsers.Columns["Username"]!.HeaderText = "Tài khoản";
                dgvUsers.Columns["Username"]!.FillWeight = 20;
            }
            if (dgvUsers.Columns["FullName"] != null)
            {
                dgvUsers.Columns["FullName"]!.HeaderText = "Họ và tên";
                dgvUsers.Columns["FullName"]!.FillWeight = 26;
            }
            if (dgvUsers.Columns["Role"] != null)
            {
                dgvUsers.Columns["Role"]!.HeaderText = "Vai trò";
                dgvUsers.Columns["Role"]!.FillWeight = 14;
            }
            if (dgvUsers.Columns["IsActive"] != null)
            {
                dgvUsers.Columns["IsActive"]!.HeaderText = "Hoạt động";
                dgvUsers.Columns["IsActive"]!.FillWeight = 12;
            }
            if (dgvUsers.Columns["CreatedAt"] != null)
            {
                dgvUsers.Columns["CreatedAt"]!.HeaderText = "Ngày tạo";
                dgvUsers.Columns["CreatedAt"]!.DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
                dgvUsers.Columns["CreatedAt"]!.FillWeight = 18;
            }
        }

        private UserDto? GetSelectedUser()
        {
            if (dgvUsers.CurrentRow?.DataBoundItem is UserDto user)
            {
                return user;
            }

            if (dgvUsers.SelectedRows.Count > 0 && dgvUsers.SelectedRows[0].DataBoundItem is UserDto selected)
            {
                return selected;
            }

            return null;
        }

        private async void btnAddUser_Click(object? sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string fullName = txtFullName.Text.Trim();
            string password = txtPassword.Text;
            string role = cboRole.SelectedItem?.ToString() ?? string.Empty;

            if (string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrWhiteSpace(fullName) ||
                string.IsNullOrWhiteSpace(password) ||
                string.IsNullOrWhiteSpace(role))
            {
                MessageBox.Show(
                    "Vui lòng nhập đầy đủ Tên đăng nhập, Họ và tên, Mật khẩu và chọn Vai trò!",
                    "Thiếu thông tin",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            try
            {
                btnAddUser.Enabled = false;
                using var client = ApiClientService.CreateAuthenticatedClient();
                var payload = new
                {
                    Username = username,
                    FullName = fullName,
                    Password = password,
                    Role = role
                };

                var response = await client.PostAsJsonAsync("users", payload);
                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show(
                        $"Tạo tài khoản \"{username}\" ({role}) thành công!",
                        "Thành công",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    txtUsername.Clear();
                    txtFullName.Clear();
                    txtPassword.Clear();
                    cboRole.SelectedIndex = 1;
                    await LoadUsersAsync();
                }
                else
                {
                    string err = await ApiClientService.GetFriendlyErrorMessageAsync(response, "Không thể tạo tài khoản người dùng!");
                    MessageBox.Show(err, "Tạo tài khoản thất bại", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
            finally
            {
                btnAddUser.Enabled = true;
            }
        }

        private async void btnResetPassword_Click(object? sender, EventArgs e)
        {
            var selectedUser = GetSelectedUser();
            if (selectedUser == null)
            {
                MessageBox.Show("Vui lòng chọn một tài khoản trong danh sách!", "Chưa chọn tài khoản", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirm = MessageBox.Show(
                $"Bạn có chắc chắn muốn đặt lại mật khẩu của tài khoản \"{selectedUser.Username}\" về mặc định \"123456\"?",
                "Xác nhận đặt lại mật khẩu",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes)
            {
                return;
            }

            try
            {
                btnResetPassword.Enabled = false;
                using var client = ApiClientService.CreateAuthenticatedClient();
                using var content = new StringContent("{}", Encoding.UTF8, "application/json");
                var response = await client.PutAsync($"users/{selectedUser.UserId}/reset-password", content);

                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show(
                        $"Đã đặt lại mật khẩu cho tài khoản \"{selectedUser.Username}\" thành \"123456\".",
                        "Thành công",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
                else
                {
                    string err = await ApiClientService.GetFriendlyErrorMessageAsync(response, "Không thể đặt lại mật khẩu!");
                    MessageBox.Show(err, "Thao tác thất bại", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
            finally
            {
                btnResetPassword.Enabled = true;
            }
        }

        private async void btnToggleLock_Click(object? sender, EventArgs e)
        {
            var selectedUser = GetSelectedUser();
            if (selectedUser == null)
            {
                MessageBox.Show("Vui lòng chọn một tài khoản trong danh sách!", "Chưa chọn tài khoản", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string actionLabel = selectedUser.IsActive ? "khóa" : "mở khóa";
            var confirm = MessageBox.Show(
                $"Bạn có chắc chắn muốn {actionLabel} tài khoản \"{selectedUser.Username}\"?",
                "Xác nhận thay đổi trạng thái",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes)
            {
                return;
            }

            try
            {
                btnToggleLock.Enabled = false;
                using var client = ApiClientService.CreateAuthenticatedClient();
                using var content = new StringContent("{}", Encoding.UTF8, "application/json");
                var response = await client.PutAsync($"users/{selectedUser.UserId}/toggle-lock", content);

                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show(
                        $"Đã {actionLabel} tài khoản \"{selectedUser.Username}\" thành công!",
                        "Thành công",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    await LoadUsersAsync();
                }
                else
                {
                    string err = await ApiClientService.GetFriendlyErrorMessageAsync(response, "Không thể thay đổi trạng thái khóa tài khoản!");
                    MessageBox.Show(err, "Không thể thực hiện", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
            finally
            {
                btnToggleLock.Enabled = true;
            }
        }

        private async void btnRefresh_Click(object? sender, EventArgs e)
        {
            await LoadUsersAsync();
        }

        private sealed class UserDto
        {
            public int UserId { get; set; }
            public string Username { get; set; } = string.Empty;
            public string FullName { get; set; } = string.Empty;
            public string Role { get; set; } = string.Empty;
            public bool IsActive { get; set; }
            public DateTime CreatedAt { get; set; }
        }
    }
}
