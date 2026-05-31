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
    public partial class HireManagement : Form
    {
        public HireManagement()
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
                HireID,
                CustomerID,
                InstrumentID,
                HireDate,
                ReturnDate,
                ActualReturnDate,
                PenaltyAmount
                FROM InstrumentHire",
                con);

                DataTable dt = new DataTable();

                da.Fill(dt);

                dgvHire.DataSource = dt;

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
                if (dgvHire.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Select a hire record first!");
                    return;
                }

                int hireID = Convert.ToInt32(
                dgvHire.SelectedRows[0].Cells["HireID"].Value);

                SqlConnection con = new SqlConnection(
                @"Data Source=localhost;
                Initial Catalog=StudioDatabase;
                Integrated Security=True;
                TrustServerCertificate=True");

                con.Open();

                SqlCommand cmd = new SqlCommand(
                "DELETE FROM InstrumentHire WHERE HireID=@HireID",
                con);

                cmd.Parameters.AddWithValue("@HireID", hireID);

                cmd.ExecuteNonQuery();

                MessageBox.Show("Hire Record Deleted!");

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
