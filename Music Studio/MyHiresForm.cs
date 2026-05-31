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
    public partial class MyHiresForm : Form
    {
        public MyHiresForm()
        {
            InitializeComponent();
        }

        private void MyHiresForm_Load(object sender, EventArgs e)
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
                @"SELECT 
                InstrumentHire.HireID,
                Instruments.Name AS Instrument,
                InstrumentHire.HireDate,
                InstrumentHire.ReturnDate,
                InstrumentHire.ActualReturnDate,
                InstrumentHire.PenaltyAmount
                FROM InstrumentHire
                INNER JOIN Instruments
                ON InstrumentHire.InstrumentID = Instruments.InstrumentId
                WHERE InstrumentHire.CustomerID=@CustomerID",
                con);

                cmd.Parameters.AddWithValue("@CustomerID", UserSession.CustomerID);

                SqlDataAdapter da = new SqlDataAdapter(cmd);

                DataTable dt = new DataTable();

                da.Fill(dt);

                dgvHires.DataSource = dt;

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
