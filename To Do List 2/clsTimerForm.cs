using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace To_Do_List_2
{
    public partial class clsTimerForm : Form
    {
        public clsTimerForm()
        {
            InitializeComponent();
        }

        DateTime Difference;
        DateTime TimeNow = DateTime.Now;

        private void btnStart_Click(object sender, EventArgs e)
        {
            ErrorProvider noty = new ErrorProvider();
            if (string.IsNullOrEmpty(txtTitel.Text))
            {
                noty.SetError(txtTitel, "Text Should have a value!");
                 txtTitel.Focus();

            }
            else
            {
                TimeNow = DateTime.Now;
                TimeSpan tasktime = new TimeSpan(Convert.ToInt16(nudHours.Value)
                , Convert.ToInt16(nudMinute.Value),Convert.ToInt16(nudSecond.Value));

                Difference = TimeNow.Add(tasktime);
                TaskTimer.Start();

            }
        }

        private void TaskTimer_Tick(object sender, EventArgs e)
        {

            TimeNow = DateTime.Now;
            TimeSpan dt = Difference - TimeNow;

            string formattedTimeDifference = dt.ToString(@"hh\:mm\:ss");
            lblTimer.Text = formattedTimeDifference;


            if (dt.TotalSeconds <= 0)
            {

                TaskTimer.Stop();
                notifyIcon1.Icon = SystemIcons.Application;
                notifyIcon1.BalloonTipIcon = ToolTipIcon.None;
                notifyIcon1.BalloonTipTitle = "Hiiiiii";
                notifyIcon1.BalloonTipText = txtTitel.Text;
                notifyIcon1.ShowBalloonTip(1000);
              

            }
        }

        private void btnStop_Click(object sender, EventArgs e)
        {
            TaskTimer.Stop();
            TimeSpan tim = TimeSpan.Zero;

            nudHours.Value = 0;
            nudMinute.Value = 0;
            nudSecond.Value = 0;

            string formattedTimeDifference = tim.ToString(@"hh\:mm\:ss");
            lblTimer.Text = formattedTimeDifference;
           txtTitel.Text = "";

        }
    }
}
