namespace MiniSupermarket.WinForms
{
    partial class FormMainShell
    {
        private System.ComponentModel.IContainer? components = null;

        private Panel panelSidebar = null!;
        private Panel panelLogo = null!;
        private Label lblBrandTitle = null!;
        private Label lblBrandSubtitle = null!;
        private Button btnPOS = null!;
        private Button btnCategory = null!;
        private Button btnProduct = null!;
        private Button btnCustomer = null!;
        private Button btnReports = null!;
        private Button btnUserManage = null!;
        private Panel panelUserFooter = null!;
        private Button btnLogout = null!;

        private Panel panelTopHeader = null!;
        private Panel panelHeaderDivider = null!;
        private Label lblTitle = null!;
        private Label lblUserInfo = null!;

        private Panel panelMainContent = null!;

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
            this.panelSidebar = new Panel();
            this.panelLogo = new Panel();
            this.lblBrandTitle = new Label();
            this.lblBrandSubtitle = new Label();
            this.btnPOS = new Button();
            this.btnCategory = new Button();
            this.btnProduct = new Button();
            this.btnCustomer = new Button();
            this.btnReports = new Button();
            this.btnUserManage = new Button();
            this.panelUserFooter = new Panel();
            this.btnLogout = new Button();

            this.panelTopHeader = new Panel();
            this.panelHeaderDivider = new Panel();
            this.lblTitle = new Label();
            this.lblUserInfo = new Label();

            this.panelMainContent = new Panel();

            this.panelSidebar.SuspendLayout();
            this.panelLogo.SuspendLayout();
            this.panelUserFooter.SuspendLayout();
            this.panelTopHeader.SuspendLayout();
            this.SuspendLayout();

            //
            // panelLogo
            //
            this.panelLogo.BackColor = Color.FromArgb(18, 23, 38);
            this.panelLogo.Controls.Add(this.lblBrandSubtitle);
            this.panelLogo.Controls.Add(this.lblBrandTitle);
            this.panelLogo.Dock = DockStyle.Top;
            this.panelLogo.Height = 82;
            this.panelLogo.Name = "panelLogo";
            this.panelLogo.Padding = new Padding(16, 14, 12, 10);

            //
            // lblBrandTitle
            //
            this.lblBrandTitle.AutoSize = true;
            this.lblBrandTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            this.lblBrandTitle.ForeColor = Color.White;
            this.lblBrandTitle.Location = new Point(16, 14);
            this.lblBrandTitle.Name = "lblBrandTitle";
            this.lblBrandTitle.Text = "FAMILY FRESH";

            //
            // lblBrandSubtitle
            //
            this.lblBrandSubtitle.AutoSize = true;
            this.lblBrandSubtitle.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            this.lblBrandSubtitle.ForeColor = Color.FromArgb(176, 190, 214);
            this.lblBrandSubtitle.Location = new Point(18, 46);
            this.lblBrandSubtitle.Name = "lblBrandSubtitle";
            this.lblBrandSubtitle.Text = "Siêu thị Mini POS";

            //
            // btnPOS
            //
            this.btnPOS.BackColor = Color.FromArgb(24, 30, 48);
            this.btnPOS.Cursor = Cursors.Hand;
            this.btnPOS.Dock = DockStyle.Top;
            this.btnPOS.FlatAppearance.BorderSize = 0;
            this.btnPOS.FlatAppearance.MouseOverBackColor = Color.FromArgb(35, 52, 84);
            this.btnPOS.FlatStyle = FlatStyle.Flat;
            this.btnPOS.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            this.btnPOS.ForeColor = Color.White;
            this.btnPOS.Height = 45;
            this.btnPOS.Name = "btnPOS";
            this.btnPOS.Padding = new Padding(16, 0, 0, 0);
            this.btnPOS.Text = "Bán hàng (POS)";
            this.btnPOS.TextAlign = ContentAlignment.MiddleLeft;
            this.btnPOS.UseVisualStyleBackColor = false;
            this.btnPOS.Click += new EventHandler(this.btnPOS_Click);

            //
            // btnCategory
            //
            this.btnCategory.BackColor = Color.FromArgb(24, 30, 48);
            this.btnCategory.Cursor = Cursors.Hand;
            this.btnCategory.Dock = DockStyle.Top;
            this.btnCategory.FlatAppearance.BorderSize = 0;
            this.btnCategory.FlatAppearance.MouseOverBackColor = Color.FromArgb(35, 52, 84);
            this.btnCategory.FlatStyle = FlatStyle.Flat;
            this.btnCategory.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            this.btnCategory.ForeColor = Color.White;
            this.btnCategory.Height = 45;
            this.btnCategory.Name = "btnCategory";
            this.btnCategory.Padding = new Padding(16, 0, 0, 0);
            this.btnCategory.Text = "Quản lý nhóm hàng";
            this.btnCategory.TextAlign = ContentAlignment.MiddleLeft;
            this.btnCategory.UseVisualStyleBackColor = false;
            this.btnCategory.Click += new EventHandler(this.btnCategory_Click);

