namespace MiniSupermarket.WinForms
{
    partial class FormQuickReport
    {
        private System.ComponentModel.IContainer? components = null;

        private Panel panelFilter = null!;
        private Label lblDateLabel = null!;
        private DateTimePicker dtpReportDate = null!;
        private Button btnRunReport = null!;
        private Label lblReportStatus = null!;

        private TableLayoutPanel tblKpiCards = null!;

        private Panel panelOrdersCard = null!;
        private Label lblOrdersTitle = null!;
        private Label lblTotalOrders = null!;

        private Panel panelRevenueCard = null!;
        private Label lblRevenueTitle = null!;
        private Label lblTotalRevenue = null!;

        private Panel panelBestSellerCard = null!;
        private Label lblBestSellerTitle = null!;
        private Label lblBestSeller = null!;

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
            this.panelFilter = new Panel();
            this.lblDateLabel = new Label();
            this.dtpReportDate = new DateTimePicker();
            this.btnRunReport = new Button();
            this.lblReportStatus = new Label();

            this.tblKpiCards = new TableLayoutPanel();

            this.panelOrdersCard = new Panel();
            this.lblOrdersTitle = new Label();
            this.lblTotalOrders = new Label();

            this.panelRevenueCard = new Panel();
            this.lblRevenueTitle = new Label();
            this.lblTotalRevenue = new Label();

            this.panelBestSellerCard = new Panel();
            this.lblBestSellerTitle = new Label();
            this.lblBestSeller = new Label();

            this.panelFilter.SuspendLayout();
            this.tblKpiCards.SuspendLayout();
            this.panelOrdersCard.SuspendLayout();
            this.panelRevenueCard.SuspendLayout();
            this.panelBestSellerCard.SuspendLayout();
            this.SuspendLayout();

            //
            // panelFilter
            //
            this.panelFilter.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.panelFilter.BackColor = Color.White;
            this.panelFilter.Controls.Add(this.lblDateLabel);
            this.panelFilter.Controls.Add(this.dtpReportDate);
            this.panelFilter.Controls.Add(this.btnRunReport);
            this.panelFilter.Controls.Add(this.lblReportStatus);
            this.panelFilter.Location = new Point(24, 22);
            this.panelFilter.Name = "panelFilter";
            this.panelFilter.Size = new Size(952, 76);

            //
            // lblDateLabel
            //
            this.lblDateLabel.AutoSize = true;
            this.lblDateLabel.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            this.lblDateLabel.ForeColor = Color.FromArgb(30, 41, 59);
            this.lblDateLabel.Location = new Point(20, 27);
            this.lblDateLabel.Name = "lblDateLabel";
            this.lblDateLabel.Text = "Chọn ngày báo cáo:";

            //
            // dtpReportDate
            //
            this.dtpReportDate.CustomFormat = "dd/MM/yyyy";
            this.dtpReportDate.Font = new Font("Segoe UI", 10.5F);
            this.dtpReportDate.Format = DateTimePickerFormat.Custom;
            this.dtpReportDate.Location = new Point(176, 23);
            this.dtpReportDate.Name = "dtpReportDate";
            this.dtpReportDate.Size = new Size(165, 26);

            //
            // btnRunReport
            //
            this.btnRunReport.BackColor = Color.FromArgb(41, 100, 180);
            this.btnRunReport.Cursor = Cursors.Hand;
            this.btnRunReport.FlatAppearance.BorderSize = 0;
            this.btnRunReport.FlatStyle = FlatStyle.Flat;
            this.btnRunReport.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnRunReport.ForeColor = Color.White;
            this.btnRunReport.Location = new Point(360, 19);
            this.btnRunReport.Name = "btnRunReport";
            this.btnRunReport.Size = new Size(150, 38);
            this.btnRunReport.Text = "Xem báo cáo";
            this.btnRunReport.UseVisualStyleBackColor = false;
            this.btnRunReport.Click += new EventHandler(this.btnRunReport_Click);

            //
            // lblReportStatus
            //
            this.lblReportStatus.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.lblReportStatus.Font = new Font("Segoe UI", 9.5F, FontStyle.Italic);
            this.lblReportStatus.ForeColor = Color.FromArgb(100, 116, 139);
            this.lblReportStatus.Location = new Point(530, 27);
            this.lblReportStatus.Name = "lblReportStatus";
            this.lblReportStatus.Size = new Size(400, 22);
            this.lblReportStatus.Text = "Sẵn sàng tải dữ liệu báo cáo...";
            this.lblReportStatus.TextAlign = ContentAlignment.MiddleRight;

