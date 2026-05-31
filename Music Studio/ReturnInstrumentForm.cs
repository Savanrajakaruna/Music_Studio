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
    public partial class ReturnInstrumentForm : Form
    {
        public ReturnInstrumentForm()
        {
            InitializeComponent();
        }

        private void ReturnInstrumentForm_Load(object sender, EventArgs e)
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
                "SELECT HireID FROM InstrumentHire WHERE ActualReturnDate IS NULL",
                con);

                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    cmbHireID.Items.Add(reader["HireID"].ToString());
                }

                reader.Close();
                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            try
            {
                // VALIDATION
                if (cmbHireID.SelectedIndex == -1)
                {
                    MessageBox.Show("Please select Hire ID!");
                    cmbHireID.Focus();
                    return;
                }

                SqlConnection con = new SqlConnection(
                @"Data Source=localhost;
                Initial Catalog=StudioDatabase;
                Integrated Security=True;
                TrustServerCertificate=True");

                con.Open();

                SqlCommand cmd = new SqlCommand(
                "SELECT ReturnDate FROM InstrumentHire WHERE HireID=@HireID",
                con);

                cmd.Parameters.AddWithValue("@HireID", cmbHireID.Text);

                object result = cmd.ExecuteScalar();

                if (result == null)
                {
                    MessageBox.Show("Hire record not found!");
                    con.Close();
                    return;
                }

                DateTime expectedDate = Convert.ToDateTime(result);

                DateTime actualDate = dtpActualReturn.Value.Date;

                // Prevent invalid return date
                if (actualDate < expectedDate.AddDays(-365))
                {
                    MessageBox.Show("Invalid return date!");
                    con.Close();
                    return;
                }

                int lateDays = (actualDate - expectedDate).Days;

                int penalty = 0;

                if (lateDays > 0)
                {
                    penalty = lateDays * 100;
                }

                txtPenalty.Text = penalty.ToString();

                MessageBox.Show("Penalty calculated successfully!");

                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnReturn_Click(object sender, EventArgs e)
        {
            try
            {
                // VALIDATION
                if (cmbHireID.SelectedIndex == -1)
                {
                    MessageBox.Show("Please select Hire ID!");
                    cmbHireID.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtPenalty.Text))
                {
                    MessageBox.Show("Please calculate penalty first!");
                    return;
                }

                SqlConnection con = new SqlConnection(
                @"Data Source=localhost;
                Initial Catalog=StudioDatabase;
                Integrated Security=True;
                TrustServerCertificate=True");

                con.Open();

                // Check already returned
                SqlCommand checkCmd = new SqlCommand(
                @"SELECT ActualReturnDate 
                FROM InstrumentHire 
                WHERE HireID=@HireID",
                con);

                checkCmd.Parameters.AddWithValue("@HireID", cmbHireID.Text);

                object returnResult = checkCmd.ExecuteScalar();

                if (returnResult != DBNull.Value && returnResult != null)
                {
                    MessageBox.Show("This instrument is already returned!");
                    con.Close();
                    return;
                }

                SqlCommand cmd = new SqlCommand(
                @"UPDATE InstrumentHire 
                SET ActualReturnDate=@ActualReturnDate,
                    PenaltyAmount=@PenaltyAmount
                WHERE HireID=@HireID",
                con);

                cmd.Parameters.AddWithValue("@ActualReturnDate",
                dtpActualReturn.Value.Date);

                cmd.Parameters.AddWithValue("@PenaltyAmount",
                Convert.ToDecimal(txtPenalty.Text));

                cmd.Parameters.AddWithValue("@HireID",
                cmbHireID.Text);

                int rows = cmd.ExecuteNonQuery();

                if (rows > 0)
                {
                    MessageBox.Show("Instrument Returned Successfully!");

                    // Refresh ComboBox
                    cmbHireID.Items.Clear();

                    SqlCommand reloadCmd = new SqlCommand(
                    "SELECT HireID FROM InstrumentHire WHERE ActualReturnDate IS NULL",
                    con);

                    SqlDataReader reader = reloadCmd.ExecuteReader();

                    while (reader.Read())
                    {
                        cmbHireID.Items.Add(reader["HireID"].ToString());
                    }

                    reader.Close();

                    // Clear fields
                    cmbHireID.SelectedIndex = -1;
                    txtPenalty.Clear();
                }
                else
                {
                    MessageBox.Show("Return failed!");
                }

                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            CustomerDashboard dashboard = new CustomerDashboard();
            dashboard.Show();
            this.Hide();
        }
    }
}