            //
            // btnProduct
            //
            this.btnProduct.BackColor = Color.FromArgb(24, 30, 48);
            this.btnProduct.Cursor = Cursors.Hand;
            this.btnProduct.Dock = DockStyle.Top;
            this.btnProduct.FlatAppearance.BorderSize = 0;
            this.btnProduct.FlatAppearance.MouseOverBackColor = Color.FromArgb(35, 52, 84);
            this.btnProduct.FlatStyle = FlatStyle.Flat;
            this.btnProduct.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            this.btnProduct.ForeColor = Color.White;
            this.btnProduct.Height = 45;
            this.btnProduct.Name = "btnProduct";
            this.btnProduct.Padding = new Padding(16, 0, 0, 0);
            this.btnProduct.Text = "Quản lý sản phẩm";
            this.btnProduct.TextAlign = ContentAlignment.MiddleLeft;
            this.btnProduct.UseVisualStyleBackColor = false;
            this.btnProduct.Click += new EventHandler(this.btnProduct_Click);

            //
            // btnCustomer
            //
            this.btnCustomer.BackColor = Color.FromArgb(24, 30, 48);
            this.btnCustomer.Cursor = Cursors.Hand;
            this.btnCustomer.Dock = DockStyle.Top;
            this.btnCustomer.FlatAppearance.BorderSize = 0;
            this.btnCustomer.FlatAppearance.MouseOverBackColor = Color.FromArgb(35, 52, 84);
            this.btnCustomer.FlatStyle = FlatStyle.Flat;
            this.btnCustomer.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            this.btnCustomer.ForeColor = Color.White;
            this.btnCustomer.Height = 45;
            this.btnCustomer.Name = "btnCustomer";
            this.btnCustomer.Padding = new Padding(16, 0, 0, 0);
            this.btnCustomer.Text = "Quản lý khách hàng";
            this.btnCustomer.TextAlign = ContentAlignment.MiddleLeft;
            this.btnCustomer.UseVisualStyleBackColor = false;
            this.btnCustomer.Click += new EventHandler(this.btnCustomer_Click);

            //
            // btnReports
            //
            this.btnReports.BackColor = Color.FromArgb(24, 30, 48);
            this.btnReports.Cursor = Cursors.Hand;
            this.btnReports.Dock = DockStyle.Top;
            this.btnReports.FlatAppearance.BorderSize = 0;
            this.btnReports.FlatAppearance.MouseOverBackColor = Color.FromArgb(35, 52, 84);
            this.btnReports.FlatStyle = FlatStyle.Flat;
            this.btnReports.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            this.btnReports.ForeColor = Color.White;
            this.btnReports.Height = 45;
            this.btnReports.Name = "btnReports";
            this.btnReports.Padding = new Padding(16, 0, 0, 0);
            this.btnReports.Text = "Báo cáo doanh thu";
            this.btnReports.TextAlign = ContentAlignment.MiddleLeft;
            this.btnReports.UseVisualStyleBackColor = false;
            this.btnReports.Click += new EventHandler(this.btnReports_Click);

            //
            // btnUserManage
            //
            this.btnUserManage.BackColor = Color.FromArgb(24, 30, 48);
            this.btnUserManage.Cursor = Cursors.Hand;
            this.btnUserManage.Dock = DockStyle.Top;
            this.btnUserManage.FlatAppearance.BorderSize = 0;
            this.btnUserManage.FlatAppearance.MouseOverBackColor = Color.FromArgb(35, 52, 84);
            this.btnUserManage.FlatStyle = FlatStyle.Flat;
            this.btnUserManage.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            this.btnUserManage.ForeColor = Color.White;
            this.btnUserManage.Height = 45;
            this.btnUserManage.Name = "btnUserManage";
            this.btnUserManage.Padding = new Padding(16, 0, 0, 0);
            this.btnUserManage.Text = "Quản lý người dùng";
            this.btnUserManage.TextAlign = ContentAlignment.MiddleLeft;
            this.btnUserManage.UseVisualStyleBackColor = false;
            this.btnUserManage.Click += new EventHandler(this.btnUserManage_Click);

            //
            // panelUserFooter (đặt ngay dưới menu Sidebar để luôn hiển thị trên mọi độ phân giải/DPI)
            //
            this.panelUserFooter.BackColor = Color.FromArgb(24, 30, 48);
            this.panelUserFooter.Controls.Add(this.btnLogout);
            this.panelUserFooter.Dock = DockStyle.Top;
            this.panelUserFooter.Height = 62;
            this.panelUserFooter.Name = "panelUserFooter";
            this.panelUserFooter.Padding = new Padding(14, 16, 14, 6);

