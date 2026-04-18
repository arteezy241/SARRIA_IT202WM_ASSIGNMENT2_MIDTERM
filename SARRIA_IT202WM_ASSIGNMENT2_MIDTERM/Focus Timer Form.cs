using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SARRIA_IT202WM_ASSIGNMENT2_MIDTERM
{
    public partial class Focus_Timer_Form : Form
    {
        private int totalSeconds = 0;

        public Focus_Timer_Form()
        {
            InitializeComponent();
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            try
            {
                if (int.TryParse(txtMinutes.Text, out int minutes) && minutes > 0)
                {
                    totalSeconds = minutes * 60; 
                    UpdateDisplay();

                    timer1.Start();
                    txtMinutes.Enabled = false;
                    btnStart.Enabled = false;
                }
                else
                {
                  MessageBox.Show("Please enter a valid number of minutes (greater than 0).",
                                    "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnStop_Click(object sender, EventArgs e)
        {
            timer1.Stop();
            txtMinutes.Enabled = true;
            btnStart.Enabled = true;
        }

        private void UpdateDisplay()
        {
            int mins = totalSeconds / 60;
            int secs = totalSeconds % 60;
            labelz.Text = string.Format("{0:00}:{1:00}", mins, secs);
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (totalSeconds > 0)
            {
                totalSeconds--;
                UpdateDisplay();
            }
            else
            {
                timer1.Stop();
                txtMinutes.Enabled = true;
                btnStart.Enabled = true;
                MessageBox.Show("Focus session complete!", "Timer Finished", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}
