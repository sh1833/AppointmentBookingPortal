using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace AppointmentBookingPortal
{
    public partial class Form3 : Form
    {
        private Dictionary<string, bool> patientBookings = new Dictionary<string, bool>();
        private Dictionary<string, string> doctorSchedule = new Dictionary<string, string>();
        private DateTime currentWeekStart;
        private string patientEmail;

        private readonly string[] timeSlots = {
            "8am to 10am",
            "10am to 12pm",
            "2pm to 4pm",
            "4pm to 6pm"
        };

        public Form3(string email = "patient@example.com")
        {
            InitializeComponent();
            patientEmail = email;
            lblPatient.Text = "Logged in as: " + patientEmail;
            currentWeekStart = GetMonday(DateTime.Today);
            BuildDoctorSchedule();
            RenderCalendar();
        }

        private DateTime GetMonday(DateTime date)
        {
            int diff = (7 + (date.DayOfWeek - DayOfWeek.Monday)) % 7;
            return date.AddDays(-diff).Date;
        }

        private void BuildDoctorSchedule()
        {
            int[,] pattern = {
                { 0, 1, 2, 0, 1 },
                { 0, 0, 1, 1, 0 },
                { 1, 0, 0, 2, 1 },
                { 1, 1, 0, 0, 2 }
            };

            for (int week = 0; week < 3; week++)
            {
                DateTime weekStart = currentWeekStart.AddDays(week * 7);
                for (int d = 0; d < 5; d++)
                {
                    string dateKey = weekStart.AddDays(d).ToString("dd/MM/yy");
                    for (int t = 0; t < timeSlots.Length; t++)
                    {
                        string key = dateKey + "_" + timeSlots[t];
                        int val = pattern[t, d];
                        if (val == 0) doctorSchedule[key] = "Free";
                        else if (val == 1) doctorSchedule[key] = "Busy";
                        else doctorSchedule[key] = "Unavailable";
                    }
                }
            }
        }

        
        private bool IsInThePast(DateTime day, string timeSlot)
        {
            
            int endHour = 10; // default
            if (timeSlot == "8am to 10am")  endHour = 10;
            else if (timeSlot == "10am to 12pm") endHour = 12;
            else if (timeSlot == "2pm to 4pm")  endHour = 16;
            else if (timeSlot == "4pm to 6pm")  endHour = 18;

            DateTime slotEnd = day.Date.AddHours(endHour);
            return slotEnd < DateTime.Now;
        }

        private void RenderCalendar()
        {
            var toRemove = new List<Control>();
            foreach (Control c in this.Controls)
                if (c.Tag != null && c.Tag.ToString() == "cal")
                    toRemove.Add(c);
            foreach (Control c in toRemove)
                this.Controls.Remove(c);

            int left = 10;
            int top = 110;
            int timeColW = 120;
            int colW = 130;
            int rowH = 65;

            lblWeekRange.Text = "Week of: " + currentWeekStart.ToString("dd/MM/yyyy") +
                                "  -  " + currentWeekStart.AddDays(4).ToString("dd/MM/yyyy");

            string[] dayNames = { "Mon", "Tue", "Wed", "Thu", "Fri" };

            
            Label cornerLbl = new Label();
            cornerLbl.Text = "Date";
            cornerLbl.Font = new Font("Arial", 9F, FontStyle.Bold);
            cornerLbl.BackColor = Color.DimGray;
            cornerLbl.ForeColor = Color.White;
            cornerLbl.TextAlign = ContentAlignment.MiddleCenter;
            cornerLbl.Location = new Point(left, top);
            cornerLbl.Size = new Size(timeColW - 2, 40);
            cornerLbl.Tag = "cal";
            this.Controls.Add(cornerLbl);

            
            for (int d = 0; d < 5; d++)
            {
                DateTime day = currentWeekStart.AddDays(d);
                Label dateLbl = new Label();
                dateLbl.Text = dayNames[d] + "\n" + day.ToString("dd/MM/yy");
                dateLbl.Font = new Font("Arial", 9F, FontStyle.Bold);
                dateLbl.BackColor = Color.DimGray;
                dateLbl.ForeColor = Color.White;
                dateLbl.TextAlign = ContentAlignment.MiddleCenter;
                dateLbl.Location = new Point(left + timeColW + d * colW, top);
                dateLbl.Size = new Size(colW - 2, 40);
                dateLbl.Tag = "cal";
                this.Controls.Add(dateLbl);
            }

            
            for (int t = 0; t < timeSlots.Length; t++)
            {
                int rowY = top + 42 + t * rowH;
                if (t >= 2) rowY += 38;

                
                if (t == 2)
                {
                    Label lunchLbl = new Label();
                    lunchLbl.Text = "Lunch Break";
                    lunchLbl.Font = new Font("Arial", 13F, FontStyle.Bold);
                    lunchLbl.BackColor = Color.MediumVioletRed;
                    lunchLbl.ForeColor = Color.White;
                    lunchLbl.TextAlign = ContentAlignment.MiddleCenter;
                    lunchLbl.Location = new Point(left, top + 42 + 2 * rowH);
                    lunchLbl.Size = new Size(timeColW + 5 * colW - 2, 36);
                    lunchLbl.Tag = "cal";
                    this.Controls.Add(lunchLbl);
                }

                
                Label timeLbl = new Label();
                timeLbl.Text = timeSlots[t];
                timeLbl.Font = new Font("Arial", 9F, FontStyle.Bold);
                timeLbl.BackColor = Color.DimGray;
                timeLbl.ForeColor = Color.White;
                timeLbl.TextAlign = ContentAlignment.MiddleCenter;
                timeLbl.Location = new Point(left, rowY);
                timeLbl.Size = new Size(timeColW - 2, rowH - 2);
                timeLbl.Tag = "cal";
                this.Controls.Add(timeLbl);

                
                for (int d = 0; d < 5; d++)
                {
                    DateTime day = currentWeekStart.AddDays(d);
                    string dateKey = day.ToString("dd/MM/yy");
                    string slotKey = dateKey + "_" + timeSlots[t];

                    bool isBooked = patientBookings.ContainsKey(slotKey);
                    bool isPast = IsInThePast(day, timeSlots[t]);
                    doctorSchedule.TryGetValue(slotKey, out string status);
                    if (status == null) status = "Busy";

                    Button slotBtn = new Button();
                    slotBtn.Location = new Point(left + timeColW + d * colW, rowY);
                    slotBtn.Size = new Size(colW - 2, rowH - 2);
                    slotBtn.Tag = "cal";
                    slotBtn.FlatStyle = FlatStyle.Flat;
                    slotBtn.FlatAppearance.BorderSize = 1;
                    slotBtn.Font = new Font("Arial", 9F, FontStyle.Bold);
                    slotBtn.Name = slotKey;
                    slotBtn.Cursor = Cursors.Hand;

                    if (isPast && !isBooked)
                    {
                        
                        slotBtn.Text = "Past";
                        slotBtn.BackColor = Color.Gray;
                        slotBtn.ForeColor = Color.White;
                        slotBtn.Click += PastBtn_Click;
                    }
                    else if (isBooked)
                    {
                        
                        slotBtn.Text = "Booked\n(Click to Cancel)";
                        slotBtn.BackColor = Color.Gold;
                        slotBtn.ForeColor = Color.Black;
                        slotBtn.Click += CancelBtn_Click;
                    }
                    else if (status == "Free")
                    {
                        
                        slotBtn.Text = "Free";
                        slotBtn.BackColor = Color.LimeGreen;
                        slotBtn.ForeColor = Color.Black;
                        slotBtn.Click += SlotBtn_Click;
                    }
                    else if (status == "Busy")
                    {
                        
                        slotBtn.Text = "Busy";
                        slotBtn.BackColor = Color.Orange;
                        slotBtn.ForeColor = Color.Black;
                        slotBtn.Click += BusyBtn_Click;
                    }
                    else
                    {
                        
                        slotBtn.Text = "Too Busy/\nUnavailable";
                        slotBtn.BackColor = Color.Red;
                        slotBtn.ForeColor = Color.White;
                        slotBtn.Click += UnavailableBtn_Click;
                    }

                    this.Controls.Add(slotBtn);
                }
            }

            btnPrevWeek.BringToFront();
            btnNextWeek.BringToFront();
            btnExit.BringToFront();
            btnLogout.BringToFront();
            lblStatus.BringToFront();
            lblLegend.BringToFront();
        }

        
        private void PastBtn_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            ParseKey(btn.Name, out string date, out string time);

            MessageBox.Show(
                "Error: You cannot book this appointment!\n\n" +
                "  Date:  " + date + "\n" +
                "  Time:  " + time + "\n\n" +
                "This time slot is in the PAST.\n" +
                "You can only book appointments for\n" +
                "today or future dates.\n\n" +
                "Please select an upcoming slot.",
                "Cannot Book - Past Appointment",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }

        
        private void SlotBtn_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            ParseKey(btn.Name, out string date, out string time);

            DialogResult confirm = MessageBox.Show(
                "Would you like to book this appointment?\n\n" +
                "  Date:  " + date + "\n" +
                "  Time:  " + time + "\n\n" +
                "Click YES to confirm.",
                "Confirm Appointment",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                patientBookings[btn.Name] = true;
                RenderCalendar();
                MessageBox.Show(
                    "Appointment Confirmed!\n\n" +
                    "  Date:  " + date + "\n" +
                    "  Time:  " + time + "\n\n" +
                    "Your slot is now shown in GOLD on the calendar.\n" +
                    "Click it again if you need to cancel.",
                    "Booking Successful",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                lblStatus.Text = "Last booked: " + date + " at " + time;
                lblStatus.ForeColor = Color.DarkGreen;
                lblStatus.Visible = true;
            }
        }

        
        private void BusyBtn_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            ParseKey(btn.Name, out string date, out string time);

            DialogResult result = MessageBox.Show(
                "This slot is currently BUSY.\n\n" +
                "  Date:  " + date + "\n" +
                "  Time:  " + time + "\n\n" +
                "The doctor already has appointments at this time.\n" +
                "However, you can still request this slot and\n" +
                "the surgery will contact you to confirm.\n\n" +
                "Would you like to request this slot anyway?",
                "Slot is Busy - Request Anyway?",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                patientBookings[btn.Name] = true;
                RenderCalendar();
                MessageBox.Show(
                    "Appointment Request Submitted!\n\n" +
                    "  Date:  " + date + "\n" +
                    "  Time:  " + time + "\n\n" +
                    "Please note: this is a busy slot so your request\n" +
                    "is subject to approval by the surgery.\n" +
                    "You will be contacted to confirm.",
                    "Request Submitted",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                lblStatus.Text = "Requested busy slot: " + date + " at " + time;
                lblStatus.ForeColor = Color.DarkOrange;
                lblStatus.Visible = true;
            }
        }

        
        private void UnavailableBtn_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            ParseKey(btn.Name, out string date, out string time);

            MessageBox.Show(
                "Sorry! You cannot book this appointment.\n\n" +
                "  Date:  " + date + "\n" +
                "  Time:  " + time + "\n\n" +
                "This slot is UNAVAILABLE.\n" +
                "The doctor is not available at this time.\n\n" +
                "Please select a FREE (green) slot,\n" +
                "or contact your GP surgery for help:\n" +
                "Phone: 01234 567890",
                "Slot Unavailable - Cannot Book",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }

        
        private void CancelBtn_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            ParseKey(btn.Name, out string date, out string time);

            DialogResult result = MessageBox.Show(
                "Would you like to CANCEL this appointment?\n\n" +
                "  Date:  " + date + "\n" +
                "  Time:  " + time + "\n\n" +
                "Click YES to cancel your booking.",
                "Cancel Appointment",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                patientBookings.Remove(btn.Name);
                RenderCalendar();
                MessageBox.Show(
                    "Appointment Cancelled Successfully.\n\n" +
                    "  Date:  " + date + "\n" +
                    "  Time:  " + time + "\n\n" +
                    "The slot is now available again on the calendar.",
                    "Cancellation Confirmed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                lblStatus.Text = "Cancelled: " + date + " at " + time;
                lblStatus.ForeColor = Color.Red;
                lblStatus.Visible = true;
            }
        }

        private void ParseKey(string slotKey, out string date, out string time)
        {
            int idx = slotKey.IndexOf('_');
            date = slotKey.Substring(0, idx);
            time = slotKey.Substring(idx + 1);
        }

        private void btnPrevWeek_Click(object sender, EventArgs e)
        {
            DateTime today = GetMonday(DateTime.Today);
            if (currentWeekStart > today)
            {
                currentWeekStart = currentWeekStart.AddDays(-7);
                RenderCalendar();
            }
            else
            {
                MessageBox.Show("You are already viewing the current week.",
                    "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnNextWeek_Click(object sender, EventArgs e)
        {
            currentWeekStart = currentWeekStart.AddDays(7);
            RenderCalendar();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            Form1 login = new Form1();
            login.Show();
            this.Close();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
