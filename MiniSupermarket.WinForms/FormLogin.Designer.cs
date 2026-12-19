namespace MiniSupermarket.WinForms
{
    partial class FormLogin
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
            lblUser = new Label();
            txtUser = new TextBox();
            lblPass = new Label();
            txtPass = new TextBox();
            btnLogin = new Button();
            SuspendLayout();

            // lblTitle
            lblTitle.AutoSize = false;
            lblTitle.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
            lblTitle.Location = new Point(12, 18);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(416, 30);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "ĐĂNG NHẬP – SIÊU THỊ MINI FAMILY FRESH";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;

            // lblUser
            lblUser.AutoSize = true;
            lblUser.Location = new Point(40, 75);
            lblUser.Name = "lblUser";
            lblUser.Size = new Size(64, 15);
            lblUser.TabIndex = 1;
            lblUser.Text = "Tài khoản:";

            // txtUser
            txtUser.Location = new Point(125, 72);
            txtUser.Name = "txtUser";
            txtUser.Size = new Size(215, 23);
            txtUser.TabIndex = 2;

            // lblPass
            lblPass.AutoSize = true;
            lblPass.Location = new Point(40, 115);
            lblPass.Name = "lblPass";
            lblPass.Size = new Size(60, 15);
            lblPass.TabIndex = 3;
            lblPass.Text = "Mật khẩu:";

            // txtPass
            txtPass.Location = new Point(125, 112);
            txtPass.Name = "txtPass";
            txtPass.Size = new Size(215, 23);
            txtPass.TabIndex = 4;
            txtPass.UseSystemPasswordChar = true;

            // btnLogin
            btnLogin.Location = new Point(125, 160);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(215, 35);
            btnLogin.TabIndex = 5;
            btnLogin.Text = "Đăng nhập hệ thống";
            btnLogin.UseVisualStyleBackColor = true;
            btnLogin.Click += btnLogin_Click;

            // FormLogin
            AcceptButton = btnLogin;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(440, 226);
            Controls.Add(btnLogin);
            Controls.Add(txtPass);
            Controls.Add(lblPass);
            Controls.Add(txtUser);
            Controls.Add(lblUser);
            Controls.Add(lblTitle);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "FormLogin";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Đăng nhập – Siêu thị Mini Family Fresh";
            ResumeLayout(false);
            PerformLayout();
        }

        private Label lblTitle = null!;
        private Label lblUser = null!;
        private TextBox txtUser = null!;
        private Label lblPass = null!;
        private TextBox txtPass = null!;
        private Button btnLogin = null!;
    }
}
