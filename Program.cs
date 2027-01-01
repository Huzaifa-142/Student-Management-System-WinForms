using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace Project1_CS_412
{
    internal static class Program
    {
        public const string ConnectionString =
            @"Data Source=Huzaifa\SQLEXPRESS;Initial Catalog=STUDENTMANAGEMENTSYSTEM;Integrated Security=True;Connect Timeout=6";

        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new LoginForm());
        }

        public static void DatabaseError(SqlException ex)
        {
            string message = "Check that SQL Server (SQLEXPRESS) is running and that you can open STUDENTMANAGEMENTSYSTEM.";
            if (ex.Number == 515)
                message = "A required value is missing. Check that the table ID is generated automatically.";
            if (ex.Number == 207 || ex.Number == 208)
                message = "A table or column is missing. Check the database structure in SQL Server.";
            if (ex.Number == 2601 || ex.Number == 2627)
                message = "This record already exists.";
            if (ex.Number == 2628 || ex.Number == 8152)
                message = "One of the values is too long for the database.";
            MessageBox.Show(message + "\nSQL error " + ex.Number, "Student Management",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    internal static class Theme
    {
        public static readonly Color Navy = Color.FromArgb(22, 43, 70);
        public static readonly Color Teal = Color.FromArgb(0, 112, 103);
        public static readonly Color Paper = Color.FromArgb(241, 245, 249);
        public static readonly Color Mint = Color.FromArgb(222, 245, 239);
        public static readonly Color Red = Color.FromArgb(173, 51, 62);
        public static readonly Font Body = new Font("Segoe UI", 15, GraphicsUnit.Pixel);
        public static readonly Font Bold = new Font("Segoe UI", 15, FontStyle.Bold, GraphicsUnit.Pixel);
        public static readonly Font Title = new Font("Segoe UI", 23, FontStyle.Bold, GraphicsUnit.Pixel);

        public static void Setup(Form form, string title, int width, int height)
        {
            form.AutoScaleMode = AutoScaleMode.None;
            form.Font = Body;
            form.BackgroundImage = null;
            form.BackColor = Paper;
            form.ForeColor = Navy;
            form.Text = title;
            form.StartPosition = FormStartPosition.CenterScreen;
            form.ClientSize = new Size(width, height);
        }

        public static void ButtonStyle(Button button, string text, int x, int y, int width, Color color)
        {
            button.Image = null;
            button.Text = text;
            button.Font = Bold;
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.BackColor = color;
            button.ForeColor = Color.White;
            button.UseVisualStyleBackColor = false;
            button.Cursor = Cursors.Hand;
            button.SetBounds(x, y, width, 40);
        }

        public static void Group(GroupBox box, string text, int x, int y, int width, int height)
        {
            box.Text = text;
            box.BackColor = Color.White;
            box.ForeColor = Teal;
            box.Font = Bold;
            box.SetBounds(x, y, width, height);
        }

        public static void LabelStyle(Label label, string text, int x, int y, int width)
        {
            label.AutoSize = false;
            label.BorderStyle = BorderStyle.None;
            label.Font = Body;
            label.Text = text;
            label.ForeColor = Navy;
            label.BackColor = Color.Transparent;
            label.TextAlign = ContentAlignment.MiddleLeft;
            label.SetBounds(x, y, width, 30);
        }

        public static void Field(Control field, int x, int y, int width)
        {
            field.Font = Body;
            field.ForeColor = Navy;
            field.BackColor = Color.White;
            field.SetBounds(x, y, width, 28);
        }

        public static void Output(TextBox box)
        {
            box.Enabled = true;
            box.ReadOnly = true;
            box.TabStop = false;
            box.BackColor = Mint;
            box.ForeColor = Teal;
            box.TextAlign = HorizontalAlignment.Right;
        }
    }
}
