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
    public partial class AnalyticsForm : Form
    {
        public AnalyticsForm()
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

                SqlCommand cmd = new SqlCommand(
                @"SELECT TOP 5
                Instruments.Name AS [Instrument Name],
                COUNT(InstrumentHire.InstrumentID) AS [Hire Count]
                FROM InstrumentHire
                INNER JOIN Instruments
                ON InstrumentHire.InstrumentID = Instruments.InstrumentId
                GROUP BY Instruments.Name
                ORDER BY [Hire Count] DESC",
                con);

                SqlDataAdapter da = new SqlDataAdapter(cmd);

                DataTable dt = new DataTable();

                da.Fill(dt);

                dgvAnalytics.DataSource = dt;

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

        private void btnReport_Click(object sender, EventArgs e)
        {
            ReportForm report = new ReportForm();
            report.Show();
            this.Hide();
        }
    }
}
