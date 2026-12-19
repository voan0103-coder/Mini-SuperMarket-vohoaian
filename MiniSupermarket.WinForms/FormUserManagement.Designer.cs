namespace MiniSupermarket.WinForms
{
    partial class FormUserManagement
    {
        private System.ComponentModel.IContainer? components = null;

        private Panel panelTopForm = null!;
        private Label lblUsername = null!;
        private TextBox txtUsername = null!;
        private Label lblFullName = null!;
        private TextBox txtFullName = null!;
        private Label lblPassword = null!;
        private TextBox txtPassword = null!;
        private Label lblRole = null!;
        private ComboBox cboRole = null!;

        private Button btnAddUser = null!;
        private Button btnResetPassword = null!;
        private Button btnToggleLock = null!;
        private Button btnRefresh = null!;

        private DataGridView dgvUsers = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.panelTopForm = new Panel();
            this.lblUsername = new Label();
            this.txtUsername = new TextBox();
            this.lblFullName = new Label();
            this.txtFullName = new TextBox();
            this.lblPassword = new Label();
            this.txtPassword = new TextBox();
            this.lblRole = new Label();
            this.cboRole = new ComboBox();
            this.btnAddUser = new Button();
            this.btnResetPassword = new Button();
            this.btnToggleLock = new Button();
            this.btnRefresh = new Button();
            this.dgvUsers = new DataGridView();

            this.panelTopForm.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUsers)).BeginInit();
            this.SuspendLayout();

            //
            // panelTopForm
            //
            this.panelTopForm.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.panelTopForm.BackColor = Color.White;
            this.panelTopForm.Controls.Add(this.lblUsername);
            this.panelTopForm.Controls.Add(this.txtUsername);
            this.panelTopForm.Controls.Add(this.lblFullName);
            this.panelTopForm.Controls.Add(this.txtFullName);
            this.panelTopForm.Controls.Add(this.lblPassword);
            this.panelTopForm.Controls.Add(this.txtPassword);
            this.panelTopForm.Controls.Add(this.lblRole);
            this.panelTopForm.Controls.Add(this.cboRole);
            this.panelTopForm.Controls.Add(this.btnAddUser);
            this.panelTopForm.Controls.Add(this.btnResetPassword);
            this.panelTopForm.Controls.Add(this.btnToggleLock);
            this.panelTopForm.Controls.Add(this.btnRefresh);
            this.panelTopForm.Location = new Point(20, 18);
            this.panelTopForm.Name = "panelTopForm";
            this.panelTopForm.Size = new Size(960, 146);

            //
            // lblUsername & txtUsername
            //
            this.lblUsername.AutoSize = true;
            this.lblUsername.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.lblUsername.ForeColor = Color.FromArgb(30, 41, 59);
            this.lblUsername.Location = new Point(18, 16);
            this.lblUsername.Name = "lblUsername";
            this.lblUsername.Text = "Tên đăng nhập:";

            this.txtUsername.Font = new Font("Segoe UI", 10F);
            this.txtUsername.Location = new Point(18, 38);
            this.txtUsername.Name = "txtUsername";
            this.txtUsername.Size = new Size(210, 25);

            //
            // lblFullName & txtFullName
            //
            this.lblFullName.AutoSize = true;
            this.lblFullName.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.lblFullName.ForeColor = Color.FromArgb(30, 41, 59);
            this.lblFullName.Location = new Point(246, 16);
            this.lblFullName.Name = "lblFullName";
            this.lblFullName.Text = "Họ và tên:";

            this.txtFullName.Font = new Font("Segoe UI", 10F);
            this.txtFullName.Location = new Point(246, 38);
            this.txtFullName.Name = "txtFullName";
            this.txtFullName.Size = new Size(240, 25);

            //
            // lblPassword & txtPassword
            //
            this.lblPassword.AutoSize = true;
            this.lblPassword.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.lblPassword.ForeColor = Color.FromArgb(30, 41, 59);
            this.lblPassword.Location = new Point(504, 16);
            this.lblPassword.Name = "lblPassword";
            this.lblPassword.Text = "Mật khẩu khởi tạo:";

            this.txtPassword.Font = new Font("Segoe UI", 10F);
            this.txtPassword.Location = new Point(504, 38);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.Size = new Size(210, 25);
            this.txtPassword.UseSystemPasswordChar = true;

            //
            // lblRole & cboRole
            //
            this.lblRole.AutoSize = true;
            this.lblRole.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.lblRole.ForeColor = Color.FromArgb(30, 41, 59);
            this.lblRole.Location = new Point(732, 16);
            this.lblRole.Name = "lblRole";
            this.lblRole.Text = "Vai trò:";

            this.cboRole.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cboRole.Font = new Font("Segoe UI", 10F);
            this.cboRole.FormattingEnabled = true;
            this.cboRole.Items.AddRange(new object[] { "Admin", "Cashier", "Warehouse" });
            this.cboRole.Location = new Point(732, 38);
            this.cboRole.Name = "cboRole";
            this.cboRole.Size = new Size(205, 25);

            //
            // btnAddUser
            //
            this.btnAddUser.BackColor = Color.FromArgb(41, 100, 180);
            this.btnAddUser.Cursor = Cursors.Hand;
            this.btnAddUser.FlatAppearance.BorderSize = 0;
            this.btnAddUser.FlatStyle = FlatStyle.Flat;
            this.btnAddUser.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.btnAddUser.ForeColor = Color.White;
            this.btnAddUser.Location = new Point(18, 86);
            this.btnAddUser.Name = "btnAddUser";
            this.btnAddUser.Size = new Size(165, 38);
            this.btnAddUser.Text = "Thêm người dùng";
            this.btnAddUser.UseVisualStyleBackColor = false;
            this.btnAddUser.Click += new EventHandler(this.btnAddUser_Click);

            //
            // btnResetPassword
            //
            this.btnResetPassword.BackColor = Color.FromArgb(217, 119, 6);
            this.btnResetPassword.Cursor = Cursors.Hand;
            this.btnResetPassword.FlatAppearance.BorderSize = 0;
            this.btnResetPassword.FlatStyle = FlatStyle.Flat;
            this.btnResetPassword.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.btnResetPassword.ForeColor = Color.White;
            this.btnResetPassword.Location = new Point(198, 86);
            this.btnResetPassword.Name = "btnResetPassword";
            this.btnResetPassword.Size = new Size(195, 38);
            this.btnResetPassword.Text = "Đặt lại mật khẩu (123456)";
            this.btnResetPassword.UseVisualStyleBackColor = false;
            this.btnResetPassword.Click += new EventHandler(this.btnResetPassword_Click);

            //
            // btnToggleLock
            //
            this.btnToggleLock.BackColor = Color.FromArgb(185, 28, 28);
            this.btnToggleLock.Cursor = Cursors.Hand;
            this.btnToggleLock.FlatAppearance.BorderSize = 0;
            this.btnToggleLock.FlatStyle = FlatStyle.Flat;
            this.btnToggleLock.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.btnToggleLock.ForeColor = Color.White;
            this.btnToggleLock.Location = new Point(408, 86);
            this.btnToggleLock.Name = "btnToggleLock";
            this.btnToggleLock.Size = new Size(185, 38);
            this.btnToggleLock.Text = "Khóa / Mở khóa TK";
            this.btnToggleLock.UseVisualStyleBackColor = false;
            this.btnToggleLock.Click += new EventHandler(this.btnToggleLock_Click);

            //
            // btnRefresh
            //
            this.btnRefresh.BackColor = Color.FromArgb(71, 85, 105);
            this.btnRefresh.Cursor = Cursors.Hand;
            this.btnRefresh.FlatAppearance.BorderSize = 0;
            this.btnRefresh.FlatStyle = FlatStyle.Flat;
            this.btnRefresh.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.btnRefresh.ForeColor = Color.White;
            this.btnRefresh.Location = new Point(608, 86);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new Size(135, 38);
            this.btnRefresh.Text = "Làm mới";
            this.btnRefresh.UseVisualStyleBackColor = false;
            this.btnRefresh.Click += new EventHandler(this.btnRefresh_Click);

            //
            // dgvUsers
            //
            this.dgvUsers.AllowUserToAddRows = false;
            this.dgvUsers.AllowUserToDeleteRows = false;
            this.dgvUsers.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            this.dgvUsers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvUsers.BackgroundColor = Color.White;
            this.dgvUsers.BorderStyle = BorderStyle.None;
            this.dgvUsers.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            this.dgvUsers.ColumnHeadersHeight = 36;
            this.dgvUsers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvUsers.EnableHeadersVisualStyles = false;
            this.dgvUsers.Location = new Point(20, 180);
            this.dgvUsers.MultiSelect = false;
            this.dgvUsers.Name = "dgvUsers";
            this.dgvUsers.ReadOnly = true;
            this.dgvUsers.RowHeadersVisible = false;
            this.dgvUsers.RowTemplate.Height = 32;
            this.dgvUsers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvUsers.Size = new Size(960, 380);

            this.dgvUsers.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(24, 30, 48);
            this.dgvUsers.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            this.dgvUsers.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.dgvUsers.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F);
            this.dgvUsers.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);

            //
            // FormUserManagement
            //
            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.AutoScroll = true;
            this.BackColor = Color.FromArgb(244, 245, 247);
            this.ClientSize = new Size(1000, 580);
            this.Controls.Add(this.dgvUsers);
            this.Controls.Add(this.panelTopForm);
            this.Name = "FormUserManagement";
            this.Text = "Quản lý người dùng - Family Fresh";
            this.Load += new EventHandler(this.FormUserManagement_Load);

            this.panelTopForm.ResumeLayout(false);
            this.panelTopForm.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUsers)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
