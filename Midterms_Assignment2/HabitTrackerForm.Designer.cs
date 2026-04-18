namespace Midterms_Assignment2
{
    partial class HabitTrackerForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.txtHabitName = new System.Windows.Forms.TextBox();
            this.btnAddHabit = new System.Windows.Forms.Button();
            this.btnMarkDone = new System.Windows.Forms.Button();
            this.listHabits = new System.Windows.Forms.ListBox();
            this.listCompleted = new System.Windows.Forms.ListBox();
            this.SuspendLayout();
            // 
            // txtHabitName
            // 
            this.txtHabitName.Location = new System.Drawing.Point(12, 12);
            this.txtHabitName.Name = "txtHabitName";
            this.txtHabitName.Size = new System.Drawing.Size(200, 20);
            this.txtHabitName.TabIndex = 0;
            // 
            // btnAddHabit
            // 
            this.btnAddHabit.Location = new System.Drawing.Point(218, 10);
            this.btnAddHabit.Name = "btnAddHabit";
            this.btnAddHabit.Size = new System.Drawing.Size(75, 23);
            this.btnAddHabit.TabIndex = 1;
            this.btnAddHabit.Text = "Add Habit";
            this.btnAddHabit.UseVisualStyleBackColor = true;
            this.btnAddHabit.Click += new System.EventHandler(this.btnAddHabit_Click);
            // 
            // btnMarkDone
            // 
            this.btnMarkDone.Location = new System.Drawing.Point(218, 39);
            this.btnMarkDone.Name = "btnMarkDone";
            this.btnMarkDone.Size = new System.Drawing.Size(75, 23);
            this.btnMarkDone.TabIndex = 2;
            this.btnMarkDone.Text = "Mark as Done";
            this.btnMarkDone.UseVisualStyleBackColor = true;
            this.btnMarkDone.Click += new System.EventHandler(this.btnMarkDone_Click);
            // 
            // listHabits
            // 
            this.listHabits.FormattingEnabled = true;
            this.listHabits.Location = new System.Drawing.Point(12, 68);
            this.listHabits.Name = "listHabits";
            this.listHabits.Size = new System.Drawing.Size(200, 199);
            this.listHabits.TabIndex = 3;
            // 
            // listCompleted
            // 
            this.listCompleted.FormattingEnabled = true;
            this.listCompleted.Location = new System.Drawing.Point(218, 68);
            this.listCompleted.Name = "listCompleted";
            this.listCompleted.Size = new System.Drawing.Size(200, 199);
            this.listCompleted.TabIndex = 4;
            // 
            // HabitTrackerForm
            // 
            this.ClientSize = new System.Drawing.Size(450, 300);
            this.Controls.Add(this.listCompleted);
            this.Controls.Add(this.listHabits);
            this.Controls.Add(this.btnMarkDone);
            this.Controls.Add(this.btnAddHabit);
            this.Controls.Add(this.txtHabitName);
            this.Name = "HabitTrackerForm";
            this.Text = "Habit Tracker";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.TextBox txtHabitName;
        private System.Windows.Forms.Button btnAddHabit;
        private System.Windows.Forms.Button btnMarkDone;
        private System.Windows.Forms.ListBox listHabits;
        private System.Windows.Forms.ListBox listCompleted;
    }
}
