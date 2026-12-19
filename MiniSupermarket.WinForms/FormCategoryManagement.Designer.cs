namespace MiniSupermarket.WinForms
{
    partial class FormCategoryManagement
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
            lblId = new Label();
            txtId = new TextBox();
            lblCategoryName = new Label();
            txtCategoryName = new TextBox();
            lblDescription = new Label();
            txtDescription = new TextBox();
            lblKeyword = new Label();
            txtKeyword = new TextBox();
            btnSearch = new Button();
            btnLoad = new Button();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            btnOpenCustomers = new Button();
            dgvCategories = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvCategories).BeginInit();
            SuspendLayout();

            // lblTitle
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitle.Location = new Point(20, 15);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(340, 25);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "QUẢN LÝ NHÓM HÀNG – FAMILY FRESH";

            // btnOpenCustomers
            btnOpenCustomers.Location = new Point(620, 15);
            btnOpenCustomers.Name = "btnOpenCustomers";
            btnOpenCustomers.Size = new Size(160, 30);
            btnOpenCustomers.TabIndex = 1;
            btnOpenCustomers.Text = "Quản lý Khách hàng >>";
            btnOpenCustomers.UseVisualStyleBackColor = true;
            btnOpenCustomers.Click += btnOpenCustomers_Click;

            // lblId
            lblId.AutoSize = true;
            lblId.Location = new Point(20, 65);
            lblId.Name = "lblId";
            lblId.Size = new Size(72, 15);
            lblId.TabIndex = 2;
            lblId.Text = "Mã nhóm:";

            // txtId
            txtId.Location = new Point(120, 62);
            txtId.Name = "txtId";
            txtId.ReadOnly = true;
            txtId.Size = new Size(120, 23);
            txtId.TabIndex = 3;

            // lblCategoryName
            lblCategoryName.AutoSize = true;
            lblCategoryName.Location = new Point(20, 100);
            lblCategoryName.Name = "lblCategoryName";
            lblCategoryName.Size = new Size(92, 15);
            lblCategoryName.TabIndex = 4;
            lblCategoryName.Text = "Tên nhóm hàng:";

            // txtCategoryName
            txtCategoryName.Location = new Point(120, 97);
            txtCategoryName.Name = "txtCategoryName";
            txtCategoryName.Size = new Size(280, 23);
            txtCategoryName.TabIndex = 5;

            // lblDescription
            lblDescription.AutoSize = true;
            lblDescription.Location = new Point(420, 100);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(45, 15);
            lblDescription.TabIndex = 6;
            lblDescription.Text = "Mô tả:";

            // txtDescription
            txtDescription.Location = new Point(480, 97);
            txtDescription.Name = "txtDescription";
            txtDescription.Size = new Size(300, 23);
            txtDescription.TabIndex = 7;

            // btnLoad
            btnLoad.Location = new Point(20, 140);
            btnLoad.Name = "btnLoad";
            btnLoad.Size = new Size(90, 32);
            btnLoad.TabIndex = 8;
            btnLoad.Text = "Tải lại";
            btnLoad.UseVisualStyleBackColor = true;
            btnLoad.Click += btnLoad_Click;

            // btnAdd
            btnAdd.Location = new Point(120, 140);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(90, 32);
            btnAdd.TabIndex = 9;
            btnAdd.Text = "Thêm";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;

            // btnUpdate
            btnUpdate.Location = new Point(220, 140);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(90, 32);
            btnUpdate.TabIndex = 10;
            btnUpdate.Text = "Sửa";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;

            // btnDelete
            btnDelete.Location = new Point(320, 140);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(135, 32);
            btnDelete.TabIndex = 11;
            btnDelete.Text = "Xóa";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;

            // lblKeyword
            lblKeyword.AutoSize = true;
            lblKeyword.Location = new Point(468, 148);
            lblKeyword.Name = "lblKeyword";
            lblKeyword.Size = new Size(57, 15);
            lblKeyword.TabIndex = 12;
            lblKeyword.Text = "Tìm kiếm:";

            // txtKeyword
            txtKeyword.Location = new Point(530, 145);
            txtKeyword.Name = "txtKeyword";
            txtKeyword.Size = new Size(160, 23);
            txtKeyword.TabIndex = 13;

            // btnSearch
            btnSearch.Location = new Point(700, 140);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(80, 32);
            btnSearch.TabIndex = 14;
            btnSearch.Text = "Tìm";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;

            // dgvCategories
            dgvCategories.AllowUserToAddRows = false;
            dgvCategories.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCategories.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCategories.Location = new Point(20, 190);
            dgvCategories.Name = "dgvCategories";
            dgvCategories.ReadOnly = true;
            dgvCategories.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCategories.Size = new Size(760, 270);
            dgvCategories.TabIndex = 15;
            dgvCategories.CellClick += dgvCategories_CellClick;

            // FormCategoryManagement
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            ClientSize = new Size(800, 480);
            Controls.Add(dgvCategories);
            Controls.Add(btnSearch);
            Controls.Add(txtKeyword);
            Controls.Add(lblKeyword);
            Controls.Add(btnDelete);
            Controls.Add(btnUpdate);
            Controls.Add(btnAdd);
            Controls.Add(btnLoad);
            Controls.Add(txtDescription);
            Controls.Add(lblDescription);
            Controls.Add(txtCategoryName);
            Controls.Add(lblCategoryName);
            Controls.Add(txtId);
            Controls.Add(lblId);
            Controls.Add(btnOpenCustomers);
            Controls.Add(lblTitle);
            Name = "FormCategoryManagement";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản lý Danh mục Nhóm hàng";
            Load += FormCategoryManagement_Load;
            ((System.ComponentModel.ISupportInitialize)dgvCategories).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private Label lblTitle = null!;
        private Label lblId = null!;
        private TextBox txtId = null!;
        private Label lblCategoryName = null!;
        private TextBox txtCategoryName = null!;
        private Label lblDescription = null!;
        private TextBox txtDescription = null!;
        private Label lblKeyword = null!;
        private TextBox txtKeyword = null!;
        private Button btnSearch = null!;
        private Button btnLoad = null!;
        private Button btnAdd = null!;
        private Button btnUpdate = null!;
        private Button btnDelete = null!;
        private Button btnOpenCustomers = null!;
        private DataGridView dgvCategories = null!;
    }
}
