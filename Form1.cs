using System;
using System.Diagnostics;
using System.Windows.Forms;

namespace StopwatchApp
{
    public partial class Form1 : Form
    {
        private Stopwatch stopwatch;

        public Form1()
        {
            InitializeComponent();

            stopwatch = new Stopwatch();

            timer1.Interval = 100;
            timer1.Tick += Timer1_Tick;

            btnStart.Click += BtnStart_Click;
            btnEnd.Click += BtnEnd_Click;
            btnExit.Click += BtnExit_Click;

            lblStartTime.Text = "Start Time:";
            lblEndTime.Text = "End Time:";
            lblElapsed.Text = "Elapsed Time:";

            lblBlank1.Text = "00:00:00.0"; 
            lblBlank2.Text = "";
            lblBlank3.Text = "00:00:00.0";
        }

        private void BtnStart_Click(object? sender, EventArgs e)
        {
            stopwatch.Reset();   
            stopwatch.Start();   

            lblBlank1.Text = "00:00:00.0"; 
            lblBlank2.Text = "";            
            lblBlank3.Text = "00:00:00.0";  

            timer1.Start();
        }

        private void BtnEnd_Click(object? sender, EventArgs e)
        {
            stopwatch.Stop();
            timer1.Stop();

            
            lblBlank2.Text = lblBlank3.Text;
        }

        private void BtnExit_Click(object? sender, EventArgs e)
        {
            Application.Exit();
        }

        private void Timer1_Tick(object? sender, EventArgs e)
        {
            if (stopwatch.IsRunning)
            {
                TimeSpan elapsed = stopwatch.Elapsed;

                lblBlank3.Text =
                    $"{elapsed.Hours:D2}:{elapsed.Minutes:D2}:{elapsed.Seconds:D2}.{elapsed.Milliseconds / 10:D2}";
            }
        }
    }
}