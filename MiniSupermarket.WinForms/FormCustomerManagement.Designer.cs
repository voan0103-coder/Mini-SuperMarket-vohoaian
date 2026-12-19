namespace MiniSupermarket.WinForms
{
    partial class FormCustomerManagement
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
            lblCustomerId = new Label();
            txtCustomerId = new TextBox();
            lblCustomerName = new Label();
            txtCustomerName = new TextBox();
            lblPhoneNumber = new Label();
            txtPhoneNumber = new TextBox();
            lblAddress = new Label();
            txtAddress = new TextBox();
            lblRewardPoints = new Label();
            txtRewardPoints = new TextBox();
            lblMembershipRank = new Label();
            cboMembershipRank = new ComboBox();
            lblKeyword = new Label();
            txtKeyword = new TextBox();
            btnSearch = new Button();
            btnLoad = new Button();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            dgvCustomers = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvCustomers).BeginInit();
            SuspendLayout();

            // lblTitle
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitle.Location = new Point(20, 15);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(340, 25);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "QUẢN LÝ KHÁCH HÀNG – FAMILY FRESH";

            // lblCustomerId
            lblCustomerId.AutoSize = true;
            lblCustomerId.Location = new Point(20, 62);
            lblCustomerId.Name = "lblCustomerId";
            lblCustomerId.Size = new Size(48, 15);
            lblCustomerId.TabIndex = 1;
            lblCustomerId.Text = "Mã KH:";

            // txtCustomerId
            txtCustomerId.Location = new Point(115, 59);
            txtCustomerId.Name = "txtCustomerId";
            txtCustomerId.ReadOnly = true;
            txtCustomerId.Size = new Size(100, 23);
            txtCustomerId.TabIndex = 2;

            // lblCustomerName
            lblCustomerName.AutoSize = true;
            lblCustomerName.Location = new Point(240, 62);
            lblCustomerName.Name = "lblCustomerName";
            lblCustomerName.Size = new Size(92, 15);
            lblCustomerName.TabIndex = 3;
            lblCustomerName.Text = "Tên khách hàng:";

            // txtCustomerName
            txtCustomerName.Location = new Point(345, 59);
            txtCustomerName.Name = "txtCustomerName";
            txtCustomerName.Size = new Size(210, 23);
            txtCustomerName.TabIndex = 4;

            // lblPhoneNumber
            lblPhoneNumber.AutoSize = true;
            lblPhoneNumber.Location = new Point(575, 62);
            lblPhoneNumber.Name = "lblPhoneNumber";
            lblPhoneNumber.Size = new Size(81, 15);
            lblPhoneNumber.TabIndex = 5;
            lblPhoneNumber.Text = "Số điện thoại:";

            // txtPhoneNumber
            txtPhoneNumber.Location = new Point(665, 59);
            txtPhoneNumber.Name = "txtPhoneNumber";
            txtPhoneNumber.Size = new Size(175, 23);
            txtPhoneNumber.TabIndex = 6;

            // lblAddress
            lblAddress.AutoSize = true;
            lblAddress.Location = new Point(20, 100);
            lblAddress.Name = "lblAddress";
            lblAddress.Size = new Size(49, 15);
            lblAddress.TabIndex = 7;
            lblAddress.Text = "Địa chỉ:";

            // txtAddress
            txtAddress.Location = new Point(115, 97);
            txtAddress.Name = "txtAddress";
            txtAddress.Size = new Size(280, 23);
            txtAddress.TabIndex = 8;

            // lblRewardPoints
            lblRewardPoints.AutoSize = true;
            lblRewardPoints.Location = new Point(415, 100);
            lblRewardPoints.Name = "lblRewardPoints";
            lblRewardPoints.Size = new Size(78, 15);
            lblRewardPoints.TabIndex = 9;
            lblRewardPoints.Text = "Điểm tích lũy:";

            // txtRewardPoints
            txtRewardPoints.Location = new Point(505, 97);
            txtRewardPoints.Name = "txtRewardPoints";
            txtRewardPoints.Size = new Size(90, 23);
            txtRewardPoints.TabIndex = 10;
            txtRewardPoints.Text = "0";

            // lblMembershipRank
            lblMembershipRank.AutoSize = true;
            lblMembershipRank.Location = new Point(610, 100);
            lblMembershipRank.Name = "lblMembershipRank";
            lblMembershipRank.Size = new Size(60, 15);
            lblMembershipRank.TabIndex = 11;
            lblMembershipRank.Text = "Hạng thẻ:";

            // cboMembershipRank
            cboMembershipRank.DropDownStyle = ComboBoxStyle.DropDownList;
            cboMembershipRank.FormattingEnabled = true;
            cboMembershipRank.Items.AddRange(new object[] { "Chuẩn", "Bạc", "Vàng", "Bạch Kim" });
            cboMembershipRank.Location = new Point(680, 97);
            cboMembershipRank.Name = "cboMembershipRank";
            cboMembershipRank.Size = new Size(160, 23);
            cboMembershipRank.TabIndex = 12;

            // btnLoad
            btnLoad.Location = new Point(20, 140);
            btnLoad.Name = "btnLoad";
            btnLoad.Size = new Size(90, 32);
            btnLoad.TabIndex = 13;
            btnLoad.Text = "Tải lại";
            btnLoad.UseVisualStyleBackColor = true;
            btnLoad.Click += btnLoad_Click;

            // btnAdd
            btnAdd.Location = new Point(120, 140);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(90, 32);
            btnAdd.TabIndex = 14;
            btnAdd.Text = "Thêm";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;

            // btnUpdate
            btnUpdate.Location = new Point(220, 140);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(90, 32);
            btnUpdate.TabIndex = 15;
            btnUpdate.Text = "Sửa";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;

            // btnDelete
            btnDelete.Location = new Point(320, 140);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(135, 32);
            btnDelete.TabIndex = 16;
            btnDelete.Text = "Xóa";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;

            // lblKeyword
            lblKeyword.AutoSize = true;
            lblKeyword.Location = new Point(470, 148);
            lblKeyword.Name = "lblKeyword";
            lblKeyword.Size = new Size(57, 15);
            lblKeyword.TabIndex = 17;
            lblKeyword.Text = "Tìm kiếm:";

            // txtKeyword
            txtKeyword.Location = new Point(535, 145);
            txtKeyword.Name = "txtKeyword";
            txtKeyword.Size = new Size(215, 23);
            txtKeyword.TabIndex = 18;

            // btnSearch
            btnSearch.Location = new Point(760, 140);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(80, 32);
            btnSearch.TabIndex = 19;
            btnSearch.Text = "Tìm";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;

            // dgvCustomers
            dgvCustomers.AllowUserToAddRows = false;
            dgvCustomers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCustomers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCustomers.Location = new Point(20, 190);
            dgvCustomers.Name = "dgvCustomers";
            dgvCustomers.ReadOnly = true;
            dgvCustomers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCustomers.Size = new Size(820, 290);
            dgvCustomers.TabIndex = 20;
            dgvCustomers.CellClick += dgvCustomers_CellClick;

            // FormCustomerManagement
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            ClientSize = new Size(860, 500);
            Controls.Add(dgvCustomers);
            Controls.Add(btnSearch);
            Controls.Add(txtKeyword);
            Controls.Add(lblKeyword);
            Controls.Add(btnDelete);
            Controls.Add(btnUpdate);
            Controls.Add(btnAdd);
            Controls.Add(btnLoad);
            Controls.Add(cboMembershipRank);
            Controls.Add(lblMembershipRank);
            Controls.Add(txtRewardPoints);
            Controls.Add(lblRewardPoints);
            Controls.Add(txtAddress);
            Controls.Add(lblAddress);
            Controls.Add(txtPhoneNumber);
            Controls.Add(lblPhoneNumber);
            Controls.Add(txtCustomerName);
            Controls.Add(lblCustomerName);
            Controls.Add(txtCustomerId);
            Controls.Add(lblCustomerId);
            Controls.Add(lblTitle);
            Name = "FormCustomerManagement";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản lý Khách hàng thân thiết";
            Load += FormCustomerManagement_Load;
            ((System.ComponentModel.ISupportInitialize)dgvCustomers).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private Label lblTitle = null!;
        private Label lblCustomerId = null!;
        private TextBox txtCustomerId = null!;
        private Label lblCustomerName = null!;
        private TextBox txtCustomerName = null!;
        private Label lblPhoneNumber = null!;
        private TextBox txtPhoneNumber = null!;
        private Label lblAddress = null!;
        private TextBox txtAddress = null!;
        private Label lblRewardPoints = null!;
        private TextBox txtRewardPoints = null!;
        private Label lblMembershipRank = null!;
        private ComboBox cboMembershipRank = null!;
        private Label lblKeyword = null!;
        private TextBox txtKeyword = null!;
        private Button btnSearch = null!;
        private Button btnLoad = null!;
        private Button btnAdd = null!;
        private Button btnUpdate = null!;
        private Button btnDelete = null!;
        private DataGridView dgvCustomers = null!;
    }
}
