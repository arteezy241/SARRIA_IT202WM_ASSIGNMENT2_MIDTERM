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
    public partial class Habit_Tracker_Form : Form
    {
        public Habit_Tracker_Form()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                // Step 8: Validation - Ensure the habit name isn't empty
                if (string.IsNullOrWhiteSpace(txtHabitName.Text))
                {
                    MessageBox.Show("Please enter a habit name.", "Validation Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Step 7: Dynamic Update - Add habit to the list
                lstHabits.Items.Add(txtHabitName.Text);
                txtHabitName.Clear();
                txtHabitName.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding habit: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (lstHabits.SelectedIndex != -1)
            {
                int index = lstHabits.SelectedIndex;
                string habit = lstHabits.SelectedItem.ToString();

                // Append status to the habit name
                if (!habit.Contains(" (Completed)"))
                {
                    lstHabits.Items[index] = habit + " (Completed)";
                }
            }
            else
            {
                MessageBox.Show("Please select a habit from the list first.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}
