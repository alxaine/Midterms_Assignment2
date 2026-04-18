using System;
using System.Windows.Forms;

namespace Midterms_Assignment2
{
    public partial class FocusTimerForm : Form
    {
        private int remainingSeconds;

        public FocusTimerForm()
        {
            InitializeComponent();
            lblCountdown.Text = "00:00";
            timer.Interval = 1000;
            timer.Tick += Timer_Tick;
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            try
            {
                if (remainingSeconds <= 0)
                {
                    timer.Stop();
                    MessageBox.Show("Time's up!", "Timer", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    lblCountdown.Text = "00:00";
                    return;
                }

                remainingSeconds--;
                lblCountdown.Text = TimeSpan.FromSeconds(remainingSeconds).ToString("mm\\:ss");
            }
            catch (Exception ex)
            {
                timer.Stop();
                MessageBox.Show($"Timer error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            try
            {
                if (!int.TryParse(txtMinutes.Text.Trim(), out int minutes) || minutes < 0)
                {
                    MessageBox.Show("Enter a valid number of minutes.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                remainingSeconds = minutes * 60;
                lblCountdown.Text = TimeSpan.FromSeconds(remainingSeconds).ToString("mm\\:ss");
                timer.Start();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to start timer: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnStop_Click(object sender, EventArgs e)
        {
            timer.Stop();
        }
    }
}
