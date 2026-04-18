using System;
using System.Windows.Forms;

namespace Midterms_Assignment2
{
    public partial class HabitTrackerForm : Form
    {
        public HabitTrackerForm()
        {
            InitializeComponent();
        }

        private void btnAddHabit_Click(object sender, EventArgs e)
        {
            try
            {
                string habit = txtHabitName.Text.Trim();
                if (string.IsNullOrEmpty(habit))
                {
                    MessageBox.Show("Habit name cannot be empty.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                listHabits.Items.Add(habit);
                txtHabitName.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error adding habit: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnMarkDone_Click(object sender, EventArgs e)
        {
            try
            {
                if (listHabits.SelectedItem == null)
                {
                    MessageBox.Show("Select a habit to mark as done.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var item = listHabits.SelectedItem.ToString();
                listCompleted.Items.Add($"{DateTime.Now:yyyy-MM-dd} - {item}");
                listHabits.Items.Remove(listHabits.SelectedItem);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error marking habit: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
