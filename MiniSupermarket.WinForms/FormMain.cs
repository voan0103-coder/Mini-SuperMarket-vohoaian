namespace MiniSupermarket.WinForms
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }

        private void FormMain_Load(object sender, EventArgs e)
        {
            string username = string.IsNullOrWhiteSpace(SessionManager.CurrentUsername)
                ? "(Chưa xác định)"
                : SessionManager.CurrentUsername;
            string role = string.IsNullOrWhiteSpace(SessionManager.CurrentRole)
                ? "(Chưa có quyền)"
                : SessionManager.CurrentRole;

            lblUserInfo.Text = $"Tài khoản: {username}   |   Quyền hạn: {role}";
            this.Text = $"Siêu thị Mini Family Fresh - [{role}]";
        }

        // Mở màn hình Bán hàng tại quầy (POS)
        private void btnPos_Click(object sender, EventArgs e)
        {
            using var form = new FormPos();
            form.ShowDialog(this);
        }

        // Mở phân hệ Quản lý danh mục
        private void btnCategories_Click(object sender, EventArgs e)
        {
            using var form = new FormCategoryManagement();
            form.ShowDialog(this);
        }

        // Mở phân hệ Quản lý sản phẩm
        private void btnProducts_Click(object sender, EventArgs e)
        {
            using var form = new FormProductManagement();
            form.ShowDialog(this);
        }

        // Mở phân hệ Quản lý khách hàng thân thiết
        private void btnCustomers_Click(object sender, EventArgs e)
        {
            using var form = new FormCustomerManagement();
            form.ShowDialog(this);
        }

        // Mở phân hệ Quản lý hóa đơn & chi tiết hóa đơn
        private void btnOrders_Click(object sender, EventArgs e)
        {
            using var form = new FormOrderManagement();
            form.ShowDialog(this);
        }

        // Đăng xuất: Xóa Token & Role trong SessionManager rồi quay lại FormLogin
        private void btnLogout_Click(object sender, EventArgs e)
        {
            var confirm = MessageBox.Show("Bạn có chắc muốn đăng xuất khỏi hệ thống?", "Xác nhận đăng xuất", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm == DialogResult.Yes)
            {
                SessionManager.Clear();
                this.DialogResult = DialogResult.Retry;
                this.Close();
            }
        }

        // Thoát hoàn toàn ứng dụng
        private void btnExit_Click(object sender, EventArgs e)
        {
            var confirm = MessageBox.Show("Bạn có chắc muốn thoát chương trình?", "Xác nhận thoát", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm == DialogResult.Yes)
            {
                SessionManager.Clear();
                this.DialogResult = DialogResult.Abort;
                this.Close();
            }
        }
    }
}
