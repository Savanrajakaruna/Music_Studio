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
using System.Drawing.Printing;

namespace Music_Studio
{
    public partial class ReportForm : Form
    {
        public ReportForm()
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

                // REPORT TABLE DATA
                SqlCommand cmd = new SqlCommand(
                @"SELECT 
                Instruments.Name AS [Instrument Name],
                Instruments.Type,
                Instruments.Brand,
                Instruments.Quantity,
                COUNT(InstrumentHire.InstrumentID) AS [Hire Count]
                FROM Instruments
                LEFT JOIN InstrumentHire
                ON Instruments.InstrumentId = InstrumentHire.InstrumentID
                GROUP BY
                Instruments.Name,
                Instruments.Type,
                Instruments.Brand,
                Instruments.Quantity
                ORDER BY [Hire Count] DESC",
                con);

                SqlDataAdapter da = new SqlDataAdapter(cmd);

                DataTable dt = new DataTable();

                da.Fill(dt);

                dgvReport.DataSource = dt;

                // TOTAL HIRE REVENUE
                SqlCommand revenueCmd = new SqlCommand(
                @"SELECT ISNULL(SUM(I.HourlyRate),0)
                FROM InstrumentHire IH
                INNER JOIN Instruments I
                ON IH.InstrumentID = I.InstrumentId",
                con);

                decimal hireRevenue =
                    Convert.ToDecimal(revenueCmd.ExecuteScalar());

                // TOTAL PENALTIES
                SqlCommand penaltyCmd = new SqlCommand(
                @"SELECT ISNULL(SUM(PenaltyAmount),0)
                FROM InstrumentHire",
                con);

                decimal penaltyRevenue =
                    Convert.ToDecimal(penaltyCmd.ExecuteScalar());

                decimal totalRevenue =
                    hireRevenue + penaltyRevenue;

                // LABELS
                lblRevenue.Text =
                    "Total Hire Revenue : Rs. " + hireRevenue.ToString("0.00");

                lblPenalty.Text =
                    "Penalty Revenue : Rs. " + penaltyRevenue.ToString("0.00");

                lblTotal.Text =
                    "Total Revenue : Rs. " + totalRevenue.ToString("0.00");

                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            printPreviewDialog1.Document = printDocument1;
            printPreviewDialog1.ShowDialog();
        }

        private void printDocument1_PrintPage(object sender, PrintPageEventArgs e)
        {
            Graphics g = e.Graphics;

            Font titleFont = new Font("Arial", 18, FontStyle.Bold);
            Font headerFont = new Font("Arial", 11, FontStyle.Bold);
            Font bodyFont = new Font("Arial", 10);

            int y = 40;

            // TITLE
            g.DrawString(
                "Music Studio Analytics Report",
                titleFont,
                Brushes.Black,
                180,
                y);

            y += 50;

            // DATE
            g.DrawString(
                "Generated Date: " + DateTime.Now.ToString(),
                bodyFont,
                Brushes.Black,
                50,
                y);

            y += 40;

            // TABLE HEADERS
            g.FillRectangle(Brushes.LightGray, 40, y, 720, 30);

            g.DrawRectangle(Pens.Black, 40, y, 720, 30);

            g.DrawString("Instrument", headerFont, Brushes.Black, 50, y + 5);
            g.DrawString("Type", headerFont, Brushes.Black, 220, y + 5);
            g.DrawString("Brand", headerFont, Brushes.Black, 340, y + 5);
            g.DrawString("Qty", headerFont, Brushes.Black, 500, y + 5);
            g.DrawString("Hire Count", headerFont, Brushes.Black, 600, y + 5);

            y += 30;

            // TABLE ROWS
            foreach (DataGridViewRow row in dgvReport.Rows)
            {
                if (row.Cells[0].Value != null)
                {
                    g.DrawRectangle(Pens.Black, 40, y, 720, 25);

                    g.DrawString(
                        row.Cells[0].Value.ToString(),
                        bodyFont,
                        Brushes.Black,
                        50,
                        y + 5);

                    g.DrawString(
                        row.Cells[1].Value.ToString(),
                        bodyFont,
                        Brushes.Black,
                        220,
                        y + 5);

                    g.DrawString(
                        row.Cells[2].Value.ToString(),
                        bodyFont,
                        Brushes.Black,
                        340,
                        y + 5);

                    g.DrawString(
                        row.Cells[3].Value.ToString(),
                        bodyFont,
                        Brushes.Black,
                        500,
                        y + 5);

                    g.DrawString(
                        row.Cells[4].Value.ToString(),
                        bodyFont,
                        Brushes.Black,
                        620,
                        y + 5);

                    y += 25;
                }
            }

            y += 40;

            // REVENUE SUMMARY BOX
            g.FillRectangle(Brushes.LightGray, 40, y, 350, 100);

            g.DrawRectangle(Pens.Black, 40, y, 350, 100);

            g.DrawString(
                lblRevenue.Text,
                headerFont,
                Brushes.Black,
                50,
                y + 15);

            g.DrawString(
                lblPenalty.Text,
                headerFont,
                Brushes.Black,
                50,
                y + 45);

            g.DrawString(
                lblTotal.Text,
                headerFont,
                Brushes.Black,
                50,
                y + 75);
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            AnalyticsForm analytics = new AnalyticsForm();
            analytics.Show();
            this.Hide();
        }
    }
}
