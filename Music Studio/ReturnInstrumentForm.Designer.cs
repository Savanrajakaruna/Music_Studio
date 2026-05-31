namespace Music_Studio
{
    partial class ReturnInstrumentForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblHireID = new System.Windows.Forms.Label();
            this.lblReturn = new System.Windows.Forms.Label();
            this.lblPenalty = new System.Windows.Forms.Label();
            this.cmbHireID = new System.Windows.Forms.ComboBox();
            this.dtpActualReturn = new System.Windows.Forms.DateTimePicker();
            this.txtPenalty = new System.Windows.Forms.TextBox();
            this.btnCalculate = new System.Windows.Forms.Button();
            this.btnReturn = new System.Windows.Forms.Button();
            this.btnBack = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.Location = new System.Drawing.Point(198, 55);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(644, 37);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "SaRiGaMa Music Studio Return Instruments";
            // 
            // lblHireID
            // 
            this.lblHireID.AutoSize = true;
            this.lblHireID.Font = new System.Drawing.Font("Arial", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHireID.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.lblHireID.Location = new System.Drawing.Point(336, 151);
            this.lblHireID.Name = "lblHireID";
            this.lblHireID.Size = new System.Drawing.Size(61, 18);
            this.lblHireID.TabIndex = 1;
            this.lblHireID.Text = "Hire ID:";
            // 
            // lblReturn
            // 
            this.lblReturn.AutoSize = true;
            this.lblReturn.Font = new System.Drawing.Font("Arial", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblReturn.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.lblReturn.Location = new System.Drawing.Point(336, 203);
            this.lblReturn.Name = "lblReturn";
            this.lblReturn.Size = new System.Drawing.Size(145, 18);
            this.lblReturn.TabIndex = 2;
            this.lblReturn.Text = "Actual Return Date:";
            // 
            // lblPenalty
            // 
            this.lblPenalty.AutoSize = true;
            this.lblPenalty.Font = new System.Drawing.Font("Arial", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPenalty.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.lblPenalty.Location = new System.Drawing.Point(336, 260);
            this.lblPenalty.Name = "lblPenalty";
            this.lblPenalty.Size = new System.Drawing.Size(120, 18);
            this.lblPenalty.TabIndex = 3;
            this.lblPenalty.Text = "Penalty Amount:";
            // 
            // cmbHireID
            // 
            this.cmbHireID.FormattingEnabled = true;
            this.cmbHireID.Location = new System.Drawing.Point(518, 151);
            this.cmbHireID.Name = "cmbHireID";
            this.cmbHireID.Size = new System.Drawing.Size(200, 21);
            this.cmbHireID.TabIndex = 4;
            // 
            // dtpActualReturn
            // 
            this.dtpActualReturn.Location = new System.Drawing.Point(518, 200);
            this.dtpActualReturn.Name = "dtpActualReturn";
            this.dtpActualReturn.Size = new System.Drawing.Size(200, 20);
            this.dtpActualReturn.TabIndex = 5;
            // 
            // txtPenalty
            // 
            this.txtPenalty.Location = new System.Drawing.Point(518, 260);
            this.txtPenalty.Name = "txtPenalty";
            this.txtPenalty.ReadOnly = true;
            this.txtPenalty.Size = new System.Drawing.Size(200, 20);
            this.txtPenalty.TabIndex = 6;
            // 
            // btnCalculate
            // 
            this.btnCalculate.Font = new System.Drawing.Font("Arial", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCalculate.Location = new System.Drawing.Point(339, 323);
            this.btnCalculate.Name = "btnCalculate";
            this.btnCalculate.Size = new System.Drawing.Size(130, 33);
            this.btnCalculate.TabIndex = 7;
            this.btnCalculate.Text = "Calculate Penalty";
            this.btnCalculate.UseVisualStyleBackColor = true;
            this.btnCalculate.Click += new System.EventHandler(this.btnCalculate_Click);
            // 
            // btnReturn
            // 
            this.btnReturn.Font = new System.Drawing.Font("Arial", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnReturn.Location = new System.Drawing.Point(518, 323);
            this.btnReturn.Name = "btnReturn";
            this.btnReturn.Size = new System.Drawing.Size(136, 33);
            this.btnReturn.TabIndex = 8;
            this.btnReturn.Text = "Return Instrument";
            this.btnReturn.UseVisualStyleBackColor = true;
            this.btnReturn.Click += new System.EventHandler(this.btnReturn_Click);
            // 
            // btnBack
            // 
            this.btnBack.Location = new System.Drawing.Point(922, 503);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(75, 23);
            this.btnBack.TabIndex = 9;
            this.btnBack.Text = "Back";
            this.btnBack.UseVisualStyleBackColor = true;
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
            // 
            // ReturnInstrumentForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.ClientSize = new System.Drawing.Size(1029, 538);
            this.Controls.Add(this.btnBack);
            this.Controls.Add(this.btnReturn);
            this.Controls.Add(this.btnCalculate);
            this.Controls.Add(this.txtPenalty);
            this.Controls.Add(this.dtpActualReturn);
            this.Controls.Add(this.cmbHireID);
            this.Controls.Add(this.lblPenalty);
            this.Controls.Add(this.lblReturn);
            this.Controls.Add(this.lblHireID);
            this.Controls.Add(this.lblTitle);
            this.Name = "ReturnInstrumentForm";
            this.Text = "Return Instrument";
            this.Load += new System.EventHandler(this.ReturnInstrumentForm_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblHireID;
        private System.Windows.Forms.Label lblReturn;
        private System.Windows.Forms.Label lblPenalty;
        private System.Windows.Forms.ComboBox cmbHireID;
        private System.Windows.Forms.DateTimePicker dtpActualReturn;
        private System.Windows.Forms.TextBox txtPenalty;
        private System.Windows.Forms.Button btnCalculate;
        private System.Windows.Forms.Button btnReturn;
        private System.Windows.Forms.Button btnBack;
    }
}