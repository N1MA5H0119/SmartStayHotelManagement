using SmartStayHotelManagement.Forms.Shared;
using SmartStayHotelManagement.Services;

namespace SmartStayHotelManagement.Forms.AdminForms
{
    public partial class frmAdminLogin : Form
    {
        public frmAdminLogin()
        {
            InitializeComponent();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Hide();
            frmWelcome welcome = new();
            welcome.Show();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtUsername.Text = string.Empty;
            txtPassword.Text = string.Empty;

            lblUsername.Visible = false;
            lblPassword.Visible = false;

            txtUsername.Focus();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Do you want to exit?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
                Application.Exit();
        }

        private void txtUsername_Enter(object sender, EventArgs e)
        {
            lblUsername.Visible = true;
        }

        private void txtUsername_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtUsername.Text))
                lblUsername.Visible = false;
        }

        private void txtPassword_Enter(object sender, EventArgs e)
        {
            lblPassword.Visible = true;
        }

        private void txtPassword_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtPassword.Text))
                lblPassword.Visible = false;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            AuthService auth = new AuthService();

            if (auth.adminLogin(username, password, out string errorMessage))
            {
                frmAdminDashboard dashboard = new frmAdminDashboard();
                this.Hide();
                dashboard.Show();
            }
            else
                MessageBox.Show(errorMessage, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
