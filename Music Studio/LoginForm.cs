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
    public partial class Login_form : Form
    {
        public Login_form()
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

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                // VALIDATION
                if (string.IsNullOrWhiteSpace(UsernameTxtBx.Text) ||
                    string.IsNullOrWhiteSpace(PasswordTxtBx.Text) ||
                    AccountCmbBx.SelectedIndex == -1)
                {
                    MessageBox.Show("All fields are required!");
                    return;
                }

                string connectionString =
                @"Data Source=localhost;
                Initial Catalog=StudioDatabase;
                Integrated Security=True;
                TrustServerCertificate=True";

                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    string hashedPassword = HashPassword(PasswordTxtBx.Text);

                    SqlCommand loginCmd = new SqlCommand(
                    @"SELECT * FROM LoginInfo
                    WHERE Username=@Username
                    AND Password=@Password
                    AND UserType=@UserType", con);

                    loginCmd.Parameters.AddWithValue("@Username", UsernameTxtBx.Text);
                    loginCmd.Parameters.AddWithValue("@Password", hashedPassword);
                    loginCmd.Parameters.AddWithValue("@UserType", AccountCmbBx.Text);

                    SqlDataReader reader = loginCmd.ExecuteReader();

                    if (reader.Read())
                    {
                        string userType = reader["UserType"].ToString();
                        string userId = reader["UserId"].ToString();

                        UserSession.Username = UsernameTxtBx.Text;
                        UserSession.UserType = userType;
                        UserSession.UserId = userId;

                        reader.Close();

                        // ================= ADMIN =================
                        if (userType == "Admin")
                        {
                            SqlCommand empCmd = new SqlCommand(
                            @"SELECT Name
                            FROM Employees
                            WHERE Id = @Id", con);

                            empCmd.Parameters.AddWithValue("@Id", userId);

                            object empName = empCmd.ExecuteScalar();

                            if (empName != null)
                            {
                                UserSession.EmployeeName = empName.ToString();
                            }

                            MessageBox.Show("Admin Login Successful!");

                            Dashboard dashboard = new Dashboard();
                            dashboard.Show();
                            this.Hide();
                        }

                        // ================= CUSTOMER =================
                        else if (userType == "Customer")
                        {
                            SqlCommand custCmd = new SqlCommand(
                            @"SELECT CustomerID, Name
                            FROM Customers
                            WHERE CustomerID = @Id", con);

                            custCmd.Parameters.AddWithValue("@Id", userId);

                            SqlDataReader custReader = custCmd.ExecuteReader();

                            if (custReader.Read())
                            {
                                UserSession.CustomerID =
                                    Convert.ToInt32(custReader["CustomerID"]);

                                UserSession.CustomerName =
                                    custReader["Name"].ToString();
                            }

                            custReader.Close();

                            MessageBox.Show("Customer Login Successful!");

                            CustomerDashboard customer = new CustomerDashboard();
                            customer.Show();
                            this.Hide();
                        }
                    }
                    else
                    {
                        reader.Close();
                        MessageBox.Show("Invalid login details!");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            UsernameTxtBx.Text = "";
            PasswordTxtBx.Text = "";
            AccountCmbBx.Text = "";
        }
    }
}
