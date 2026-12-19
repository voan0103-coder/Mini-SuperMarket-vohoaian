namespace MiniSupermarket.WinForms
{
    partial class FormProductManagement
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
            lblSearch = new Label();
            txtKeyword = new TextBox();
            btnSearch = new Button();
            lblFilterCat = new Label();
            cboFilterCategory = new ComboBox();
            btnLoad = new Button();
            dgvProducts = new DataGridView();
            lblId = new Label();
            txtProductId = new TextBox();
            lblBarcode = new Label();
            txtBarcode = new TextBox();
            lblProductName = new Label();
            txtProductName = new TextBox();
            lblCategory = new Label();
            cboCategory = new ComboBox();
            lblPrice = new Label();
            txtPrice = new TextBox();
            lblStock = new Label();
            txtStockQuantity = new TextBox();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvProducts).BeginInit();
            SuspendLayout();

            // lblTitle
            lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitle.Location = new Point(20, 14);
            lblTitle.Size = new Size(920, 30);
            lblTitle.Text = "QUẢN LÝ SẢN PHẨM – FAMILY FRESH";

            // Search & Filter bar
            lblSearch.Location = new Point(20, 56);
            lblSearch.Size = new Size(100, 23);
            lblSearch.Text = "Tìm tên / mã vạch:";

            txtKeyword.Location = new Point(125, 53);
            txtKeyword.Size = new Size(210, 23);

            btnSearch.Location = new Point(342, 52);
            btnSearch.Size = new Size(85, 26);
            btnSearch.Text = "Tìm kiếm";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;

            lblFilterCat.Location = new Point(445, 56);
            lblFilterCat.Size = new Size(85, 23);
            lblFilterCat.Text = "Lọc nhóm hàng:";

            cboFilterCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cboFilterCategory.Location = new Point(535, 53);
            cboFilterCategory.Size = new Size(240, 23);
            cboFilterCategory.SelectedIndexChanged += cboFilterCategory_SelectedIndexChanged;

            btnLoad.Location = new Point(790, 52);
            btnLoad.Size = new Size(150, 26);
            btnLoad.Text = "Làm mới danh sách";
            btnLoad.UseVisualStyleBackColor = true;
            btnLoad.Click += btnLoad_Click;

            // dgvProducts
            dgvProducts.AllowUserToAddRows = false;
            dgvProducts.AllowUserToDeleteRows = false;
            dgvProducts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvProducts.Location = new Point(20, 90);
            dgvProducts.MultiSelect = false;
            dgvProducts.ReadOnly = true;
            dgvProducts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProducts.Size = new Size(920, 290);
            dgvProducts.CellClick += dgvProducts_CellClick;

            // Input fields row 1
            lblId.Location = new Point(20, 400);
            lblId.Size = new Size(70, 23);
            lblId.Text = "Mã SP:";

            txtProductId.Location = new Point(95, 397);
            txtProductId.ReadOnly = true;
            txtProductId.Size = new Size(100, 23);

            lblBarcode.Location = new Point(215, 400);
            lblBarcode.Size = new Size(80, 23);
            lblBarcode.Text = "Mã vạch:";

            txtBarcode.Location = new Point(300, 397);
            txtBarcode.Size = new Size(220, 23);

            lblCategory.Location = new Point(540, 400);
            lblCategory.Size = new Size(85, 23);
            lblCategory.Text = "Nhóm hàng:";

            cboCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cboCategory.Location = new Point(630, 397);
            cboCategory.Size = new Size(310, 23);

            // Input fields row 2
            lblProductName.Location = new Point(20, 438);
            lblProductName.Size = new Size(90, 23);
            lblProductName.Text = "Tên sản phẩm:";

            txtProductName.Location = new Point(115, 435);
            txtProductName.Size = new Size(405, 23);

            lblPrice.Location = new Point(540, 438);
            lblPrice.Size = new Size(85, 23);
            lblPrice.Text = "Giá bán (đ):";

            txtPrice.Location = new Point(630, 435);
            txtPrice.Size = new Size(120, 23);

            lblStock.Location = new Point(765, 438);
            lblStock.Size = new Size(65, 23);
            lblStock.Text = "Tồn kho:";

            txtStockQuantity.Location = new Point(835, 435);
            txtStockQuantity.Size = new Size(105, 23);
            txtStockQuantity.Text = "0";

            // Action buttons
            btnAdd.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnAdd.Location = new Point(20, 478);
            btnAdd.Size = new Size(150, 34);
            btnAdd.Text = "Thêm mới";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;

            btnUpdate.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnUpdate.Location = new Point(185, 478);
            btnUpdate.Size = new Size(150, 34);
            btnUpdate.Text = "Cập nhật";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;

            btnDelete.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnDelete.Location = new Point(350, 478);
            btnDelete.Size = new Size(170, 34);
            btnDelete.Text = "Xóa";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;

            // FormProductManagement
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            ClientSize = new Size(960, 530);
            Controls.AddRange(new Control[]
            {
                lblTitle, lblSearch, txtKeyword, btnSearch, lblFilterCat, cboFilterCategory, btnLoad,
                dgvProducts, lblId, txtProductId, lblBarcode, txtBarcode, lblCategory, cboCategory,
                lblProductName, txtProductName, lblPrice, txtPrice, lblStock, txtStockQuantity,
                btnAdd, btnUpdate, btnDelete
            });
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "FormProductManagement";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Quản lý Sản phẩm";
            Load += FormProductManagement_Load;
            ((System.ComponentModel.ISupportInitialize)dgvProducts).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private Label lblTitle = null!;
        private Label lblSearch = null!;
        private TextBox txtKeyword = null!;
        private Button btnSearch = null!;
        private Label lblFilterCat = null!;
        private ComboBox cboFilterCategory = null!;
        private Button btnLoad = null!;
        private DataGridView dgvProducts = null!;
        private Label lblId = null!;
        private TextBox txtProductId = null!;
        private Label lblBarcode = null!;
        private TextBox txtBarcode = null!;
        private Label lblProductName = null!;
        private TextBox txtProductName = null!;
        private Label lblCategory = null!;
        private ComboBox cboCategory = null!;
        private Label lblPrice = null!;
        private TextBox txtPrice = null!;
        private Label lblStock = null!;
        private TextBox txtStockQuantity = null!;
        private Button btnAdd = null!;
        private Button btnUpdate = null!;
        private Button btnDelete = null!;
    }
}