            //
            // tblKpiCards
            //
            this.tblKpiCards.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.tblKpiCards.ColumnCount = 3;
            this.tblKpiCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33333F));
            this.tblKpiCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33333F));
            this.tblKpiCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33334F));
            this.tblKpiCards.Controls.Add(this.panelOrdersCard, 0, 0);
            this.tblKpiCards.Controls.Add(this.panelRevenueCard, 1, 0);
            this.tblKpiCards.Controls.Add(this.panelBestSellerCard, 2, 0);
            this.tblKpiCards.Location = new Point(24, 120);
            this.tblKpiCards.Name = "tblKpiCards";
            this.tblKpiCards.RowCount = 1;
            this.tblKpiCards.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            this.tblKpiCards.Size = new Size(952, 230);

            //
            // panelOrdersCard
            //
            this.panelOrdersCard.BackColor = Color.FromArgb(41, 100, 180);
            this.panelOrdersCard.Controls.Add(this.lblTotalOrders);
            this.panelOrdersCard.Controls.Add(this.lblOrdersTitle);
            this.panelOrdersCard.Dock = DockStyle.Fill;
            this.panelOrdersCard.Margin = new Padding(0, 0, 12, 0);
            this.panelOrdersCard.Name = "panelOrdersCard";
            this.panelOrdersCard.Padding = new Padding(22);

            this.lblOrdersTitle.Dock = DockStyle.Top;
            this.lblOrdersTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.lblOrdersTitle.ForeColor = Color.FromArgb(219, 234, 254);
            this.lblOrdersTitle.Height = 32;
            this.lblOrdersTitle.Name = "lblOrdersTitle";
            this.lblOrdersTitle.Text = "TỔNG SỐ HÓA ĐƠN";

            this.lblTotalOrders.Dock = DockStyle.Fill;
            this.lblTotalOrders.Font = new Font("Segoe UI", 30F, FontStyle.Bold);
            this.lblTotalOrders.ForeColor = Color.White;
            this.lblTotalOrders.Name = "lblTotalOrders";
            this.lblTotalOrders.Text = "0";
            this.lblTotalOrders.TextAlign = ContentAlignment.MiddleLeft;

            //
            // panelRevenueCard
            //
            this.panelRevenueCard.BackColor = Color.FromArgb(16, 145, 95);
            this.panelRevenueCard.Controls.Add(this.lblTotalRevenue);
            this.panelRevenueCard.Controls.Add(this.lblRevenueTitle);
            this.panelRevenueCard.Dock = DockStyle.Fill;
            this.panelRevenueCard.Margin = new Padding(6, 0, 6, 0);
            this.panelRevenueCard.Name = "panelRevenueCard";
            this.panelRevenueCard.Padding = new Padding(22);

            this.lblRevenueTitle.Dock = DockStyle.Top;
            this.lblRevenueTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.lblRevenueTitle.ForeColor = Color.FromArgb(209, 250, 229);
            this.lblRevenueTitle.Height = 32;
            this.lblRevenueTitle.Name = "lblRevenueTitle";
            this.lblRevenueTitle.Text = "TỔNG DOANH THU";

            this.lblTotalRevenue.Dock = DockStyle.Fill;
            this.lblTotalRevenue.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            this.lblTotalRevenue.ForeColor = Color.White;
            this.lblTotalRevenue.Name = "lblTotalRevenue";
            this.lblTotalRevenue.Text = "0 đ";
            this.lblTotalRevenue.TextAlign = ContentAlignment.MiddleLeft;

            //
            // panelBestSellerCard
            //
            this.panelBestSellerCard.BackColor = Color.FromArgb(217, 119, 6);
            this.panelBestSellerCard.Controls.Add(this.lblBestSeller);
            this.panelBestSellerCard.Controls.Add(this.lblBestSellerTitle);
            this.panelBestSellerCard.Dock = DockStyle.Fill;
            this.panelBestSellerCard.Margin = new Padding(12, 0, 0, 0);
            this.panelBestSellerCard.Name = "panelBestSellerCard";
            this.panelBestSellerCard.Padding = new Padding(22);

            this.lblBestSellerTitle.Dock = DockStyle.Top;
            this.lblBestSellerTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.lblBestSellerTitle.ForeColor = Color.FromArgb(254, 243, 199);
            this.lblBestSellerTitle.Height = 32;
            this.lblBestSellerTitle.Name = "lblBestSellerTitle";
            this.lblBestSellerTitle.Text = "MẶT HÀNG BÁN CHẠY NHẤT";

            this.lblBestSeller.Dock = DockStyle.Fill;
            this.lblBestSeller.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            this.lblBestSeller.ForeColor = Color.White;
            this.lblBestSeller.Name = "lblBestSeller";
            this.lblBestSeller.Text = "Chưa có dữ liệu";
            this.lblBestSeller.TextAlign = ContentAlignment.MiddleLeft;

            //
            // FormQuickReport
            //
            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.AutoScroll = true;
            this.BackColor = Color.FromArgb(244, 245, 247);
            this.ClientSize = new Size(1000, 580);
            this.Controls.Add(this.tblKpiCards);
            this.Controls.Add(this.panelFilter);
            this.Name = "FormQuickReport";
            this.Text = "Báo cáo doanh thu nhanh - Family Fresh";
            this.Load += new EventHandler(this.FormQuickReport_Load);

            this.panelFilter.ResumeLayout(false);
            this.panelFilter.PerformLayout();
            this.tblKpiCards.ResumeLayout(false);
            this.panelOrdersCard.ResumeLayout(false);
            this.panelRevenueCard.ResumeLayout(false);
            this.panelBestSellerCard.ResumeLayout(false);
            this.ResumeLayout(false);
        }
    }
}
