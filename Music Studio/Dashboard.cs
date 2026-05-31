using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Music_Studio
{
    public partial class Dashboard : Form
    {
        public Dashboard()
        {
            InitializeComponent();
        }

        private void CustBtn_Click(object sender, EventArgs e)
        {
            Customers customers = new Customers();
            customers.Show();
            this.Hide();
        }

        private void InstBtn_Click(object sender, EventArgs e)
        {
            Instruments instruments = new Instruments();
            instruments.Show();
            this.Hide();
        }

        private void EmpBtn_Click(object sender, EventArgs e)
        {
            Employees employees = new Employees();
            employees.Show();
            this.Hide();
        }

        private void Dashboard_Load(object sender, EventArgs e)
        {
            lblAdmin.Text =
                "Welcome, " + UserSession.EmployeeName;
        }

        private void btnReservations_Click(object sender, EventArgs e)
        {
            ReservationManagement reservation = new ReservationManagement();
            reservation.Show();
            this.Hide();
        }

        private void btnHireManagement_Click(object sender, EventArgs e)
        {
            HireManagement hire = new HireManagement();
            hire.Show();
            this.Hide();
        }

        private void btnAnalytics_Click(object sender, EventArgs e)
        {
            AnalyticsForm analytics = new AnalyticsForm();
            analytics.Show();
            this.Hide();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
            "Are you sure you want to logout?",
            "Logout",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                // CLEAR SESSION
                UserSession.Id = 0;
                UserSession.Username = "";
                UserSession.UserType = "";
                UserSession.UserId = "";
                UserSession.EmployeeName = "";
                UserSession.CustomerName = "";
                UserSession.CustomerID = 0;

                // GO TO LOGIN FORM
                Login_form login = new Login_form();
                login.Show();

                this.Hide();
            }
        }
    }
}
