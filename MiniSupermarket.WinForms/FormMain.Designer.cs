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
            btnPos = new Button();
            btnCategories = new Button();
            btnProducts = new Button();
            btnCustomers = new Button();
            btnOrders = new Button();
            btnLogout = new Button();
            btnExit = new Button();
            SuspendLayout();

            // lblTitle
            lblTitle.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblTitle.Location = new Point(20, 20);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(440, 32);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "SIÊU THỊ MINI FAMILY FRESH";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;

            // lblUserInfo
            lblUserInfo.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            lblUserInfo.ForeColor = Color.FromArgb(40, 80, 140);
            lblUserInfo.Location = new Point(20, 58);
            lblUserInfo.Name = "lblUserInfo";
            lblUserInfo.Size = new Size(440, 25);
            lblUserInfo.TabIndex = 1;
            lblUserInfo.Text = "Tài khoản: ...   |   Quyền hạn: ...";
            lblUserInfo.TextAlign = ContentAlignment.MiddleCenter;

            // btnPos
            btnPos.BackColor = Color.FromArgb(30, 125, 65);
            btnPos.FlatStyle = FlatStyle.Flat;
            btnPos.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnPos.ForeColor = Color.White;
            btnPos.Location = new Point(75, 100);
            btnPos.Name = "btnPos";
            btnPos.Size = new Size(330, 44);
            btnPos.TabIndex = 2;
            btnPos.Text = "Bán hàng tại quầy (POS)";
            btnPos.UseVisualStyleBackColor = false;
            btnPos.Click += btnPos_Click;

            // btnCategories
            btnCategories.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnCategories.Location = new Point(75, 156);
            btnCategories.Name = "btnCategories";
            btnCategories.Size = new Size(330, 42);
            btnCategories.TabIndex = 3;
            btnCategories.Text = "Quản lý nhóm hàng";
            btnCategories.UseVisualStyleBackColor = true;
            btnCategories.Click += btnCategories_Click;

            // btnProducts
            btnProducts.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnProducts.Location = new Point(75, 210);
            btnProducts.Name = "btnProducts";
            btnProducts.Size = new Size(330, 42);
            btnProducts.TabIndex = 4;
            btnProducts.Text = "Quản lý sản phẩm";
            btnProducts.UseVisualStyleBackColor = true;
            btnProducts.Click += btnProducts_Click;

            // btnCustomers
            btnCustomers.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnCustomers.Location = new Point(75, 264);
            btnCustomers.Name = "btnCustomers";
            btnCustomers.Size = new Size(330, 42);
            btnCustomers.TabIndex = 5;
            btnCustomers.Text = "Quản lý khách hàng";
            btnCustomers.UseVisualStyleBackColor = true;
            btnCustomers.Click += btnCustomers_Click;

            // btnOrders
            btnOrders.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnOrders.Location = new Point(75, 318);
            btnOrders.Name = "btnOrders";
            btnOrders.Size = new Size(330, 42);
            btnOrders.TabIndex = 6;
            btnOrders.Text = "Quản lý hóa đơn";
            btnOrders.UseVisualStyleBackColor = true;
            btnOrders.Click += btnOrders_Click;

            // btnLogout
            btnLogout.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            btnLogout.Location = new Point(75, 380);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(155, 36);
            btnLogout.TabIndex = 7;
            btnLogout.Text = "Đăng xuất";
            btnLogout.UseVisualStyleBackColor = true;
            btnLogout.Click += btnLogout_Click;

            // btnExit
            btnExit.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            btnExit.Location = new Point(250, 380);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(155, 36);
            btnExit.TabIndex = 8;
            btnExit.Text = "Thoát";
            btnExit.UseVisualStyleBackColor = true;
            btnExit.Click += btnExit_Click;

            // FormMain
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(480, 440);
            Controls.Add(btnExit);
            Controls.Add(btnLogout);
            Controls.Add(btnOrders);
            Controls.Add(btnCustomers);
            Controls.Add(btnProducts);
            Controls.Add(btnCategories);
            Controls.Add(btnPos);
            Controls.Add(lblUserInfo);
            Controls.Add(lblTitle);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Siêu thị Mini Family Fresh";
            Load += FormMain_Load;
            ResumeLayout(false);
        }

        private Label lblTitle = null!;
        private Label lblUserInfo = null!;
        private Button btnPos = null!;
        private Button btnCategories = null!;
        private Button btnProducts = null!;
        private Button btnCustomers = null!;
        private Button btnOrders = null!;
        private Button btnLogout = null!;
        private Button btnExit = null!;
    }
}
