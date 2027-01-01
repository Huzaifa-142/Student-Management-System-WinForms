using System;
using System.Drawing;
using System.Windows.Forms;

namespace Project1_CS_412
{
    public partial class MainForm : Form
    {
        private Student home;
        private FeeCalculatorForm fees;
        private Marks marks;

        public MainForm()
        {
            InitializeComponent();
            Theme.Setup(this, "Student Management System", 1030, 654);
            MinimumSize = new Size(800, 510);
            panel1.BackColor = Theme.Navy;
            panel1.Height = 66;
            panel2.BackColor = Theme.Paper;
            panel2.AutoScroll = true;
            tabControl1.Hide();

            Theme.ButtonStyle(button1, "Overview", 20, 13, 128, Theme.Teal);
            Theme.ButtonStyle(button2, "Fees", 154, 13, 94, Theme.Navy);
            Theme.ButtonStyle(button3, "Marks", 254, 13, 100, Theme.Navy);
            Theme.ButtonStyle(button4, "Notes", 360, 13, 96, Theme.Navy);
            Theme.ButtonStyle(button5, "Help", 462, 13, 88, Theme.Navy);
            Theme.ButtonStyle(button6, "About", 556, 13, 86, Theme.Navy);
            Theme.ButtonStyle(button7, "Sign out", panel1.Width - 124, 13, 104, Theme.Navy);
            button7.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            button4.Click += Notes_Click;
            button6.Click += About_Click;
            timer1.Stop();
            panel2.Resize += (s, e) =>
            {
                foreach (Control page in panel2.Controls)
                    if (page is Form && page.Visible)
                        page.Left = Math.Max(0, (panel2.ClientSize.Width - page.Width) / 2);
            };
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            home = new Student();
            fees = new FeeCalculatorForm();
            marks = new Marks();
            OpenForm(home, button1);
        }

        private void OpenForm(Form page, Button selected)
        {
            home.Hide();
            fees.Hide();
            marks.Hide();
            button1.BackColor = button2.BackColor = button3.BackColor = Theme.Navy;
            selected.BackColor = Theme.Teal;
            panel2.AutoScrollPosition = Point.Empty;
            if (!panel2.Controls.Contains(page))
            {
                page.TopLevel = false;
                page.StartPosition = FormStartPosition.Manual;
                page.FormBorderStyle = FormBorderStyle.None;
                panel2.Controls.Add(page);
            }
            page.Location = new Point(Math.Max(0, (panel2.ClientSize.Width - page.Width) / 2), 0);
            page.Show();
            page.BringToFront();
        }

        public void ShowOverview() { OpenForm(home, button1); }
        private void button1_Click(object sender, EventArgs e) { OpenForm(home, button1); }
        private void button2_Click(object sender, EventArgs e) { OpenForm(fees, button2); }
        private void button3_Click(object sender, EventArgs e) { OpenForm(marks, button3); }
        private void button7_Click(object sender, EventArgs e) { Close(); }

        private void Notes_Click(object sender, EventArgs e)
        {
            OpenForm(home, button1);
            home.FocusNotes();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Fees calculates a bill after discount and tax.\n" +
                "Marks saves a result for one student, class and semester.\n" +
                "Quick notes are cleared when you sign out.", "Help");
        }

        private void About_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Student Management System\nFees, results and quick notes", "About");
        }

        private void panel2_Paint(object sender, PaintEventArgs e) { }
        private void timer1_Tick_1(object sender, EventArgs e) { }
    }
}
