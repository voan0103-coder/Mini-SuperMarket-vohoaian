namespace MiniSupermarket.WinForms
{
    public partial class FormMainShell : Form
    {
        private static readonly Color SidebarDefaultColor = Color.FromArgb(24, 30, 48);
        private static readonly Color SidebarActiveColor = Color.FromArgb(41, 100, 180);

        private Form? _activeForm;
        private bool _isRoleValid = true;

        public FormMainShell()
        {
            InitializeComponent();
        }

        private void FormMainShell_Load(object sender, EventArgs e)
        {
            string username = string.IsNullOrWhiteSpace(SessionManager.CurrentUsername)
                ? "(Chưa xác định)"
                : SessionManager.CurrentUsername;
            string role = string.IsNullOrWhiteSpace(SessionManager.CurrentRole)
                ? "(Chưa có quyền)"
                : SessionManager.CurrentRole;

            lblUserInfo.Text = $"Nhân viên: {username} | Vai trò: [{role}]";

            ApplyRolePermissions(SessionManager.CurrentRole);

            if (_isRoleValid && !this.IsDisposed)
            {
                OpenDefaultScreenByRole(SessionManager.CurrentRole);
            }
        }

        private void FormMainShell_FormClosing(object? sender, FormClosingEventArgs e)
        {
            CloseActiveChildForm();
        }

        // Nhúng Form con vào vùng làm việc chính panelMainContent
        private void OpenChildForm(Form childForm, string screenTitle, Button senderButton)
        {
            CloseActiveChildForm();
            HighlightActiveButton(senderButton);

            _activeForm = childForm;
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;

            panelMainContent.Controls.Clear();
            panelMainContent.Controls.Add(childForm);
            panelMainContent.Tag = childForm;

            lblTitle.Text = screenTitle;
            childForm.BringToFront();
            childForm.Show();
        }

        private void CloseActiveChildForm()
        {
            if (_activeForm != null)
            {
                _activeForm.Close();
                _activeForm.Dispose();
                _activeForm = null;
            }
        }

        // Tô sáng nút menu đang được chọn và đặt lại màu mặc định cho các nút menu khác
        private void HighlightActiveButton(Button activeButton)
        {
            foreach (Control ctrl in panelSidebar.Controls)
            {
                if (ctrl is Button btn && btn != btnLogout)
                {
                    btn.BackColor = SidebarDefaultColor;
                    btn.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
                }
            }

            if (activeButton != btnLogout)
            {
                activeButton.BackColor = SidebarActiveColor;
                activeButton.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            }
        }

        // Phân quyền hiển thị menu theo vai trò người dùng
        private void ApplyRolePermissions(string role)
        {
            string normalizedRole = (role ?? string.Empty).Trim().ToUpperInvariant();

            switch (normalizedRole)
            {
                case "ADMIN":
                    btnPOS.Visible = true;
                    btnCategory.Visible = true;
                    btnProduct.Visible = true;
                    btnCustomer.Visible = true;
                    btnReports.Visible = true;
                    btnUserManage.Visible = true;
                    _isRoleValid = true;
                    break;

                case "CASHIER":
                    btnPOS.Visible = true;
                    btnCustomer.Visible = true;
                    btnCategory.Visible = false;
                    btnProduct.Visible = false;
                    btnReports.Visible = false;
                    btnUserManage.Visible = false;
                    _isRoleValid = true;
                    break;

                case "WAREHOUSE":
                    btnCategory.Visible = true;
                    btnProduct.Visible = true;
                    btnPOS.Visible = false;
                    btnCustomer.Visible = false;
                    btnReports.Visible = false;
                    btnUserManage.Visible = false;
                    _isRoleValid = true;
                    break;

                default:
                    _isRoleValid = false;
                    MessageBox.Show(
                        "Vai trò tài khoản không hợp lệ hoặc chưa được cấp quyền truy cập hệ thống!",
                        "Cảnh báo phân quyền",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    SessionManager.Clear();
                    this.DialogResult = DialogResult.Retry;
                    this.Close();
                    break;
            }
        }

        // Tự động mở màn hình làm việc mặc định theo từng vai trò
        private void OpenDefaultScreenByRole(string role)
        {
            string normalizedRole = (role ?? string.Empty).Trim().ToUpperInvariant();

            switch (normalizedRole)
            {
                case "ADMIN":
                    OpenChildForm(new FormCategoryManagement(), "QUẢN LÝ NHÓM HÀNG", btnCategory);
                    break;

                case "CASHIER":
                    OpenChildForm(new FormPos(), "BÁN HÀNG TẠI QUẦY (POS)", btnPOS);
                    break;

                case "WAREHOUSE":
                    OpenChildForm(new FormProductManagement(), "QUẢN LÝ SẢN PHẨM & TỒN KHO", btnProduct);
                    break;
            }
        }

        // Kiểm tra vai trò hiện tại (Bảo vệ phân quyền lớp 2 - Defense-in-Depth)
        private static bool HasAllowedRole(params string[] allowedRoles)
        {
            string currentRole = (SessionManager.CurrentRole ?? string.Empty).Trim().ToUpperInvariant();
            foreach (string allowed in allowedRoles)
            {
                if (currentRole == allowed.ToUpperInvariant())
                {
                    return true;
                }
            }
            return false;
        }

        private static void ShowAccessDenied(string featureName)
        {
            MessageBox.Show(
                $"Tài khoản với vai trò [{SessionManager.CurrentRole}] không có quyền truy cập chức năng \"{featureName}\"!",
                "Truy cập bị từ chối",
                MessageBoxButtons.OK,
                MessageBoxIcon.Stop);
        }

        private void btnPOS_Click(object? sender, EventArgs e)
        {
            if (!HasAllowedRole("ADMIN", "CASHIER"))
            {
                ShowAccessDenied("Bán hàng (POS)");
                return;
            }

            OpenChildForm(new FormPos(), "BÁN HÀNG TẠI QUẦY (POS)", btnPOS);
        }

        private void btnCategory_Click(object? sender, EventArgs e)
        {
            if (!HasAllowedRole("ADMIN", "WAREHOUSE"))
            {
                ShowAccessDenied("Quản lý nhóm hàng");
                return;
            }

            OpenChildForm(new FormCategoryManagement(), "QUẢN LÝ NHÓM HÀNG", btnCategory);
        }

        private void btnProduct_Click(object? sender, EventArgs e)
        {
            if (!HasAllowedRole("ADMIN", "WAREHOUSE"))
            {
                ShowAccessDenied("Quản lý sản phẩm");
                return;
            }

            OpenChildForm(new FormProductManagement(), "QUẢN LÝ SẢN PHẨM & TỒN KHO", btnProduct);
        }

        private void btnCustomer_Click(object? sender, EventArgs e)
        {
            if (!HasAllowedRole("ADMIN", "CASHIER"))
            {
                ShowAccessDenied("Quản lý khách hàng");
                return;
            }

            OpenChildForm(new FormCustomerManagement(), "QUẢN LÝ KHÁCH HÀNG", btnCustomer);
        }

        private void btnReports_Click(object? sender, EventArgs e)
        {
            if (!HasAllowedRole("ADMIN"))
            {
                ShowAccessDenied("Báo cáo doanh thu");
                return;
            }

            OpenChildForm(new FormQuickReport(), "BÁO CÁO DOANH THU NHANH", btnReports);
        }

        private void btnUserManage_Click(object? sender, EventArgs e)
        {
            if (!HasAllowedRole("ADMIN"))
            {
                ShowAccessDenied("Quản lý người dùng");
                return;
            }

            OpenChildForm(new FormUserManagement(), "QUẢN LÝ NGƯỜI DÙNG", btnUserManage);
        }

        private void btnLogout_Click(object? sender, EventArgs e)
        {
            var confirm = MessageBox.Show(
                "Bạn có chắc chắn muốn đăng xuất khỏi hệ thống?",
                "Xác nhận đăng xuất",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                SessionManager.Clear();
                CloseActiveChildForm();
                this.DialogResult = DialogResult.Retry;
                this.Close();
            }
        }
    }
}
