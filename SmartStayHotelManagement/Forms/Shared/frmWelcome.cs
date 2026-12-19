using Krypton.Toolkit;
using SmartStayHotelManagement.Forms.AdminForms;
using SmartStayHotelManagement.Helpers;

namespace SmartStayHotelManagement.Forms.Shared
{
    public partial class frmWelcome : KryptonForm
    {
        public frmWelcome()
        {
            InitializeComponent();
        }

        private void frmWelcome_Load(object sender, EventArgs e)
        {
            AdminSeeder adminSeeder = new AdminSeeder();
            if (!adminSeeder.seedAdmin(out string errorMessage))
            {
                MessageBox.Show(errorMessage, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Application.Exit();
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Do you want to exit?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
                Application.Exit();
        }

        private void btnGuestLogin_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Coming Soon...!", "Guest Login", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnStaffLogin_Click(object sender, EventArgs e)
        {
            frmAdminLogin adminLogin = new();
            this.Hide();
            adminLogin.Show();
        }
    }
}
