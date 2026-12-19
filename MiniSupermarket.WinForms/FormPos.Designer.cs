namespace MiniSupermarket.WinForms
{
    partial class FormPos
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
            lblLeftHeader = new Label();
            txtProductSearch = new TextBox();
            btnSearchProduct = new Button();
            btnRefreshProducts = new Button();
            dgvProducts = new DataGridView();
            lblQty = new Label();
            nudQuantity = new NumericUpDown();
            btnAddToCart = new Button();
            lblRightHeader = new Label();
            dgvCart = new DataGridView();
            btnIncreaseQty = new Button();
            btnDecreaseQty = new Button();
            btnRemoveItem = new Button();
            btnClearCart = new Button();
            lblCustomer = new Label();
            cboCustomer = new ComboBox();
            lblDiscount = new Label();
            txtDiscount = new TextBox();
            lblPayment = new Label();
            cboPaymentMethod = new ComboBox();
            lblSubTotal = new Label();
            lblSubTotalValue = new Label();
            lblDiscountSummary = new Label();
            lblDiscountValue = new Label();
            lblTotal = new Label();
            lblTotalValue = new Label();
            btnCheckout = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvProducts).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudQuantity).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvCart).BeginInit();
            SuspendLayout();

            // lblTitle
            lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitle.Location = new Point(20, 12);
            lblTitle.Size = new Size(1060, 28);
            lblTitle.Text = "MÀN HÌNH BÁN HÀNG TẠI QUẦY (POS) – FAMILY FRESH";

            // Left panel: Products
            lblLeftHeader.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblLeftHeader.Location = new Point(20, 48);
            lblLeftHeader.Size = new Size(520, 22);
            lblLeftHeader.Text = "Danh sách sản phẩm";

            txtProductSearch.Location = new Point(20, 74);
            txtProductSearch.PlaceholderText = "Nhập tên sản phẩm hoặc mã vạch...";
            txtProductSearch.Size = new Size(310, 23);

            btnSearchProduct.Location = new Point(338, 73);
            btnSearchProduct.Size = new Size(90, 26);
            btnSearchProduct.Text = "Tìm kiếm";
            btnSearchProduct.UseVisualStyleBackColor = true;
            btnSearchProduct.Click += btnSearchProduct_Click;

            btnRefreshProducts.Location = new Point(436, 73);
            btnRefreshProducts.Size = new Size(104, 26);
            btnRefreshProducts.Text = "Làm mới kho";
            btnRefreshProducts.UseVisualStyleBackColor = true;
            btnRefreshProducts.Click += btnRefreshProducts_Click;

            dgvProducts.AllowUserToAddRows = false;
            dgvProducts.AllowUserToDeleteRows = false;
            dgvProducts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvProducts.Location = new Point(20, 108);
            dgvProducts.MultiSelect = false;
            dgvProducts.ReadOnly = true;
            dgvProducts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProducts.Size = new Size(520, 420);

            lblQty.Location = new Point(20, 542);
            lblQty.Size = new Size(65, 23);
            lblQty.Text = "Số lượng:";

            nudQuantity.Location = new Point(90, 539);
            nudQuantity.Maximum = 999;
            nudQuantity.Minimum = 1;
            nudQuantity.Size = new Size(80, 23);
            nudQuantity.Value = 1;

            btnAddToCart.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnAddToCart.Location = new Point(185, 535);
            btnAddToCart.Size = new Size(355, 32);
            btnAddToCart.Text = "Thêm vào giỏ hàng  >>";
            btnAddToCart.UseVisualStyleBackColor = true;
            btnAddToCart.Click += btnAddToCart_Click;

            // Right panel: Cart & Checkout
            lblRightHeader.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblRightHeader.Location = new Point(560, 48);
            lblRightHeader.Size = new Size(520, 22);
            lblRightHeader.Text = "Giỏ hàng hiện tại";

            dgvCart.AllowUserToAddRows = false;
            dgvCart.AllowUserToDeleteRows = false;
            dgvCart.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCart.Location = new Point(560, 74);
            dgvCart.MultiSelect = false;
            dgvCart.ReadOnly = true;
            dgvCart.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCart.Size = new Size(520, 240);

            btnIncreaseQty.Location = new Point(560, 322);
            btnIncreaseQty.Size = new Size(95, 28);
            btnIncreaseQty.Text = "+ Tăng SL";
            btnIncreaseQty.UseVisualStyleBackColor = true;
            btnIncreaseQty.Click += btnIncreaseQty_Click;

            btnDecreaseQty.Location = new Point(662, 322);
            btnDecreaseQty.Size = new Size(95, 28);
            btnDecreaseQty.Text = "- Giảm SL";
            btnDecreaseQty.UseVisualStyleBackColor = true;
            btnDecreaseQty.Click += btnDecreaseQty_Click;

            btnRemoveItem.Location = new Point(764, 322);
            btnRemoveItem.Size = new Size(145, 28);
            btnRemoveItem.Text = "Xóa sản phẩm chọn";
            btnRemoveItem.UseVisualStyleBackColor = true;
            btnRemoveItem.Click += btnRemoveItem_Click;

            btnClearCart.Location = new Point(918, 322);
            btnClearCart.Size = new Size(162, 28);
            btnClearCart.Text = "Xóa toàn bộ giỏ";
            btnClearCart.UseVisualStyleBackColor = true;
            btnClearCart.Click += btnClearCart_Click;

            lblCustomer.Location = new Point(560, 366);
            lblCustomer.Size = new Size(110, 23);
            lblCustomer.Text = "Khách hàng:";

            cboCustomer.DropDownStyle = ComboBoxStyle.DropDownList;
            cboCustomer.Location = new Point(675, 363);
            cboCustomer.Size = new Size(405, 23);

            lblDiscount.Location = new Point(560, 400);
            lblDiscount.Size = new Size(110, 23);
            lblDiscount.Text = "Giảm giá (đ):";

            txtDiscount.Location = new Point(675, 397);
            txtDiscount.Size = new Size(150, 23);
            txtDiscount.Text = "0";
            txtDiscount.TextChanged += txtDiscount_TextChanged;

            lblPayment.Location = new Point(840, 400);
            lblPayment.Size = new Size(85, 23);
            lblPayment.Text = "Thanh toán:";

            cboPaymentMethod.DropDownStyle = ComboBoxStyle.DropDownList;
            cboPaymentMethod.Location = new Point(925, 397);
            cboPaymentMethod.Size = new Size(155, 23);

            // Totals summary
            lblSubTotal.Location = new Point(560, 438);
            lblSubTotal.Size = new Size(120, 22);
            lblSubTotal.Text = "Tạm tính:";

            lblSubTotalValue.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblSubTotalValue.Location = new Point(880, 438);
            lblSubTotalValue.Size = new Size(200, 22);
            lblSubTotalValue.Text = "0 đ";
            lblSubTotalValue.TextAlign = ContentAlignment.MiddleRight;

            lblDiscountSummary.Location = new Point(560, 464);
            lblDiscountSummary.Size = new Size(120, 22);
            lblDiscountSummary.Text = "Giảm giá:";

            lblDiscountValue.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            lblDiscountValue.Location = new Point(880, 464);
            lblDiscountValue.Size = new Size(200, 22);
            lblDiscountValue.Text = "0 đ";
            lblDiscountValue.TextAlign = ContentAlignment.MiddleRight;

            lblTotal.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblTotal.Location = new Point(560, 492);
            lblTotal.Size = new Size(180, 28);
            lblTotal.Text = "TỔNG CỘNG:";

            lblTotalValue.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblTotalValue.ForeColor = Color.DarkRed;
            lblTotalValue.Location = new Point(820, 492);
            lblTotalValue.Size = new Size(260, 28);
            lblTotalValue.Text = "0 đ";
            lblTotalValue.TextAlign = ContentAlignment.MiddleRight;

            btnCheckout.BackColor = Color.FromArgb(30, 125, 65);
            btnCheckout.FlatStyle = FlatStyle.Flat;
            btnCheckout.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnCheckout.ForeColor = Color.White;
            btnCheckout.Location = new Point(560, 530);
            btnCheckout.Size = new Size(520, 40);
            btnCheckout.Text = "THANH TOÁN & LẬP HÓA ĐƠN";
            btnCheckout.UseVisualStyleBackColor = false;
            btnCheckout.Click += btnCheckout_Click;

            // FormPos
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1100, 588);
            Controls.AddRange(new Control[]
            {
                lblTitle, lblLeftHeader, txtProductSearch, btnSearchProduct, btnRefreshProducts,
                dgvProducts, lblQty, nudQuantity, btnAddToCart, lblRightHeader, dgvCart,
                btnIncreaseQty, btnDecreaseQty, btnRemoveItem, btnClearCart,
                lblCustomer, cboCustomer, lblDiscount, txtDiscount, lblPayment, cboPaymentMethod,
                lblSubTotal, lblSubTotalValue, lblDiscountSummary, lblDiscountValue,
                lblTotal, lblTotalValue, btnCheckout
            });
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "FormPos";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Bán hàng tại quầy (POS)";
            Load += FormPos_Load;
            ((System.ComponentModel.ISupportInitialize)dgvProducts).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudQuantity).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvCart).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private Label lblTitle = null!;
        private Label lblLeftHeader = null!;
        private TextBox txtProductSearch = null!;
        private Button btnSearchProduct = null!;
        private Button btnRefreshProducts = null!;
        private DataGridView dgvProducts = null!;
        private Label lblQty = null!;
        private NumericUpDown nudQuantity = null!;
        private Button btnAddToCart = null!;
        private Label lblRightHeader = null!;
        private DataGridView dgvCart = null!;
        private Button btnIncreaseQty = null!;
        private Button btnDecreaseQty = null!;
        private Button btnRemoveItem = null!;
        private Button btnClearCart = null!;
        private Label lblCustomer = null!;
        private ComboBox cboCustomer = null!;
        private Label lblDiscount = null!;
        private TextBox txtDiscount = null!;
        private Label lblPayment = null!;
        private ComboBox cboPaymentMethod = null!;
        private Label lblSubTotal = null!;
        private Label lblSubTotalValue = null!;
        private Label lblDiscountSummary = null!;
        private Label lblDiscountValue = null!;
        private Label lblTotal = null!;
        private Label lblTotalValue = null!;
        private Button btnCheckout = null!;
    }
}
