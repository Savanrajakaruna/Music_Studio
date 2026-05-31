using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace Music_Studio
{
    public partial class CustomerDashboard : Form
    {
        public CustomerDashboard()
        {
            InitializeComponent();
        }

        private HashSet<string> shownReminders = new HashSet<string>();

        private void lblTitle_Click(object sender, EventArgs e)
        {

        }

        private void btnReservation_Click(object sender, EventArgs e)
        {
            ReservationForm reservation = new ReservationForm();
            reservation.Show();
            this.Hide();
        }

        private void btnHire_Click(object sender, EventArgs e)
        {
            InstrumentHireForm hire = new InstrumentHireForm();
            hire.Show();
            this.Hide();
        }

        private void btnMyReservations_Click(object sender, EventArgs e)
        {
            MyReservationsForm myReservations = new MyReservationsForm();
            myReservations.Show();
            this.Hide();
        }

        private void btnMyHires_Click(object sender, EventArgs e)
        {
            MyHiresForm hires = new MyHiresForm();
            hires.Show();
            this.Hide();
        }

        private void btnPenalty_Click(object sender, EventArgs e)
        {
            ReturnInstrumentForm returnForm = new ReturnInstrumentForm();
            returnForm.Show();
            this.Hide();
        }

        private void btnRecommend_Click(object sender, EventArgs e)
        {
            RecommendationForm recommend = new RecommendationForm();
            recommend.Show();
            this.Hide();
        }

        private void CustomerDashboard_Load(object sender, EventArgs e)
        {
            lblCustomer.Text = "Welcome, " + UserSession.CustomerName;
        }

        private void sessionTimer_Tick(object sender, EventArgs e)
        {
            try
            {
                SqlConnection con = new SqlConnection(
                @"Data Source=localhost;
                Initial Catalog=StudioDatabase;
                Integrated Security=True;
                TrustServerCertificate=True");

                con.Open();

                SqlCommand cmd = new SqlCommand(
                @"SELECT SessionDate, StartTime 
                FROM Reservations
                WHERE CustomerID=@CustomerID",
                con);

                cmd.Parameters.AddWithValue("@CustomerID", UserSession.CustomerID);

                SqlDataReader reader = cmd.ExecuteReader();

                int reminderCount = 0; // LIMIT counter per tick

                while (reader.Read())
                {
                    DateTime sessionDate =
                        Convert.ToDateTime(reader["SessionDate"]);

                    TimeSpan startTime =
                        TimeSpan.Parse(reader["StartTime"].ToString());

                    DateTime fullSessionTime =
                        sessionDate.Date + startTime;

                    TimeSpan difference =
                        fullSessionTime - DateTime.Now;

                    // Unique key per session
                    string sessionKey = sessionDate.ToShortDateString() + "_" + startTime;

                    if (difference.TotalMinutes <= 15 &&
                        difference.TotalMinutes > 14)
                    {
                        // Only show once per session
                        if (!shownReminders.Contains(sessionKey))
                        {
                            MessageBox.Show(
                                "Reminder: Your session starts in 15 minutes!",
                                "Session Reminder",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information);

                            shownReminders.Add(sessionKey);
                            reminderCount++;

                            // HARD LIMIT: max 2 popups per tick
                            if (reminderCount >= 2)
                                break;
                        }
                    }
                }

                reader.Close();
                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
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

                // RETURN TO LOGIN
                Login_form login = new Login_form();
                login.Show();

                this.Hide();
            }
        }
    }
}
