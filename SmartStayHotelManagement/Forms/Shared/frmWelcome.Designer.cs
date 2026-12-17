namespace SmartStayHotelManagement.Forms.Shared
{
    partial class frmWelcome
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
            btnGuestLogin = new Button();
            btnStaffLogin = new Button();
            btnExit = new Button();
            lblTitle = new Label();
            label1 = new Label();
            SuspendLayout();
            // 
            // btnGuestLogin
            // 
            btnGuestLogin.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnGuestLogin.BackColor = Color.FromArgb(248, 247, 244);
            btnGuestLogin.FlatAppearance.BorderColor = Color.Goldenrod;
            btnGuestLogin.FlatAppearance.BorderSize = 2;
            btnGuestLogin.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnGuestLogin.ForeColor = Color.FromArgb(17, 28, 51);
            btnGuestLogin.Location = new Point(206, 177);
            btnGuestLogin.Name = "btnGuestLogin";
            btnGuestLogin.Size = new Size(200, 40);
            btnGuestLogin.TabIndex = 2;
            btnGuestLogin.Text = "👤 Guest Login";
            btnGuestLogin.UseVisualStyleBackColor = false;
            btnGuestLogin.Click += btnGuestLogin_Click;
            // 
            // btnStaffLogin
            // 
            btnStaffLogin.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnStaffLogin.BackColor = Color.FromArgb(248, 247, 244);
            btnStaffLogin.FlatAppearance.BorderColor = Color.White;
            btnStaffLogin.FlatAppearance.BorderSize = 0;
            btnStaffLogin.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnStaffLogin.ForeColor = Color.FromArgb(17, 28, 51);
            btnStaffLogin.Location = new Point(206, 223);
            btnStaffLogin.Name = "btnStaffLogin";
            btnStaffLogin.Size = new Size(200, 40);
            btnStaffLogin.TabIndex = 3;
            btnStaffLogin.Text = "🔑 Staff Login";
            btnStaffLogin.UseVisualStyleBackColor = false;
            btnStaffLogin.Click += btnStaffLogin_Click;
            // 
            // btnExit
            // 
            btnExit.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnExit.BackColor = Color.FromArgb(197, 48, 48);
            btnExit.FlatAppearance.BorderColor = Color.White;
            btnExit.FlatAppearance.BorderSize = 0;
            btnExit.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnExit.ForeColor = Color.White;
            btnExit.Location = new Point(206, 269);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(200, 40);
            btnExit.TabIndex = 4;
            btnExit.Text = "❌ Exit";
            btnExit.UseVisualStyleBackColor = false;
            btnExit.Click += btnExit_Click;
            // 
            // lblTitle
            // 
            lblTitle.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lblTitle.AutoSize = true;
            lblTitle.BackColor = Color.Transparent;
            lblTitle.Font = new Font("Century Gothic", 30F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(135, 20);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(342, 94);
            lblTitle.TabIndex = 5;
            lblTitle.Text = "Welcome to\r\nSmartStay Hotels";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Yu Gothic", 12F, FontStyle.Bold);
            label1.ForeColor = Color.White;
            label1.Location = new Point(12, 114);
            label1.Name = "label1";
            label1.Size = new Size(600, 60);
            label1.TabIndex = 6;
            label1.Text = "Comfortable, Reliable hospitality powered by smart technology";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // frmWelcome
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(27, 42, 74);
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(624, 321);
            ControlBox = false;
            Controls.Add(label1);
            Controls.Add(lblTitle);
            Controls.Add(btnExit);
            Controls.Add(btnStaffLogin);
            Controls.Add(btnGuestLogin);
            ForeColor = SystemColors.Control;
            FormBorderStyle = FormBorderStyle.None;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "frmWelcome";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "frmWelcome";
            Load += frmWelcome_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button btnGuestLogin;
        private Button btnStaffLogin;
        private Button btnExit;
        private Label lblTitle;
        private Label label1;
    }
}