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
    public partial class Instruments : Form
    {
        public Instruments()
        {
            InitializeComponent();
        }

        private void Instruments_Load(object sender, EventArgs e)
        {
            this.instrumentsTableAdapter.Fill(this.instrumentTable.Instruments);

            instrumentsBindingSource.MoveFirst();
        }

        private void BckBtn_Click(object sender, EventArgs e)
        {
            Dashboard dashboard = new Dashboard();
            dashboard.Show();
            this.Hide();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void Row_Click(object sender, EventArgs e)
        {
            try
            {
  
                instrumentsBindingSource.AddNew();

                DtPkr.Value = DateTime.Now;

                NmeTxt.Clear();
                TypCmb.SelectedIndex = -1;
                BrndTxt.Clear();
                CstTxt.Clear();
                RtTxt.Clear();

                NmeTxt.Focus();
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
                if (string.IsNullOrWhiteSpace(NmeTxt.Text))
                {
                    MessageBox.Show("Instrument Name is required!");
                    NmeTxt.Focus();
                    return;
                }

                if (TypCmb.SelectedIndex == -1)
                {
                    MessageBox.Show("Please select Instrument Type!");
                    TypCmb.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(BrndTxt.Text))
                {
                    MessageBox.Show("Brand is required!");
                    BrndTxt.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(CstTxt.Text))
                {
                    MessageBox.Show("Cost is required!");
                    CstTxt.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(RtTxt.Text))
                {
                    MessageBox.Show("Hourly Rate is required!");
                    RtTxt.Focus();
                    return;
                }

                if (!decimal.TryParse(CstTxt.Text, out decimal cost) || cost <= 0)
                {
                    MessageBox.Show("Cost must be a valid number greater than 0!");
                    CstTxt.Focus();
                    return;
                }

                if (!decimal.TryParse(RtTxt.Text, out decimal rate) || rate <= 0)
                {
                    MessageBox.Show("Hourly Rate must be a valid number greater than 0!");
                    RtTxt.Focus();
                    return;
                }

                this.Validate();
                instrumentsBindingSource.EndEdit();
                instrumentsTableAdapter.Update(instrumentTable.Instruments);

                MessageBox.Show("Instrument saved successfully!");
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
                if (MessageBox.Show("Are you sure to delete this instrument?",
                    "Confirm",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning) == DialogResult.Yes)
                {
                    instrumentsBindingSource.RemoveCurrent();
                    instrumentsTableAdapter.Update(instrumentTable.Instruments);

                    MessageBox.Show("Instrument deleted successfully!");
                }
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
                instrumentsBindingSource.EndEdit();
                MessageBox.Show("Edit mode active. Modify fields and click Save.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
