using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Music_Studio
{
    public partial class Employees : Form
    {
        public Employees()
        {
            InitializeComponent();
        }

        private void Employees_Load(object sender, EventArgs e)
        {
            try
            {
                this.employeesTableAdapter.ClearBeforeFill = true;
                this.employeesTableAdapter.Fill(this.studioDatabaseDataSet1.Employees);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        private void BckBtn_Click(object sender, EventArgs e)
        {
            Dashboard dashboard = new Dashboard();
            dashboard.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            CreateLogins createLogins = new CreateLogins();
            createLogins.Show();
            this.Hide();
        }

        private void AddBtn_Click(object sender, EventArgs e)
        {
            try
            {
                employeesBindingSource.AddNew();

                MessageBox.Show("New employee record ready!");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void EdtBtn_Click(object sender, EventArgs e)
        {
            try
            {
                employeesBindingSource.EndEdit();
                MessageBox.Show("Edit mode active. Modify and click Save.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(NameTxt.Text))
                {
                    MessageBox.Show("Employee Name is required!");
                    NameTxt.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(NICTxt.Text))
                {
                    MessageBox.Show("NIC is required!");
                    NICTxt.Focus();
                    return;
                }

                if (GenderCmb.SelectedIndex == -1)
                {
                    MessageBox.Show("Please select Gender!");
                    GenderCmb.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(DesignationTxt.Text))
                {
                    MessageBox.Show("Designation is required!");
                    DesignationTxt.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(AddressTxt.Text))
                {
                    MessageBox.Show("Address is required!");
                    AddressTxt.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(ContactTxt.Text))
                {
                    MessageBox.Show("Contact Number is required!");
                    ContactTxt.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(EmailTxt.Text))
                {
                    MessageBox.Show("Email is required!");
                    EmailTxt.Focus();
                    return;
                }

                this.Validate();
                employeesBindingSource.EndEdit();
                employeesTableAdapter.Update(studioDatabaseDataSet1.Employees);

                MessageBox.Show("Employee saved successfully!");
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
                if (MessageBox.Show("Are you sure to delete this employee?",
                    "Confirm",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning) == DialogResult.Yes)
                {
                    employeesBindingSource.RemoveCurrent();
                    employeesTableAdapter.Update(studioDatabaseDataSet1.Employees);

                    MessageBox.Show("Employee deleted successfully!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
