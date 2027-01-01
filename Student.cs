using System;
using System.Drawing;
using System.Windows.Forms;

namespace Project1_CS_412
{
    public partial class Student : Form
    {
        public Student()
        {
            InitializeComponent();
            Theme.Setup(this, "Overview", 1000, 550);
            tabControl1.Hide();
            Controls.Add(label1);
            Controls.Add(groupBox1);
            Controls.Add(groupBox2);
            Theme.LabelStyle(label1, "Student dashboard", 26, 24, 900);
            label1.Font = Theme.Title;
            Theme.Group(groupBox1, "Calendar", 26, 90, 390, 410);
            Theme.Group(groupBox2, "Quick notes", 438, 90, 536, 410);

            Label month = new Label();
            Label day = new Label();
            Label weekday = new Label();
            Theme.LabelStyle(month, "", 26, 46, 338);
            Theme.LabelStyle(day, "", 26, 98, 338);
            Theme.LabelStyle(weekday, "", 26, 222, 338);
            month.Height = 52;
            day.Height = 124;
            weekday.Height = 52;
            month.TextAlign = day.TextAlign = weekday.TextAlign = ContentAlignment.MiddleCenter;
            month.Font = weekday.Font = Theme.Title;
            month.BackColor = Theme.Teal;
            month.ForeColor = Color.White;
            day.BackColor = weekday.BackColor = Theme.Mint;
            day.Font = new Font("Segoe UI", 80, FontStyle.Bold, GraphicsUnit.Pixel);
            groupBox1.Controls.AddRange(new Control[] { month, day, weekday });

            Theme.Field(dateTimePicker1, 26, 318, 338);
            dateTimePicker1.Format = DateTimePickerFormat.Short;
            EventHandler showDate = (s, e) =>
            {
                month.Text = dateTimePicker1.Value.ToString("MMMM yyyy");
                day.Text = dateTimePicker1.Value.ToString("dd");
                weekday.Text = dateTimePicker1.Value.ToString("dddd");
            };
            dateTimePicker1.Value = DateTime.Today;
            dateTimePicker1.ValueChanged += showDate;
            showDate(this, EventArgs.Empty);
            richTextBox1.Clear();
            richTextBox1.Font = Theme.Body;
            richTextBox1.ForeColor = Theme.Navy;
            richTextBox1.SetBounds(24, 45, 488, 300);
            Label hint = new Label();
            Theme.LabelStyle(hint, "Notes stay here until you sign out.", 24, 355, 480);
            groupBox2.Controls.Add(hint);
        }

        public void FocusNotes() { richTextBox1.Focus(); }
        private void tabPage1_Click(object sender, EventArgs e) { }
        private void Student_Load(object sender, EventArgs e) { }
    }
}
