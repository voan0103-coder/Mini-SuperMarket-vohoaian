namespace MiniSupermarket.WinForms
{
    partial class FormMain
    {
        private System.ComponentModel.IContainer? components = null;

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
            lblTitle = new Label();
            lblUserInfo = new Label();
            btnCategories = new Button();
            btnCustomers = new Button();
            btnLogout = new Button();
            btnExit = new Button();
            SuspendLayout();

            // lblTitle
            lblTitle.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblTitle.Location = new Point(20, 22);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(440, 32);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "HỆ THỐNG QUẢN LÝ SIÊU THỊ MINI";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;

            // lblUserInfo
            lblUserInfo.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            lblUserInfo.ForeColor = Color.FromArgb(40, 80, 140);
            lblUserInfo.Location = new Point(20, 62);
            lblUserInfo.Name = "lblUserInfo";
            lblUserInfo.Size = new Size(440, 25);
            lblUserInfo.TabIndex = 1;
            lblUserInfo.Text = "Tài khoản: ...   |   Quyền hạn: ...";
            lblUserInfo.TextAlign = ContentAlignment.MiddleCenter;

            // btnCategories
            btnCategories.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnCategories.Location = new Point(75, 110);
            btnCategories.Name = "btnCategories";
            btnCategories.Size = new Size(330, 45);
            btnCategories.TabIndex = 2;
            btnCategories.Text = "Quản lý danh mục";
            btnCategories.UseVisualStyleBackColor = true;
            btnCategories.Click += btnCategories_Click;

            // btnCustomers
            btnCustomers.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnCustomers.Location = new Point(75, 170);
            btnCustomers.Name = "btnCustomers";
            btnCustomers.Size = new Size(330, 45);
            btnCustomers.TabIndex = 3;
            btnCustomers.Text = "Quản lý khách hàng";
            btnCustomers.UseVisualStyleBackColor = true;
            btnCustomers.Click += btnCustomers_Click;

            // btnLogout
            btnLogout.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            btnLogout.Location = new Point(75, 240);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(155, 38);
            btnLogout.TabIndex = 4;
            btnLogout.Text = "Đăng xuất";
            btnLogout.UseVisualStyleBackColor = true;
            btnLogout.Click += btnLogout_Click;

            // btnExit
            btnExit.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            btnExit.Location = new Point(250, 240);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(155, 38);
            btnExit.TabIndex = 5;
            btnExit.Text = "Thoát";
            btnExit.UseVisualStyleBackColor = true;
            btnExit.Click += btnExit_Click;

            // FormMain
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(480, 310);
            Controls.Add(btnExit);
            Controls.Add(btnLogout);
            Controls.Add(btnCustomers);
            Controls.Add(btnCategories);
            Controls.Add(lblUserInfo);
            Controls.Add(lblTitle);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Hệ thống Quản lý Siêu thị Mini";
            Load += FormMain_Load;
            ResumeLayout(false);
        }

        private Label lblTitle = null!;
        private Label lblUserInfo = null!;
        private Button btnCategories = null!;
        private Button btnCustomers = null!;
        private Button btnLogout = null!;
        private Button btnExit = null!;
    }
}
