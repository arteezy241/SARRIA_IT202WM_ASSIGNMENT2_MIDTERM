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
    public partial class MDIProductivityDashboard : Form
    {
        public MDIProductivityDashboard()
        {
            InitializeComponent();
        }

        private void MDIProductivityDashboard_Load(object sender, EventArgs e)
        {

        }

        private void dailyPlannerToolStripMenuItem_Click(object sender, EventArgs e)
        {
        
            foreach (Form child in this.MdiChildren)
            {
                if (child is Daily_Planner_Form)
                {
                    child.Focus();
                    return;
                }
            }

            Daily_Planner_Form dailyPlanner = new Daily_Planner_Form();
            dailyPlanner.MdiParent = this;
            dailyPlanner.Show();
        }

        private void focusTimerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            foreach (Form child in this.MdiChildren)
            {
                if (child is Focus_Timer_Form)
                {
                    child.Focus();
                    return;
                }
            }

            Focus_Timer_Form frmTimer = new Focus_Timer_Form();
            frmTimer.MdiParent = this;
            frmTimer.Show();
        }

        private void habitTrackerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            foreach (Form child in this.MdiChildren)
            {
                if (child is Habit_Tracker_Form)
                {
                    child.Focus();
                    return;
                }
            }
            Habit_Tracker_Form frmHabit = new Habit_Tracker_Form();
            frmHabit.MdiParent = this;
            frmHabit.Show();
        }

        private void notesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            foreach (Form child in this.MdiChildren)
            {
                if (child is Notes_or_Journal_Form)
                {
                    child.Focus();
                    return;
                }
            }

            Notes_or_Journal_Form frmNotes = new Notes_or_Journal_Form();
            frmNotes.MdiParent = this;
            frmNotes.Show();
        }

        private void aboutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            foreach (Form child in this.MdiChildren)
            {
                if (child is About_Form)
                {
                    child.Focus();
                    return;
                }
            }

            About_Form frmAbout = new About_Form();
            frmAbout.MdiParent = this;
            frmAbout.Show();
        }

        private void cascadeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.Cascade);
        }

        private void tileHorizontalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.TileHorizontal);
        }

        private void tileVerticalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.TileVertical);
        }

        private void toolStripButton1_Click(object sender, EventArgs e)
        {
            dailyPlannerToolStripMenuItem.PerformClick();
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void toolStripButton2_Click(object sender, EventArgs e)
        {
            habitTrackerToolStripMenuItem.PerformClick();
        }

        private void toolStripButton3_Click(object sender, EventArgs e)
        {
            notesToolStripMenuItem.PerformClick();
        }

        private void toolStripButton4_Click(object sender, EventArgs e)
        {
            focusTimerToolStripMenuItem.PerformClick();
        }

    }
}
