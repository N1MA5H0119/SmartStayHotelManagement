using SmartStayHotelManagement.Helpers;

namespace SmartStayHotelManagement.Forms.AdminForms
{
    public partial class frmAdminDashboard : Form
    {
        public frmAdminDashboard()
        {
            InitializeComponent();
        }

        private void frmAdminDashboard_Load(object sender, EventArgs e)
        {
            lblWelcome.Text = $"Welcome, {LoginSession.name}!";
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            LoginSession.Clear();
            this.Hide();

            frmAdminLogin login = new frmAdminLogin();
            login.Show();
        }
    }
}
