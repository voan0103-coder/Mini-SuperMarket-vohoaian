namespace MiniSupermarket.WinForms
{
    partial class FormOrderManagement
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
            txtKeyword = new TextBox();
            chkUseDateFilter = new CheckBox();
            dtpFromDate = new DateTimePicker();
            lblTo = new Label();
            dtpToDate = new DateTimePicker();
            cboStatus = new ComboBox();
            btnSearch = new Button();
            btnLoad = new Button();
            btnCancelOrder = new Button();
            lblOrdersHeader = new Label();
            dgvOrders = new DataGridView();
            lblDetailsHeader = new Label();
            dgvOrderDetails = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvOrders).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvOrderDetails).BeginInit();
            SuspendLayout();

            lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitle.Location = new Point(20, 12);
            lblTitle.Size = new Size(980, 28);
            lblTitle.Text = "QUẢN LÝ HÓA ĐƠN – FAMILY FRESH";

            txtKeyword.Location = new Point(20, 52);
            txtKeyword.PlaceholderText = "Mã HĐ, tên khách, SĐT...";
            txtKeyword.Size = new Size(190, 23);

            chkUseDateFilter.Location = new Point(220, 54);
            chkUseDateFilter.Size = new Size(80, 20);
            chkUseDateFilter.Text = "Lọc ngày:";

            dtpFromDate.Format = DateTimePickerFormat.Short;
            dtpFromDate.Location = new Point(302, 52);
            dtpFromDate.Size = new Size(110, 23);

            lblTo.Location = new Point(416, 55);
            lblTo.Size = new Size(25, 20);
            lblTo.Text = "đến";

            dtpToDate.Format = DateTimePickerFormat.Short;
            dtpToDate.Location = new Point(445, 52);
            dtpToDate.Size = new Size(110, 23);

            cboStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cboStatus.Location = new Point(565, 52);
            cboStatus.Size = new Size(110, 23);

            btnSearch.Location = new Point(685, 51);
            btnSearch.Size = new Size(85, 26);
            btnSearch.Text = "Tìm kiếm";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;

            btnLoad.Location = new Point(778, 51);
            btnLoad.Size = new Size(95, 26);
            btnLoad.Text = "Làm mới";
            btnLoad.UseVisualStyleBackColor = true;
            btnLoad.Click += btnLoad_Click;

            btnCancelOrder.Location = new Point(880, 51);
            btnCancelOrder.Size = new Size(165, 26);
            btnCancelOrder.Text = "Hủy hóa đơn & Hoàn kho";
            btnCancelOrder.UseVisualStyleBackColor = true;
            btnCancelOrder.Click += btnCancelOrder_Click;

            lblOrdersHeader.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblOrdersHeader.Location = new Point(20, 88);
            lblOrdersHeader.Size = new Size(400, 20);
            lblOrdersHeader.Text = "Danh sách hóa đơn (nhấp chọn để xem chi tiết):";

            dgvOrders.AllowUserToAddRows = false;
            dgvOrders.AllowUserToDeleteRows = false;
            dgvOrders.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvOrders.Location = new Point(20, 112);
            dgvOrders.MultiSelect = false;
            dgvOrders.ReadOnly = true;
            dgvOrders.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvOrders.Size = new Size(1025, 225);
            dgvOrders.CellClick += dgvOrders_CellClick;

            lblDetailsHeader.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblDetailsHeader.Location = new Point(20, 348);
            lblDetailsHeader.Size = new Size(400, 20);
            lblDetailsHeader.Text = "Chi tiết các mặt hàng trong hóa đơn đã chọn:";

            dgvOrderDetails.AllowUserToAddRows = false;
            dgvOrderDetails.AllowUserToDeleteRows = false;
            dgvOrderDetails.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvOrderDetails.Location = new Point(20, 372);
            dgvOrderDetails.MultiSelect = false;
            dgvOrderDetails.ReadOnly = true;
            dgvOrderDetails.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvOrderDetails.Size = new Size(1025, 195);

            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1065, 585);
            Controls.AddRange(new Control[]
            {
                lblTitle, txtKeyword, chkUseDateFilter, dtpFromDate, lblTo, dtpToDate,
                cboStatus, btnSearch, btnLoad, btnCancelOrder,
                lblOrdersHeader, dgvOrders, lblDetailsHeader, dgvOrderDetails
            });
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "FormOrderManagement";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Quản lý Hóa đơn";
            Load += FormOrderManagement_Load;
            ((System.ComponentModel.ISupportInitialize)dgvOrders).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvOrderDetails).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private Label lblTitle = null!;
        private TextBox txtKeyword = null!;
        private CheckBox chkUseDateFilter = null!;
        private DateTimePicker dtpFromDate = null!;
        private Label lblTo = null!;
        private DateTimePicker dtpToDate = null!;
        private ComboBox cboStatus = null!;
        private Button btnSearch = null!;
        private Button btnLoad = null!;
        private Button btnCancelOrder = null!;
        private Label lblOrdersHeader = null!;
        private DataGridView dgvOrders = null!;
        private Label lblDetailsHeader = null!;
        private DataGridView dgvOrderDetails = null!;
    }
}
