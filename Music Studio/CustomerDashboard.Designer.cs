namespace Music_Studio
{
    partial class CustomerDashboard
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
            this.components = new System.ComponentModel.Container();
            this.lblTitle = new System.Windows.Forms.Label();
            this.btnReservation = new System.Windows.Forms.Button();
            this.btnHire = new System.Windows.Forms.Button();
            this.btnMyReservations = new System.Windows.Forms.Button();
            this.btnMyHires = new System.Windows.Forms.Button();
            this.btnPenalty = new System.Windows.Forms.Button();
            this.btnRecommend = new System.Windows.Forms.Button();
            this.lblCustomer = new System.Windows.Forms.Label();
            this.sessionTimer = new System.Windows.Forms.Timer(this.components);
            this.btnLogout = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 27.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.Location = new System.Drawing.Point(110, 44);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(830, 42);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "SaRiGaMa Music Studio Customer Dashboard";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblTitle.Click += new System.EventHandler(this.lblTitle_Click);
            // 
            // btnReservation
            // 
            this.btnReservation.BackColor = System.Drawing.Color.MintCream;
            this.btnReservation.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnReservation.Location = new System.Drawing.Point(132, 115);
            this.btnReservation.Name = "btnReservation";
            this.btnReservation.Size = new System.Drawing.Size(180, 179);
            this.btnReservation.TabIndex = 1;
            this.btnReservation.Text = "Make Reservation";
            this.btnReservation.UseVisualStyleBackColor = false;
            this.btnReservation.Click += new System.EventHandler(this.btnReservation_Click);
            // 
            // btnHire
            // 
            this.btnHire.BackColor = System.Drawing.Color.MintCream;
            this.btnHire.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnHire.Location = new System.Drawing.Point(436, 115);
            this.btnHire.Name = "btnHire";
            this.btnHire.Size = new System.Drawing.Size(180, 179);
            this.btnHire.TabIndex = 2;
            this.btnHire.Text = "Hire Instrument";
            this.btnHire.UseVisualStyleBackColor = false;
            this.btnHire.Click += new System.EventHandler(this.btnHire_Click);
            // 
            // btnMyReservations
            // 
            this.btnMyReservations.BackColor = System.Drawing.Color.MintCream;
            this.btnMyReservations.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnMyReservations.Location = new System.Drawing.Point(736, 115);
            this.btnMyReservations.Name = "btnMyReservations";
            this.btnMyReservations.Size = new System.Drawing.Size(180, 180);
            this.btnMyReservations.TabIndex = 3;
            this.btnMyReservations.Text = "My Reservations";
            this.btnMyReservations.UseVisualStyleBackColor = false;
            this.btnMyReservations.Click += new System.EventHandler(this.btnMyReservations_Click);
            // 
            // btnMyHires
            // 
            this.btnMyHires.BackColor = System.Drawing.Color.MintCream;
            this.btnMyHires.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnMyHires.Location = new System.Drawing.Point(132, 343);
            this.btnMyHires.Name = "btnMyHires";
            this.btnMyHires.Size = new System.Drawing.Size(180, 179);
            this.btnMyHires.TabIndex = 4;
            this.btnMyHires.Text = "My Hires";
            this.btnMyHires.UseVisualStyleBackColor = false;
            this.btnMyHires.Click += new System.EventHandler(this.btnMyHires_Click);
            // 
            // btnPenalty
            // 
            this.btnPenalty.BackColor = System.Drawing.Color.MintCream;
            this.btnPenalty.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPenalty.Location = new System.Drawing.Point(436, 342);
            this.btnPenalty.Name = "btnPenalty";
            this.btnPenalty.Size = new System.Drawing.Size(180, 179);
            this.btnPenalty.TabIndex = 5;
            this.btnPenalty.Text = "Penalties";
            this.btnPenalty.UseVisualStyleBackColor = false;
            this.btnPenalty.Click += new System.EventHandler(this.btnPenalty_Click);
            // 
            // btnRecommend
            // 
            this.btnRecommend.BackColor = System.Drawing.Color.MintCream;
            this.btnRecommend.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRecommend.Location = new System.Drawing.Point(736, 342);
            this.btnRecommend.Name = "btnRecommend";
            this.btnRecommend.Size = new System.Drawing.Size(180, 179);
            this.btnRecommend.TabIndex = 6;
            this.btnRecommend.Text = "Recommended Instruments";
            this.btnRecommend.UseVisualStyleBackColor = false;
            this.btnRecommend.Click += new System.EventHandler(this.btnRecommend_Click);
            // 
            // lblCustomer
            // 
            this.lblCustomer.AutoSize = true;
            this.lblCustomer.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCustomer.Location = new System.Drawing.Point(876, 9);
            this.lblCustomer.Name = "lblCustomer";
            this.lblCustomer.Size = new System.Drawing.Size(72, 16);
            this.lblCustomer.TabIndex = 7;
            this.lblCustomer.Text = "Welcome";
            // 
            // sessionTimer
            // 
            this.sessionTimer.Enabled = true;
            this.sessionTimer.Interval = 60000;
            this.sessionTimer.Tick += new System.EventHandler(this.sessionTimer_Tick);
            // 
            // btnLogout
            // 
            this.btnLogout.Location = new System.Drawing.Point(12, 498);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(75, 23);
            this.btnLogout.TabIndex = 8;
            this.btnLogout.Text = "Logout";
            this.btnLogout.UseVisualStyleBackColor = true;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            // 
            // CustomerDashboard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.ClientSize = new System.Drawing.Size(1060, 534);
            this.Controls.Add(this.btnLogout);
            this.Controls.Add(this.lblCustomer);
            this.Controls.Add(this.btnRecommend);
            this.Controls.Add(this.btnPenalty);
            this.Controls.Add(this.btnMyHires);
            this.Controls.Add(this.btnMyReservations);
            this.Controls.Add(this.btnHire);
            this.Controls.Add(this.btnReservation);
            this.Controls.Add(this.lblTitle);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "CustomerDashboard";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Customer Dashboard";
            this.Load += new System.EventHandler(this.CustomerDashboard_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Button btnReservation;
        private System.Windows.Forms.Button btnHire;
        private System.Windows.Forms.Button btnMyReservations;
        private System.Windows.Forms.Button btnMyHires;
        private System.Windows.Forms.Button btnPenalty;
        private System.Windows.Forms.Button btnRecommend;
        private System.Windows.Forms.Label lblCustomer;
        private System.Windows.Forms.Timer sessionTimer;
        private System.Windows.Forms.Button btnLogout;
    }
}