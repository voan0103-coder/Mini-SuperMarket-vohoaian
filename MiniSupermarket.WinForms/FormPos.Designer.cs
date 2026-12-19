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
            lblBarcodeScan = new Label();
            txtBarcode = new TextBox();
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
            lblCustomerPhone = new Label();
            txtCustomerPhone = new TextBox();
            btnFindCustomer = new Button();
            lblCustomerName = new Label();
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
            lblTotalAmount = new Label();
            lblCashReceived = new Label();
            txtCashReceived = new TextBox();
            lblChangeTitle = new Label();
            lblChange = new Label();
            btnCheckout = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvProducts).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudQuantity).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvCart).BeginInit();
            SuspendLayout();

            // lblTitle
            lblTitle.Font = new Font("Segoe UI", 13.5F, FontStyle.Bold);
            lblTitle.Location = new Point(12, 10);
            lblTitle.Size = new Size(996, 28);
            lblTitle.Text = "MÀN HÌNH BÁN HÀNG TẠI QUẦY (POS) – FAMILY FRESH";

            // Left panel: Barcode scan & Products (~496px)
            lblBarcodeScan.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblBarcodeScan.Location = new Point(12, 46);
            lblBarcodeScan.Size = new Size(92, 23);
            lblBarcodeScan.Text = "Quét mã vạch:";

            txtBarcode.Location = new Point(106, 43);
            txtBarcode.PlaceholderText = "Quét hoặc nhập mã vạch rồi nhấn Enter...";
            txtBarcode.Size = new Size(402, 23);
            txtBarcode.KeyDown += txtBarcode_KeyDown;

            lblLeftHeader.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblLeftHeader.Location = new Point(12, 74);
            lblLeftHeader.Size = new Size(496, 20);
            lblLeftHeader.Text = "Danh sách sản phẩm";

            txtProductSearch.Location = new Point(12, 98);
            txtProductSearch.PlaceholderText = "Nhập tên sản phẩm hoặc mã vạch...";
            txtProductSearch.Size = new Size(300, 23);

            btnSearchProduct.Location = new Point(318, 97);
            btnSearchProduct.Size = new Size(85, 25);
            btnSearchProduct.Text = "Tìm kiếm";
            btnSearchProduct.UseVisualStyleBackColor = true;
            btnSearchProduct.Click += btnSearchProduct_Click;

            btnRefreshProducts.Location = new Point(409, 97);
            btnRefreshProducts.Size = new Size(99, 25);
            btnRefreshProducts.Text = "Làm mới kho";
            btnRefreshProducts.UseVisualStyleBackColor = true;
            btnRefreshProducts.Click += btnRefreshProducts_Click;

            dgvProducts.AllowUserToAddRows = false;
            dgvProducts.AllowUserToDeleteRows = false;
            dgvProducts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvProducts.Location = new Point(12, 128);
            dgvProducts.MultiSelect = false;
            dgvProducts.ReadOnly = true;
            dgvProducts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProducts.Size = new Size(496, 300);

            lblQty.Location = new Point(12, 442);
            lblQty.Size = new Size(65, 23);
            lblQty.Text = "Số lượng:";

            nudQuantity.Location = new Point(80, 439);
            nudQuantity.Maximum = 999;
            nudQuantity.Minimum = 1;
            nudQuantity.Size = new Size(75, 23);
            nudQuantity.Value = 1;

            btnAddToCart.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnAddToCart.Location = new Point(165, 436);
            btnAddToCart.Size = new Size(343, 34);
            btnAddToCart.Text = "Thêm vào giỏ hàng  >>";
            btnAddToCart.UseVisualStyleBackColor = true;
            btnAddToCart.Click += btnAddToCart_Click;

            // Right panel: Cart & Checkout (~488px)
            lblRightHeader.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblRightHeader.Location = new Point(520, 46);
            lblRightHeader.Size = new Size(488, 20);
            lblRightHeader.Text = "Giỏ hàng hiện tại";

            dgvCart.AllowUserToAddRows = false;
            dgvCart.AllowUserToDeleteRows = false;
            dgvCart.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCart.Location = new Point(520, 70);
            dgvCart.MultiSelect = false;
            dgvCart.ReadOnly = true;
            dgvCart.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCart.Size = new Size(488, 130);

            btnIncreaseQty.Location = new Point(520, 206);
            btnIncreaseQty.Size = new Size(92, 26);
            btnIncreaseQty.Text = "+ Tăng SL";
            btnIncreaseQty.UseVisualStyleBackColor = true;
            btnIncreaseQty.Click += btnIncreaseQty_Click;

            btnDecreaseQty.Location = new Point(618, 206);
            btnDecreaseQty.Size = new Size(92, 26);
            btnDecreaseQty.Text = "- Giảm SL";
            btnDecreaseQty.UseVisualStyleBackColor = true;
            btnDecreaseQty.Click += btnDecreaseQty_Click;

            btnRemoveItem.Location = new Point(716, 206);
            btnRemoveItem.Size = new Size(142, 26);
            btnRemoveItem.Text = "Xóa sản phẩm chọn";
            btnRemoveItem.UseVisualStyleBackColor = true;
            btnRemoveItem.Click += btnRemoveItem_Click;

            btnClearCart.Location = new Point(864, 206);
            btnClearCart.Size = new Size(144, 26);
            btnClearCart.Text = "Xóa toàn bộ giỏ";
            btnClearCart.UseVisualStyleBackColor = true;
            btnClearCart.Click += btnClearCart_Click;

            // Customer phone quick lookup
            lblCustomerPhone.Location = new Point(520, 244);
            lblCustomerPhone.Size = new Size(95, 23);
            lblCustomerPhone.Text = "SĐT khách:";

            txtCustomerPhone.Location = new Point(618, 241);
            txtCustomerPhone.PlaceholderText = "Nhập SĐT + Enter...";
            txtCustomerPhone.Size = new Size(140, 23);
            txtCustomerPhone.KeyDown += txtCustomerPhone_KeyDown;

            btnFindCustomer.Location = new Point(764, 240);
            btnFindCustomer.Size = new Size(66, 25);
            btnFindCustomer.Text = "Tìm KH";
            btnFindCustomer.UseVisualStyleBackColor = true;
            btnFindCustomer.Click += btnFindCustomer_Click;

            lblCustomerName.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblCustomerName.ForeColor = Color.DimGray;
            lblCustomerName.Location = new Point(836, 244);
            lblCustomerName.Size = new Size(172, 23);
            lblCustomerName.Text = "Khách vãng lai";

            lblCustomer.Location = new Point(520, 274);
            lblCustomer.Size = new Size(95, 23);
            lblCustomer.Text = "Khách hàng:";

            cboCustomer.DropDownStyle = ComboBoxStyle.DropDownList;
            cboCustomer.Location = new Point(618, 271);
            cboCustomer.Size = new Size(390, 23);
            cboCustomer.SelectedIndexChanged += cboCustomer_SelectedIndexChanged;

            lblDiscount.Location = new Point(520, 304);
            lblDiscount.Size = new Size(95, 23);
            lblDiscount.Text = "Giảm giá (đ):";

            txtDiscount.Location = new Point(618, 301);
            txtDiscount.Size = new Size(135, 23);
            txtDiscount.Text = "0";
            txtDiscount.TextChanged += txtDiscount_TextChanged;

            lblPayment.Location = new Point(763, 304);
            lblPayment.Size = new Size(80, 23);
            lblPayment.Text = "Thanh toán:";

            cboPaymentMethod.DropDownStyle = ComboBoxStyle.DropDownList;
            cboPaymentMethod.Location = new Point(846, 301);
            cboPaymentMethod.Size = new Size(162, 23);
            cboPaymentMethod.SelectedIndexChanged += cboPaymentMethod_SelectedIndexChanged;

            // Totals summary
            lblSubTotal.Location = new Point(520, 334);
            lblSubTotal.Size = new Size(120, 20);
            lblSubTotal.Text = "Tạm tính:";

            lblSubTotalValue.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblSubTotalValue.Location = new Point(788, 334);
            lblSubTotalValue.Size = new Size(220, 20);
            lblSubTotalValue.Text = "0 đ";
            lblSubTotalValue.TextAlign = ContentAlignment.MiddleRight;

            lblDiscountSummary.Location = new Point(520, 356);
            lblDiscountSummary.Size = new Size(120, 20);
            lblDiscountSummary.Text = "Giảm giá:";

            lblDiscountValue.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            lblDiscountValue.Location = new Point(788, 356);
            lblDiscountValue.Size = new Size(220, 20);
            lblDiscountValue.Text = "0 đ";
            lblDiscountValue.TextAlign = ContentAlignment.MiddleRight;

            lblTotal.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblTotal.Location = new Point(520, 380);
            lblTotal.Size = new Size(170, 26);
            lblTotal.Text = "TỔNG CỘNG:";

            lblTotalAmount.Font = new Font("Segoe UI", 13.5F, FontStyle.Bold);
            lblTotalAmount.ForeColor = Color.DarkRed;
            lblTotalAmount.Location = new Point(748, 379);
            lblTotalAmount.Size = new Size(260, 26);
            lblTotalAmount.Text = "0 đ";
            lblTotalAmount.TextAlign = ContentAlignment.MiddleRight;

            // Cash received & Change
            lblCashReceived.Location = new Point(520, 414);
            lblCashReceived.Size = new Size(115, 23);
            lblCashReceived.Text = "Tiền khách đưa:";

            txtCashReceived.Location = new Point(638, 411);
            txtCashReceived.PlaceholderText = "Nhập tiền khách đưa...";
            txtCashReceived.Size = new Size(370, 23);
            txtCashReceived.TextChanged += txtCashReceived_TextChanged;

            lblChangeTitle.Location = new Point(520, 440);
            lblChangeTitle.Size = new Size(115, 22);
            lblChangeTitle.Text = "Tiền thừa trả:";

            lblChange.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblChange.ForeColor = Color.DimGray;
            lblChange.Location = new Point(638, 440);
            lblChange.Size = new Size(370, 22);
            lblChange.Text = "0 đ";
            lblChange.TextAlign = ContentAlignment.MiddleRight;

            btnCheckout.BackColor = Color.FromArgb(30, 125, 65);
            btnCheckout.FlatStyle = FlatStyle.Flat;
            btnCheckout.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnCheckout.ForeColor = Color.White;
            btnCheckout.Location = new Point(520, 468);
            btnCheckout.Size = new Size(488, 40);
            btnCheckout.Text = "THANH TOÁN & LẬP HÓA ĐƠN (F9)";
            btnCheckout.UseVisualStyleBackColor = false;
            btnCheckout.Click += btnCheckout_Click;

            // FormPos
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            ClientSize = new Size(1020, 520);
            Controls.AddRange(new Control[]
            {
                lblTitle, lblBarcodeScan, txtBarcode, lblLeftHeader, txtProductSearch, btnSearchProduct, btnRefreshProducts,
                dgvProducts, lblQty, nudQuantity, btnAddToCart, lblRightHeader, dgvCart,
                btnIncreaseQty, btnDecreaseQty, btnRemoveItem, btnClearCart,
                lblCustomerPhone, txtCustomerPhone, btnFindCustomer, lblCustomerName,
                lblCustomer, cboCustomer, lblDiscount, txtDiscount, lblPayment, cboPaymentMethod,
                lblSubTotal, lblSubTotalValue, lblDiscountSummary, lblDiscountValue,
                lblTotal, lblTotalAmount, lblCashReceived, txtCashReceived, lblChangeTitle, lblChange, btnCheckout
            });
            FormBorderStyle = FormBorderStyle.FixedDialog;
            KeyPreview = true;
            MaximizeBox = false;
            Name = "FormPos";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Bán hàng tại quầy (POS)";
            Load += FormPos_Load;
            KeyDown += FormPos_KeyDown;
            ((System.ComponentModel.ISupportInitialize)dgvProducts).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudQuantity).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvCart).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private Label lblTitle = null!;
        private Label lblBarcodeScan = null!;
        private TextBox txtBarcode = null!;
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
        private Label lblCustomerPhone = null!;
        private TextBox txtCustomerPhone = null!;
        private Button btnFindCustomer = null!;
        private Label lblCustomerName = null!;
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
        private Label lblTotalAmount = null!;
        private Label lblCashReceived = null!;
        private TextBox txtCashReceived = null!;
        private Label lblChangeTitle = null!;
        private Label lblChange = null!;
        private Button btnCheckout = null!;
    }
}
