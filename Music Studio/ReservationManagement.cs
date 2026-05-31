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
    public partial class ReservationManagement : Form
    {
        public ReservationManagement()
        {
            InitializeComponent();
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            try
            {
                SqlConnection con = new SqlConnection(
                @"Data Source=localhost;
                Initial Catalog=StudioDatabase;
                Integrated Security=True;
                TrustServerCertificate=True");

                con.Open();

                SqlDataAdapter da = new SqlDataAdapter(
                @"SELECT 
                ReservationID,
                CustomerID,
                SessionDate,
                StartTime,
                EndTime,
                Status
                FROM Reservations",
                con);

                DataTable dt = new DataTable();

                da.Fill(dt);

                dgvReservations.DataSource = dt;

                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvReservations.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Select a reservation first!");
                    return;
                }

                int reservationID = Convert.ToInt32(
                dgvReservations.SelectedRows[0].Cells["ReservationID"].Value);

                SqlConnection con = new SqlConnection(
                @"Data Source=localhost;
                Initial Catalog=StudioDatabase;
                Integrated Security=True;
                TrustServerCertificate=True");

                con.Open();

                SqlCommand cmd = new SqlCommand(
                "UPDATE Reservations SET Status=@Status WHERE ReservationID=@ReservationID",
                con);

                cmd.Parameters.AddWithValue("@Status", cmbStatus.Text);
                cmd.Parameters.AddWithValue("@ReservationID", reservationID);

                cmd.ExecuteNonQuery();

                MessageBox.Show("Reservation Updated!");

                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvReservations.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Select a reservation first!");
                    return;
                }

                int reservationID = Convert.ToInt32(
                dgvReservations.SelectedRows[0].Cells["ReservationID"].Value);

                SqlConnection con = new SqlConnection(
                @"Data Source=localhost;
                Initial Catalog=StudioDatabase;
                Integrated Security=True;
                TrustServerCertificate=True");

                con.Open();

                SqlCommand cmd = new SqlCommand(
                "DELETE FROM Reservations WHERE ReservationID=@ReservationID",
                con);

                cmd.Parameters.AddWithValue("@ReservationID", reservationID);

                cmd.ExecuteNonQuery();

                MessageBox.Show("Reservation Deleted!");

                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Dashboard dashboard = new Dashboard();
            dashboard.Show();
            this.Hide();
        }
    }
}
