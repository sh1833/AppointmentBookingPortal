namespace AppointmentBookingPortal
{
    partial class Form1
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
            this.lblHeading = new System.Windows.Forms.Label();
            this.pnlForm = new System.Windows.Forms.Panel();
            this.lblEmail = new System.Windows.Forms.Label();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.lblPassword = new System.Windows.Forms.Label();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.btnLogin = new System.Windows.Forms.Button();
            this.btnForgotPassword = new System.Windows.Forms.Button();
            this.lblOr = new System.Windows.Forms.Label();
            this.lblNoAccount = new System.Windows.Forms.Label();
            this.btnCreateAccount = new System.Windows.Forms.Button();
            this.btnExit = new System.Windows.Forms.Button();
            this.pnlHeader.SuspendLayout();
            this.pnlForm.SuspendLayout();
            this.SuspendLayout();

            
            this.pnlHeader.BackColor = System.Drawing.Color.Lime;
            this.pnlHeader.Controls.Add(this.lblLogo);
            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Size = new System.Drawing.Size(884, 50);

           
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
            this.lblTitle.Size = new System.Drawing.Size(380, 30);

      
            this.lblHeading.Font = new System.Drawing.Font("Arial", 18F, System.Drawing.FontStyle.Bold);
            this.lblHeading.Text = "Please enter your Email and Password to login";
            this.lblHeading.Location = new System.Drawing.Point(30, 65);
            this.lblHeading.Size = new System.Drawing.Size(820, 40);

            
            this.pnlForm.BackColor = System.Drawing.Color.White;
            this.pnlForm.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlForm.Controls.Add(this.lblEmail);
            this.pnlForm.Controls.Add(this.txtEmail);
            this.pnlForm.Controls.Add(this.lblPassword);
            this.pnlForm.Controls.Add(this.txtPassword);
            this.pnlForm.Controls.Add(this.btnLogin);
            this.pnlForm.Controls.Add(this.btnForgotPassword);
            this.pnlForm.Controls.Add(this.lblOr);
            this.pnlForm.Controls.Add(this.lblNoAccount);
            this.pnlForm.Controls.Add(this.btnCreateAccount);
            this.pnlForm.Location = new System.Drawing.Point(20, 115);
            this.pnlForm.Size = new System.Drawing.Size(840, 270);

            
            this.lblEmail.Font = new System.Drawing.Font("Arial", 12F);
            this.lblEmail.Text = "Email Address";
            this.lblEmail.Location = new System.Drawing.Point(30, 20);
            this.lblEmail.Size = new System.Drawing.Size(150, 25);

            this.txtEmail.Font = new System.Drawing.Font("Arial", 11F);
            this.txtEmail.Location = new System.Drawing.Point(30, 48);
            this.txtEmail.Size = new System.Drawing.Size(360, 28);
            this.txtEmail.Text = "patient@example.com";

           
            this.lblPassword.Font = new System.Drawing.Font("Arial", 12F);
            this.lblPassword.Text = "Password";
            this.lblPassword.Location = new System.Drawing.Point(30, 100);
            this.lblPassword.Size = new System.Drawing.Size(150, 25);

            
            this.txtPassword.Font = new System.Drawing.Font("Arial", 11F);
            this.txtPassword.PasswordChar = '●';
            this.txtPassword.Location = new System.Drawing.Point(30, 128);
            this.txtPassword.Size = new System.Drawing.Size(360, 28);

            this.btnLogin.BackColor = System.Drawing.Color.DodgerBlue;
            this.btnLogin.ForeColor = System.Drawing.Color.White;
            this.btnLogin.Font = new System.Drawing.Font("Arial", 13F, System.Drawing.FontStyle.Bold);
            this.btnLogin.Text = "Login";
            this.btnLogin.Location = new System.Drawing.Point(30, 180);
            this.btnLogin.Size = new System.Drawing.Size(120, 45);
            this.btnLogin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogin.Click += new System.EventHandler(this.btnLogin_Click);

            
            this.btnForgotPassword.BackColor = System.Drawing.Color.Orange;
            this.btnForgotPassword.ForeColor = System.Drawing.Color.Black;
            this.btnForgotPassword.Font = new System.Drawing.Font("Arial", 9F);
            this.btnForgotPassword.Text = "Click here if you have forgotten your password";
            this.btnForgotPassword.Location = new System.Drawing.Point(30, 230);
            this.btnForgotPassword.Size = new System.Drawing.Size(360, 30);
            this.btnForgotPassword.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnForgotPassword.Click += new System.EventHandler(this.btnForgotPassword_Click);

            this.lblOr.Font = new System.Drawing.Font("Arial", 12F);
            this.lblOr.Text = "Or";
            this.lblOr.Location = new System.Drawing.Point(480, 20);
            this.lblOr.Size = new System.Drawing.Size(40, 25);

            
            this.lblNoAccount.Font = new System.Drawing.Font("Arial", 11F);
            this.lblNoAccount.Text = "If you don't have an account";
            this.lblNoAccount.Location = new System.Drawing.Point(480, 48);
            this.lblNoAccount.Size = new System.Drawing.Size(280, 25);

            this.btnCreateAccount.BackColor = System.Drawing.Color.Cyan;
            this.btnCreateAccount.ForeColor = System.Drawing.Color.Black;
            this.btnCreateAccount.Font = new System.Drawing.Font("Arial", 14F, System.Drawing.FontStyle.Bold);
            this.btnCreateAccount.Text = "Create an account";
            this.btnCreateAccount.Location = new System.Drawing.Point(480, 80);
            this.btnCreateAccount.Size = new System.Drawing.Size(280, 120);
            this.btnCreateAccount.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCreateAccount.Click += new System.EventHandler(this.btnCreateAccount_Click);

            
            this.btnExit.BackColor = System.Drawing.Color.Firebrick;
            this.btnExit.ForeColor = System.Drawing.Color.White;
            this.btnExit.Font = new System.Drawing.Font("Arial", 11F, System.Drawing.FontStyle.Bold);
            this.btnExit.Text = "Exit";
            this.btnExit.Location = new System.Drawing.Point(790, 400);
            this.btnExit.Size = new System.Drawing.Size(80, 35);
            this.btnExit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);

            
            this.Text = "Form1";
            this.ClientSize = new System.Drawing.Size(884, 460);
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.lblHeading);
            this.Controls.Add(this.pnlForm);
            this.Controls.Add(this.btnExit);
            this.pnlHeader.ResumeLayout(false);
            this.pnlForm.ResumeLayout(false);
            this.pnlForm.PerformLayout();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblLogo;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblHeading;
        private System.Windows.Forms.Panel pnlForm;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Button btnLogin;
        private System.Windows.Forms.Button btnForgotPassword;
        private System.Windows.Forms.Label lblOr;
        private System.Windows.Forms.Label lblNoAccount;
        private System.Windows.Forms.Button btnCreateAccount;
        private System.Windows.Forms.Button btnExit;
    }
}
