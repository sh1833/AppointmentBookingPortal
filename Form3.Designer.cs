namespace AppointmentBookingPortal
{
    partial class Form3
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblLogo = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblMainHeading = new System.Windows.Forms.Label();
            this.lblPatient = new System.Windows.Forms.Label();
            this.lblWeekRange = new System.Windows.Forms.Label();
            this.lblLegend = new System.Windows.Forms.Label();
            this.lblStatus = new System.Windows.Forms.Label();
            this.btnPrevWeek = new System.Windows.Forms.Button();
            this.btnNextWeek = new System.Windows.Forms.Button();
            this.btnExit = new System.Windows.Forms.Button();
            this.btnLogout = new System.Windows.Forms.Button();
            this.pnlHeader.SuspendLayout();
            this.SuspendLayout();

            
            this.pnlHeader.BackColor = System.Drawing.Color.Lime;
            this.pnlHeader.Controls.Add(this.lblLogo);
            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Size = new System.Drawing.Size(900, 50);

            
            this.lblLogo.BackColor = System.Drawing.Color.DodgerBlue;
            this.lblLogo.ForeColor = System.Drawing.Color.Cyan;
            this.lblLogo.Font = new System.Drawing.Font("Arial", 14F, System.Drawing.FontStyle.Bold);
            this.lblLogo.Text = "A.B.P";
            this.lblLogo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblLogo.Location = new System.Drawing.Point(5, 5);
            this.lblLogo.Size = new System.Drawing.Size(80, 40);

           
            this.lblTitle.Font = new System.Drawing.Font("Arial", 14F);
            this.lblTitle.Text = "Appointment Booking Portal";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblTitle.Location = new System.Drawing.Point(250, 10);
            this.lblTitle.Size = new System.Drawing.Size(400, 30);

            this.lblMainHeading.Font = new System.Drawing.Font("Arial", 15F, System.Drawing.FontStyle.Bold);
            this.lblMainHeading.Text = "Your GB Doctor\'s availability in real-time";
            this.lblMainHeading.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblMainHeading.Location = new System.Drawing.Point(0, 52);
            this.lblMainHeading.Size = new System.Drawing.Size(900, 32);

            this.lblPatient.Font = new System.Drawing.Font("Arial", 9F);
            this.lblPatient.ForeColor = System.Drawing.Color.DimGray;
            this.lblPatient.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblPatient.Location = new System.Drawing.Point(550, 52);
            this.lblPatient.Size = new System.Drawing.Size(340, 20);

            
            this.lblWeekRange.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold);
            this.lblWeekRange.ForeColor = System.Drawing.Color.DimGray;
            this.lblWeekRange.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblWeekRange.Location = new System.Drawing.Point(0, 82);
            this.lblWeekRange.Size = new System.Drawing.Size(900, 20);

            
            this.lblLegend.Font = new System.Drawing.Font("Arial", 9F);
            this.lblLegend.ForeColor = System.Drawing.Color.DimGray;
            this.lblLegend.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblLegend.Text = "GREEN = Free    ORANGE = Busy    RED = Unavailable    GOLD = Your Booking    GREY = Past (cannot book)";
            this.lblLegend.Location = new System.Drawing.Point(0, 530);
            this.lblLegend.Size = new System.Drawing.Size(900, 22);

            
            this.lblStatus.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.lblStatus.ForeColor = System.Drawing.Color.DarkGreen;
            this.lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblStatus.Location = new System.Drawing.Point(0, 555);
            this.lblStatus.Size = new System.Drawing.Size(900, 22);
            this.lblStatus.Visible = false;

            
            this.btnPrevWeek.BackColor = System.Drawing.Color.LimeGreen;
            this.btnPrevWeek.ForeColor = System.Drawing.Color.Black;
            this.btnPrevWeek.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.btnPrevWeek.Text = "<<-- Show Current Week";
            this.btnPrevWeek.Location = new System.Drawing.Point(100, 585);
            this.btnPrevWeek.Size = new System.Drawing.Size(210, 38);
            this.btnPrevWeek.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPrevWeek.Click += new System.EventHandler(this.btnPrevWeek_Click);

           
            this.btnNextWeek.BackColor = System.Drawing.Color.DarkOrange;
            this.btnNextWeek.ForeColor = System.Drawing.Color.White;
            this.btnNextWeek.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.btnNextWeek.Text = "Show Next Week -->>";
            this.btnNextWeek.Location = new System.Drawing.Point(590, 585);
            this.btnNextWeek.Size = new System.Drawing.Size(200, 38);
            this.btnNextWeek.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNextWeek.Click += new System.EventHandler(this.btnNextWeek_Click);

            
            this.btnExit.BackColor = System.Drawing.Color.Firebrick;
            this.btnExit.ForeColor = System.Drawing.Color.White;
            this.btnExit.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.btnExit.Text = "Exit";
            this.btnExit.Location = new System.Drawing.Point(10, 585);
            this.btnExit.Size = new System.Drawing.Size(75, 38);
            this.btnExit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);

            
            this.btnLogout.BackColor = System.Drawing.Color.Firebrick;
            this.btnLogout.ForeColor = System.Drawing.Color.White;
            this.btnLogout.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.btnLogout.Text = "Logout";
            this.btnLogout.Location = new System.Drawing.Point(815, 585);
            this.btnLogout.Size = new System.Drawing.Size(75, 38);
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);

           
            this.Text = "Form2";
            this.ClientSize = new System.Drawing.Size(900, 638);
            this.BackColor = System.Drawing.Color.White;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.lblMainHeading);
            this.Controls.Add(this.lblPatient);
            this.Controls.Add(this.lblWeekRange);
            this.Controls.Add(this.lblLegend);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.btnPrevWeek);
            this.Controls.Add(this.btnNextWeek);
            this.Controls.Add(this.btnExit);
            this.Controls.Add(this.btnLogout);
            this.pnlHeader.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblLogo;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblMainHeading;
        private System.Windows.Forms.Label lblPatient;
        private System.Windows.Forms.Label lblWeekRange;
        private System.Windows.Forms.Label lblLegend;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Button btnPrevWeek;
        private System.Windows.Forms.Button btnNextWeek;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.Button btnLogout;
    }
}
