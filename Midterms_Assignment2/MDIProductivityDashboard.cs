using System;
using System.Linq;
using System.Windows.Forms;

namespace Midterms_Assignment2
{
    public partial class MDIProductivityDashboard : Form
    {
        public MDIProductivityDashboard()
        {
            InitializeComponent();
        }

        private void OpenChildForm(Type formType)
        {
            try
            {
                foreach (Form open in Application.OpenForms)
                {
                    if (open.GetType() == formType)
                    {
                        open.BringToFront();
                        return;
                    }
                }

                Form child = (Form)Activator.CreateInstance(formType);
                child.MdiParent = this;
                child.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Unable to open form: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void menuDailyPlanner_Click(object sender, EventArgs e) => OpenChildForm(typeof(DailyPlannerForm));
        private void menuHabitTracker_Click(object sender, EventArgs e) => OpenChildForm(typeof(HabitTrackerForm));
        private void menuNotes_Click(object sender, EventArgs e) => OpenChildForm(typeof(NotesForm));
        private void menuFocusTimer_Click(object sender, EventArgs e) => OpenChildForm(typeof(FocusTimerForm));
        private void menuExit_Click(object sender, EventArgs e) => this.Close();
        private void menuCascade_Click(object sender, EventArgs e) => this.LayoutMdi(MdiLayout.Cascade);
        private void menuTileHorizontal_Click(object sender, EventArgs e) => this.LayoutMdi(MdiLayout.TileHorizontal);
        private void menuTileVertical_Click(object sender, EventArgs e) => this.LayoutMdi(MdiLayout.TileVertical);
        private void menuAbout_Click(object sender, EventArgs e) => OpenChildForm(typeof(AboutForm));

        private void toolDailyPlanner_Click(object sender, EventArgs e) => OpenChildForm(typeof(DailyPlannerForm));
        private void toolHabitTracker_Click(object sender, EventArgs e) => OpenChildForm(typeof(HabitTrackerForm));
        private void toolNotes_Click(object sender, EventArgs e) => OpenChildForm(typeof(NotesForm));
        private void toolFocusTimer_Click(object sender, EventArgs e) => OpenChildForm(typeof(FocusTimerForm));
    }
}
