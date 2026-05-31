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
    public partial class Customers : Form
    {
        public Customers()
        {
            InitializeComponent();
        }

        private void BckBtn_Click(object sender, EventArgs e)
        {
            Dashboard dashboard = new Dashboard();
            dashboard.Show();
            this.Hide();
        }

        private void Customers_Load(object sender, EventArgs e)
        {
            this.customersTableAdapter.Fill(this.studioDatabaseDataSet2.Customers);

            customersBindingSource.MoveFirst();

        }

        private void AddBtn_Click(object sender, EventArgs e)
        {
            try
            {
                customersBindingSource.AddNew();

                MessageBox.Show("New customer record ready!");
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
                customersBindingSource.EndEdit();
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
                    MessageBox.Show("Name is required!");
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
                customersBindingSource.EndEdit();
                customersTableAdapter.Update(studioDatabaseDataSet2.Customers);

                MessageBox.Show("Customer saved successfully!");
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
                if (MessageBox.Show("Are you sure to delete this customer?",
                    "Confirm",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning) == DialogResult.Yes)
                {
                    customersBindingSource.RemoveCurrent();
                    customersTableAdapter.Update(studioDatabaseDataSet2.Customers);

                    MessageBox.Show("Customer deleted successfully!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
