namespace SmartStayHotelManagement.Forms.AdminForms
{
    partial class frmAdminLogin
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            txtUsername = new TextBox();
            lblUsername = new Label();
            lblPassword = new Label();
            txtPassword = new TextBox();
            btnLogin = new Button();
            btnExit = new Button();
            btnBack = new Button();
            btnClear = new Button();
            lblTitle = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.Dock = DockStyle.Right;
            label1.Location = new Point(560, 0);
            label1.Name = "label1";
            label1.Size = new Size(400, 540);
            label1.TabIndex = 0;
            // 
            // label2
            // 
            label2.BackColor = Color.FromArgb(200, 155, 60);
            label2.Location = new Point(560, 471);
            label2.Name = "label2";
            label2.Size = new Size(400, 5);
            label2.TabIndex = 1;
            // 
            // label3
            // 
            label3.BackColor = Color.FromArgb(200, 155, 60);
            label3.Location = new Point(560, 64);
            label3.Name = "label3";
            label3.Size = new Size(400, 5);
            label3.TabIndex = 2;
            // 
            // label4
            // 
            label4.Font = new Font("Century Gothic", 28F, FontStyle.Bold);
            label4.Location = new Point(560, 69);
            label4.Name = "label4";
            label4.Size = new Size(400, 112);
            label4.TabIndex = 0;
            label4.Text = "Staff Login";
            label4.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label5
            // 
            label5.Font = new Font("Yu Gothic", 10F, FontStyle.Bold);
            label5.Location = new Point(560, 154);
            label5.Name = "label5";
            label5.Size = new Size(400, 43);
            label5.TabIndex = 4;
            label5.Text = "Welcome Back!\r\nSign in to access your staff workspace";
            label5.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // txtUsername
            // 
            txtUsername.BackColor = Color.FromArgb(31, 36, 45);
            txtUsername.BorderStyle = BorderStyle.FixedSingle;
            txtUsername.Font = new Font("Yu Gothic", 12F);
            txtUsername.ForeColor = Color.FromArgb(248, 250, 251);
            txtUsername.Location = new Point(585, 230);
            txtUsername.Margin = new Padding(5);
            txtUsername.MaxLength = 50;
            txtUsername.Name = "txtUsername";
            txtUsername.PlaceholderText = "👤 Username";
            txtUsername.Size = new Size(350, 33);
            txtUsername.TabIndex = 1;
            txtUsername.Enter += txtUsername_Enter;
            txtUsername.Leave += txtUsername_Leave;
            // 
            // lblUsername
            // 
            lblUsername.AutoSize = true;
            lblUsername.Font = new Font("Yu Gothic", 10F);
            lblUsername.Location = new Point(587, 210);
            lblUsername.Name = "lblUsername";
            lblUsername.Size = new Size(92, 18);
            lblUsername.TabIndex = 6;
            lblUsername.Text = "👤 Username";
            lblUsername.Visible = false;
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Font = new Font("Yu Gothic", 10F);
            lblPassword.Location = new Point(587, 280);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(89, 18);
            lblPassword.TabIndex = 8;
            lblPassword.Text = "🔑 Password";
            lblPassword.Visible = false;
            // 
            // txtPassword
            // 
            txtPassword.BackColor = Color.FromArgb(31, 36, 45);
            txtPassword.BorderStyle = BorderStyle.FixedSingle;
            txtPassword.Font = new Font("Yu Gothic", 12F);
            txtPassword.ForeColor = Color.FromArgb(248, 250, 251);
            txtPassword.Location = new Point(585, 300);
            txtPassword.Margin = new Padding(5);
            txtPassword.MaxLength = 50;
            txtPassword.Name = "txtPassword";
            txtPassword.PlaceholderText = "🔑 Password";
            txtPassword.Size = new Size(350, 33);
            txtPassword.TabIndex = 2;
            txtPassword.UseSystemPasswordChar = true;
            txtPassword.Enter += txtPassword_Enter;
            txtPassword.Leave += txtPassword_Leave;
            // 
            // btnLogin
            // 
            btnLogin.BackColor = Color.FromArgb(200, 155, 60);
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.Font = new Font("Century Gothic", 12F, FontStyle.Bold);
            btnLogin.ForeColor = Color.White;
            btnLogin.Location = new Point(587, 355);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(348, 30);
            btnLogin.TabIndex = 3;
            btnLogin.Text = "Login";
            btnLogin.UseVisualStyleBackColor = false;
            btnLogin.Click += btnLogin_Click;
            // 
            // btnExit
            // 
            btnExit.BackColor = Color.FromArgb(197, 48, 48);
            btnExit.FlatAppearance.BorderSize = 0;
            btnExit.FlatStyle = FlatStyle.Flat;
            btnExit.Font = new Font("Century Gothic", 12F, FontStyle.Bold);
            btnExit.ForeColor = Color.White;
            btnExit.Location = new Point(587, 427);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(348, 30);
            btnExit.TabIndex = 6;
            btnExit.Text = "Exit";
            btnExit.UseVisualStyleBackColor = false;
            btnExit.Click += btnExit_Click;
            // 
            // btnBack
            // 
            btnBack.BackColor = Color.FromArgb(239, 231, 218);
            btnBack.FlatAppearance.BorderSize = 0;
            btnBack.FlatStyle = FlatStyle.Flat;
            btnBack.Font = new Font("Century Gothic", 12F, FontStyle.Bold);
            btnBack.ForeColor = Color.FromArgb(27, 42, 74);
            btnBack.Location = new Point(587, 391);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(170, 30);
            btnBack.TabIndex = 4;
            btnBack.Text = "◀️ Back";
            btnBack.UseVisualStyleBackColor = false;
            btnBack.Click += btnBack_Click;
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.FromArgb(107, 114, 128);
            btnClear.FlatAppearance.BorderSize = 0;
            btnClear.FlatStyle = FlatStyle.Flat;
            btnClear.Font = new Font("Century Gothic", 12F, FontStyle.Bold);
            btnClear.ForeColor = Color.White;
            btnClear.Location = new Point(765, 391);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(170, 30);
            btnClear.TabIndex = 5;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += btnClear_Click;
            // 
            // lblTitle
            // 
            lblTitle.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lblTitle.AutoSize = true;
            lblTitle.BackColor = Color.Transparent;
            lblTitle.FlatStyle = FlatStyle.Popup;
            lblTitle.Font = new Font("Century Gothic", 40F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(248, 247, 244);
            lblTitle.Location = new Point(46, 206);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(461, 128);
            lblTitle.TabIndex = 13;
            lblTitle.Text = "Welcome to\r\nSmartStay Hotels";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // frmAdminLogin
            // 
            AutoScaleMode = AutoScaleMode.None;
            BackColor = Color.FromArgb(27, 42, 74);
            BackgroundImage = Properties.Resources.login_bg;
            BackgroundImageLayout = ImageLayout.Zoom;
            ClientSize = new Size(960, 540);
            ControlBox = false;
            Controls.Add(lblTitle);
            Controls.Add(btnClear);
            Controls.Add(btnBack);
            Controls.Add(btnExit);
            Controls.Add(btnLogin);
            Controls.Add(lblPassword);
            Controls.Add(txtPassword);
            Controls.Add(lblUsername);
            Controls.Add(txtUsername);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            ForeColor = Color.FromArgb(248, 247, 244);
            FormBorderStyle = FormBorderStyle.None;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "frmAdminLogin";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Admin Login";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private TextBox txtUsername;
        private Label lblUsername;
        private Label lblPassword;
        private TextBox txtPassword;
        private Button btnLogin;
        private Button btnExit;
        private Button btnBack;
        private Button btnClear;
        private Label lblTitle;
    }
}