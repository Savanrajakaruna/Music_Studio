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
    public partial class InstrumentHireForm : Form
    {
        public InstrumentHireForm()
        {
            InitializeComponent();
        }

        private void InstrumentHireForm_Load(object sender, EventArgs e)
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
                "SELECT Name FROM Instruments",
                con);

                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    cmbInstrument.Items.Add(reader["Name"].ToString());
                }

                reader.Close();
                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnHire_Click(object sender, EventArgs e)
        {
            try
            {
                // LOGIN CHECK
                if (UserSession.CustomerID == 0)
                {
                    MessageBox.Show(
                    "Please login first!",
                    "Access Denied",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                    return;
                }

                // INSTRUMENT VALIDATION
                if (cmbInstrument.SelectedIndex == -1)
                {
                    MessageBox.Show(
                    "Please select an instrument!",
                    "Validation Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                    cmbInstrument.Focus();

                    return;
                }

                // DATE VALIDATION
                if (dtpHireDate.Value.Date < DateTime.Now.Date)
                {
                    MessageBox.Show(
                    "Hire date cannot be a past date!",
                    "Validation Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                    return;
                }

                // RETURN DATE VALIDATION
                if (dtpReturnDate.Value.Date <= dtpHireDate.Value.Date)
                {
                    MessageBox.Show(
                    "Return date must be after Hire date!",
                    "Validation Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                    return;
                }

                // MAX HIRE PERIOD VALIDATION
                if ((dtpReturnDate.Value.Date - dtpHireDate.Value.Date).TotalDays > 30)
                {
                    MessageBox.Show(
                    "Hire period cannot exceed 30 days!",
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

                    // GET INSTRUMENT ID
                    SqlCommand getInstrument = new SqlCommand(
                    @"SELECT InstrumentId
                    FROM Instruments
                    WHERE Name=@Name", con);

                    getInstrument.Parameters.AddWithValue(
                        "@Name",
                        cmbInstrument.Text);

                    object instrumentID = getInstrument.ExecuteScalar();

                    // CHECK IF INSTRUMENT EXISTS
                    if (instrumentID == null)
                    {
                        MessageBox.Show(
                        "Selected instrument not found!",
                        "Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);

                        return;
                    }

                    // CHECK ACTIVE HIRE
                    SqlCommand checkCmd = new SqlCommand(
                    @"SELECT COUNT(*)
                    FROM InstrumentHire
                    WHERE InstrumentID=@InstrumentID
                    AND ActualReturnDate IS NULL",
                      con);

                    checkCmd.Parameters.AddWithValue(
                        "@InstrumentID",
                        instrumentID);

                    int activeHireCount =
                        Convert.ToInt32(checkCmd.ExecuteScalar());

                    if (activeHireCount > 0)
                    {
                        MessageBox.Show(
                        "This instrument is already hired!",
                        "Unavailable",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                        return;
                    }

                    // CHECK CUSTOMER ACTIVE HIRE LIMIT
                    SqlCommand customerHireCmd = new SqlCommand(
                    @"SELECT COUNT(*)
                    FROM InstrumentHire
                    WHERE CustomerID=@CustomerID
                    AND ActualReturnDate IS NULL",
                      con);

                    customerHireCmd.Parameters.AddWithValue(
                        "@CustomerID",
                        UserSession.CustomerID);

                    int customerHireCount =
                        Convert.ToInt32(customerHireCmd.ExecuteScalar());

                    if (customerHireCount >= 3)
                    {
                        MessageBox.Show(
                        "You cannot hire more than 3 instruments at a time!",
                        "Limit Reached",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                        return;
                    }

                    // INSERT HIRE
                    SqlCommand cmd = new SqlCommand(
                    @"INSERT INTO InstrumentHire
                    (
                        CustomerID,
                        InstrumentID,
                        HireDate,
                        ReturnDate,
                        ActualReturnDate,
                        PenaltyAmount
                    )
                    VALUES
                    (
                        @CustomerID,
                        @InstrumentID,
                        @HireDate,
                        @ReturnDate,
                        @ActualReturnDate,
                        @PenaltyAmount
                    )",
                    con);

                    cmd.Parameters.AddWithValue(
                        "@CustomerID",
                        UserSession.CustomerID);

                    cmd.Parameters.AddWithValue(
                        "@InstrumentID",
                        instrumentID);

                    cmd.Parameters.AddWithValue(
                        "@HireDate",
                        dtpHireDate.Value.Date);

                    cmd.Parameters.AddWithValue(
                        "@ReturnDate",
                        dtpReturnDate.Value.Date);

                    cmd.Parameters.AddWithValue(
                        "@ActualReturnDate",
                        DBNull.Value);

                    cmd.Parameters.AddWithValue(
                        "@PenaltyAmount",
                        0);

                    cmd.ExecuteNonQuery();

                    MessageBox.Show(
                    "Instrument Hired Successfully!",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                    cmbInstrument.SelectedIndex = -1;
                    dtpHireDate.Value = DateTime.Now;
                    dtpReturnDate.Value = DateTime.Now;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            cmbInstrument.ResetText();
            dtpHireDate.ResetText();
            dtpReturnDate.ResetText();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            CustomerDashboard dashboard = new CustomerDashboard();
            dashboard.Show();
            this.Hide();
        }
    }
}
