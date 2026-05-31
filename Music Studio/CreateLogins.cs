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
using System.Security.Cryptography;

namespace Music_Studio
{
    public partial class CreateLogins : Form
    {
        public CreateLogins()
        {
            InitializeComponent();
        }

        private string HashPassword(string password)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(
                    Encoding.UTF8.GetBytes(password));

                StringBuilder builder = new StringBuilder();

                foreach (byte b in bytes)
                {
                    builder.Append(b.ToString("x2"));
                }

                return builder.ToString();
            }
        }

        private void CreateLogins_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'studioDatabaseDataSet.LoginInfo' table. You can move, or remove it, as needed.
            this.loginInfoTableAdapter.Fill(this.studioDatabaseDataSet.LoginInfo);
            try
            {
                this.loginInfoTableAdapter.Fill(this.studioDatabaseDataSet.LoginInfo);

                AccntCmb.SelectedIndex = -1;

                UsrNmCmb.DataSource = null;

                PswrdTxt.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void LoadAvailableUsers()
        {
            try
            {
                if (AccntCmb.SelectedIndex == -1)
                    return;

                string query = "";

                if (AccntCmb.Text == "Admin")
                {
                    query = @"
                    SELECT 
                        CAST(Id AS VARCHAR) AS UserId,
                        CAST(Id AS VARCHAR) + ' - ' + Name AS DisplayText
                    FROM Employees
                    WHERE CAST(Id AS VARCHAR) NOT IN
                    (
                        SELECT ISNULL(UserId,'')
                        FROM LoginInfo
                        WHERE UserType='Admin'
                    )";
                }
                else if (AccntCmb.Text == "Customer")
                {
                    query = @"
                    SELECT 
                        CAST(CustomerID AS VARCHAR) AS UserId,
                        CAST(CustomerID AS VARCHAR) + ' - ' + Name AS DisplayText
                    FROM Customers
                    WHERE CAST(CustomerID AS VARCHAR) NOT IN
                    (
                        SELECT ISNULL(UserId,'')
                        FROM LoginInfo
                        WHERE UserType='Customer'
                    )";
                }

                using (SqlConnection con = new SqlConnection(
                    @"Data Source=localhost;
                    Initial Catalog=StudioDatabase;
                    Integrated Security=True;
                    TrustServerCertificate=True"))
                {
                    SqlDataAdapter da = new SqlDataAdapter(query, con);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    UsrNmCmb.DataSource = dt;
                    UsrNmCmb.DisplayMember = "DisplayText";
                    UsrNmCmb.ValueMember = "UserId";
                    UsrNmCmb.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void AccntCmb_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadAvailableUsers();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (AccntCmb.SelectedIndex == -1)
                {
                    MessageBox.Show("Select account type");
                    return;
                }

                if (UsrNmCmb.SelectedIndex == -1)
                {
                    MessageBox.Show("Select user");
                    return;
                }

                if (string.IsNullOrWhiteSpace(PswrdTxt.Text))
                {
                    MessageBox.Show("Enter password");
                    return;
                }

                string userId = UsrNmCmb.SelectedValue.ToString();
                string hashedPassword = HashPassword(PswrdTxt.Text);

                DataRowView row =
                (DataRowView)loginInfoBindingSource.AddNew();

                row["Username"] = UsrNmCmb.Text;
                row["Password"] = hashedPassword;
                row["UserType"] = AccntCmb.Text;
                row["UserId"] = userId;

                loginInfoBindingSource.EndEdit();
                loginInfoTableAdapter.Update(studioDatabaseDataSet.LoginInfo);

                MessageBox.Show(
                "Login created!\nUsername: " + row["Username"].ToString());

                LoadAvailableUsers();

                PswrdTxt.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void DltBtn_Click(object sender, EventArgs e)
        {
            try
            {
                if (MessageBox.Show(
                    "Delete this login?",
                    "Confirm",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning)
                    == DialogResult.Yes)
                {
                    loginInfoBindingSource.RemoveCurrent();

                    loginInfoTableAdapter.Update(
                    studioDatabaseDataSet.LoginInfo);

                    MessageBox.Show("Login deleted");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void BckBtn_Click(object sender, EventArgs e)
        {
            Employees emp = new Employees();

            emp.Show();

            this.Hide();
        }
    }
}
