using SARRIA_IT202WM_ASSIGNMENT2_MIDTERM;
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
    public partial class Daily_Planner_Form : Form
    {
        public Daily_Planner_Form()
        {
            InitializeComponent();
        }

     
        private void button2_Click(object sender, EventArgs e)
        {
            tasksListBox.Items.Clear();
            txtTaskName.Clear();
        }

        private void btnAddTask_Click_1(object sender, EventArgs e)
        {

            try
            {

                if (string.IsNullOrWhiteSpace(txtTaskName.Text))
                {
                    MessageBox.Show("Please enter a task name.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (cmbPriority.SelectedIndex == -1)
                {
                    MessageBox.Show("Please select a priority level.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string taskEntry = $"{txtTaskName.Text} (Priority: {cmbPriority.SelectedItem})";
                tasksListBox.Items.Add(taskEntry);

                txtTaskName.Clear();
            }
            catch (Exception ex)
            {

                MessageBox.Show("An error occurred: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        
    }
    }
}
