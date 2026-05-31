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
    public partial class ReservationForm : Form
    {
        public ReservationForm()
        {
            InitializeComponent();
        }

        private void btnReserve_Click(object sender, EventArgs e)
        {
            try
            {
                // CUSTOMER LOGIN CHECK
                if (UserSession.CustomerID == 0)
                {
                    MessageBox.Show(
                    "Please login first!",
                    "Access Denied",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                    return;
                }

                // DATE VALIDATION
                if (dtpSessionDate.Value.Date < DateTime.Now.Date)
                {
                    MessageBox.Show(
                    "Session date cannot be a past date!",
                    "Validation Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                    return;
                }

                // TIME VALUES
                TimeSpan startTime = dtpStartTime.Value.TimeOfDay;
                TimeSpan endTime = dtpEndTime.Value.TimeOfDay;

                // START / END VALIDATION
                if (startTime >= endTime)
                {
                    MessageBox.Show(
                    "End time must be greater than Start time!",
                    "Validation Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                    return;
                }

                // MINIMUM DURATION VALIDATION
                if ((endTime - startTime).TotalMinutes < 30)
                {
                    MessageBox.Show(
                    "Reservation must be at least 30 minutes!",
                    "Validation Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                    return;
                }

                // MAXIMUM DURATION VALIDATION
                if ((endTime - startTime).TotalHours > 8)
                {
                    MessageBox.Show(
                    "Reservation cannot exceed 8 hours!",
                    "Validation Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                    return;
                }

                using (SqlConnection con = new SqlConnection(
                @"Data Source=localhost;
                Initial Catalog=StudioDatabase;
                Integrated Security=True;
                TrustServerCertificate=True"))
                {
                    con.Open();

                    // CHECK OVERLAPPING RESERVATIONS
                    SqlCommand checkCmd = new SqlCommand(
                    @"SELECT COUNT(*)
                    FROM Reservations
                    WHERE SessionDate=@SessionDate
                    AND Status IN ('Pending','Approved')
                    AND (
                        (@StartTime < EndTime)
                    AND
                        (@EndTime > StartTime)
                     )", con);

                    checkCmd.Parameters.AddWithValue(
                        "@SessionDate",
                        dtpSessionDate.Value.Date);

                    checkCmd.Parameters.AddWithValue(
                        "@StartTime",
                        startTime);

                    checkCmd.Parameters.AddWithValue(
                        "@EndTime",
                        endTime);

                    int count = Convert.ToInt32(checkCmd.ExecuteScalar());

                    if (count > 0)
                    {
                        MessageBox.Show(
                        "Selected time slot is already reserved!",
                        "Reservation Conflict",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                        return;
                    }

                    // INSERT RESERVATION
                    SqlCommand cmd = new SqlCommand(
                    @"INSERT INTO Reservations
                    (CustomerID, SessionDate, StartTime, EndTime, Status)
                    VALUES
                    (@CustomerID, @SessionDate, @StartTime, @EndTime, @Status)",
                    con);

                    cmd.Parameters.AddWithValue(
                        "@CustomerID",
                        UserSession.CustomerID);

                    cmd.Parameters.AddWithValue(
                        "@SessionDate",
                        dtpSessionDate.Value.Date);

                    cmd.Parameters.AddWithValue(
                        "@StartTime",
                        startTime);

                    cmd.Parameters.AddWithValue(
                        "@EndTime",
                        endTime);

                    cmd.Parameters.AddWithValue(
                        "@Status",
                        "Pending");

                    cmd.ExecuteNonQuery();

                    MessageBox.Show(
                    "Reservation Added Successfully!",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                    dtpSessionDate.Value = DateTime.Now;
                    dtpStartTime.Value = DateTime.Now;
                    dtpEndTime.Value = DateTime.Now;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            dtpSessionDate.ResetText();
            dtpStartTime.ResetText();
            dtpEndTime.ResetText();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            CustomerDashboard dashboard = new CustomerDashboard();
            dashboard.Show();
            this.Hide();
        }
    }
}
