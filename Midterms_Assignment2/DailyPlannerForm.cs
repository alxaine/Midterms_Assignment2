using System;
using System.Windows.Forms;

namespace Midterms_Assignment2
{
    public partial class DailyPlannerForm : Form
    {
        public DailyPlannerForm()
        {
            InitializeComponent();
            comboPriority.Items.AddRange(new string[] { "High", "Medium", "Low" });
            comboPriority.SelectedIndex = 1;
        }

        private void btnAddTask_Click(object sender, EventArgs e)
        {
            try
            {
                string name = txtTaskName.Text.Trim();
                string priority = comboPriority.SelectedItem?.ToString() ?? "Medium";

                if (string.IsNullOrEmpty(name))
                {
                    MessageBox.Show("Task name cannot be empty.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string item = $"{DateTime.Now:yyyy-MM-dd} - [{priority}] {name}";
                listTasks.Items.Add(item);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error adding task: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtTaskName.Clear();
            comboPriority.SelectedIndex = 1;
        }
    }
}