            //
            // btnLogout
            //
            this.btnLogout.BackColor = Color.FromArgb(185, 28, 28);
            this.btnLogout.Cursor = Cursors.Hand;
            this.btnLogout.Dock = DockStyle.Fill;
            this.btnLogout.FlatAppearance.BorderSize = 0;
            this.btnLogout.FlatAppearance.MouseOverBackColor = Color.FromArgb(220, 38, 38);
            this.btnLogout.FlatStyle = FlatStyle.Flat;
            this.btnLogout.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnLogout.ForeColor = Color.White;
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Text = "Đăng xuất";
            this.btnLogout.TextAlign = ContentAlignment.MiddleCenter;
            this.btnLogout.UseVisualStyleBackColor = false;
            this.btnLogout.Click += new EventHandler(this.btnLogout_Click);

            //
            // panelSidebar (Dock Top controls are added in reverse visual order)
            //
            this.panelSidebar.BackColor = Color.FromArgb(24, 30, 48);
            this.panelSidebar.Controls.Add(this.panelUserFooter);
            this.panelSidebar.Controls.Add(this.btnUserManage);
            this.panelSidebar.Controls.Add(this.btnReports);
            this.panelSidebar.Controls.Add(this.btnCustomer);
            this.panelSidebar.Controls.Add(this.btnProduct);
            this.panelSidebar.Controls.Add(this.btnCategory);
            this.panelSidebar.Controls.Add(this.btnPOS);
            this.panelSidebar.Controls.Add(this.panelLogo);
            this.panelSidebar.Dock = DockStyle.Left;
            this.panelSidebar.Name = "panelSidebar";
            this.panelSidebar.Width = 230;

            //
            // panelHeaderDivider
            //
            this.panelHeaderDivider.BackColor = Color.FromArgb(226, 232, 240);
            this.panelHeaderDivider.Dock = DockStyle.Bottom;
            this.panelHeaderDivider.Height = 1;
            this.panelHeaderDivider.Name = "panelHeaderDivider";

            //
            // lblTitle
            //
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            this.lblTitle.ForeColor = Color.FromArgb(24, 30, 48);
            this.lblTitle.Location = new Point(22, 16);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Text = "BÀN LÀM VIỆC HỆ THỐNG";

            //
            // lblUserInfo
            //
            this.lblUserInfo.Dock = DockStyle.Right;
            this.lblUserInfo.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.lblUserInfo.ForeColor = Color.FromArgb(51, 65, 85);
            this.lblUserInfo.Name = "lblUserInfo";
            this.lblUserInfo.Padding = new Padding(0, 0, 18, 0);
            this.lblUserInfo.Width = 380;
            this.lblUserInfo.Text = "Nhân viên: --- | Vai trò: [---]";
            this.lblUserInfo.TextAlign = ContentAlignment.MiddleRight;

            //
            // panelTopHeader
            //
            this.panelTopHeader.BackColor = Color.White;
            this.panelTopHeader.Controls.Add(this.lblUserInfo);
            this.panelTopHeader.Controls.Add(this.lblTitle);
            this.panelTopHeader.Controls.Add(this.panelHeaderDivider);
            this.panelTopHeader.Dock = DockStyle.Top;
            this.panelTopHeader.Height = 60;
            this.panelTopHeader.Name = "panelTopHeader";

            //
            // panelMainContent
            //
            this.panelMainContent.AutoScroll = true;
            this.panelMainContent.BackColor = Color.FromArgb(244, 245, 247);
            this.panelMainContent.Dock = DockStyle.Fill;
            this.panelMainContent.Name = "panelMainContent";

            //
            // FormMainShell
            //
            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(1200, 660);
            this.Controls.Add(this.panelMainContent);
            this.Controls.Add(this.panelTopHeader);
            this.Controls.Add(this.panelSidebar);
            this.FormBorderStyle = FormBorderStyle.Sizable;
            this.MinimumSize = new Size(960, 580);
            this.Name = "FormMainShell";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Hệ thống Quản lý Siêu thị Mini Family Fresh";
            this.WindowState = FormWindowState.Maximized;
            this.Load += new EventHandler(this.FormMainShell_Load);
            this.FormClosing += new FormClosingEventHandler(this.FormMainShell_FormClosing);

            this.panelSidebar.ResumeLayout(false);
            this.panelLogo.ResumeLayout(false);
            this.panelLogo.PerformLayout();
            this.panelUserFooter.ResumeLayout(false);
            this.panelTopHeader.ResumeLayout(false);
            this.panelTopHeader.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}
