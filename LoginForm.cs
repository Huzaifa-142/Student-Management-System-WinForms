using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace Project1_CS_412
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
            Theme.Setup(this, "Student Management | Sign in", 450, 485);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            pictureBox1.Hide();
            pictureBox2.Hide();
            Theme.LabelStyle(label1, "Student Management", 0, 0, 450);
            label1.Height = 82;
            label1.TextAlign = ContentAlignment.MiddleCenter;
            label1.Font = Theme.Title;
            label1.BackColor = Theme.Navy;
            label1.ForeColor = Color.White;

            Theme.LabelStyle(lbl_name, "Username", 42, 105, 360);
            Theme.LabelStyle(lblpassword, "Password", 42, 183, 360);
            txtname.Multiline = txtpassword.Multiline = false;
            txtname.MaxLength = 20;
            txtpassword.MaxLength = 50;
            Theme.Field(txtname, 42, 138, 366);
            Theme.Field(txtpassword, 42, 216, 366);
            txtname.TabIndex = 0;
            txtpassword.TabIndex = 1;
            checkBox1.Text = "Show password";
            checkBox1.Font = Theme.Body;
            checkBox1.Location = new Point(42, 258);
            checkBox1.TabIndex = 2;
            Theme.ButtonStyle(btnlogin, "Sign in", 42, 305, 232, Theme.Teal);
            Theme.ButtonStyle(btncancel, "Exit", 286, 305, 122, Theme.Navy);
            btnlogin.TabIndex = 3;
            AcceptButton = btnlogin;
            linkLabel1.Text = "Create an account";
            linkLabel1.Font = Theme.Body;
            linkLabel1.LinkColor = Theme.Teal;
            linkLabel1.Location = new Point(40, 365);

            Button test = new Button();
            Theme.ButtonStyle(test, "Test connection", 42, 415, 366, Theme.Navy);
            test.Click += TestConnection;
            Controls.Add(test);
        }

        private void TestConnection(object sender, EventArgs e)
        {
            // Check the columns used by each screen without reading any rows.
            string sql = @"SELECT TOP 0 [Name], username, gender, email, pass, id FROM dbo.Users;
                           SELECT TOP 0 Id, StudentName, [Class], Semester, Programming, Mathematics,
                           DatabaseSub, English, PakistanStudies, ObtainedMarks, TotalMarks,
                           Percentage, Grade, Remarks FROM dbo.StudentResults;
                           SELECT TOP 0 FeeID, StudentName, Degree, Semester, FeeDate, TuitionFee,
                           LabFee, TotalAfterDiscount, TransportFee, OtherCharges, SubTotal,
                           DiscountPercent, DiscountAmount, TaxPercent, TaxAmount, GrandTotal, LibraryFee FROM dbo.StudentFees;";
            try
            {
                using (SqlConnection con = new SqlConnection(Program.ConnectionString))
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    con.Open();
                    cmd.ExecuteNonQuery();
                    string message = "Connected to " + con.DataSource + "\nDatabase: " + con.Database +
                        "\nUsers, StudentResults and StudentFees columns found.";

                    // Registration and result inserts rely on SQL Server to supply the key.
                    cmd.CommandText = @"SELECT COUNT(*) FROM sys.columns
                        WHERE ((object_id = OBJECT_ID('dbo.Users') AND name = 'id')
                            OR (object_id = OBJECT_ID('dbo.StudentResults') AND name = 'Id'))
                        AND (is_identity = 1 OR default_object_id <> 0)";
                    if ((int)cmd.ExecuteScalar() != 2)
                        message += "\nCheck ID settings before saving. Users.id and StudentResults.Id need automatic values.";
                    MessageBox.Show(message, "Connection check");
                }
            }
            catch (SqlException ex) { Program.DatabaseError(ex); }
        }

        private void btnlogin_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtname.Text) || string.IsNullOrWhiteSpace(txtpassword.Text))
            {
                MessageBox.Show("Enter your username and password.");
                return;
            }

            string sql = "SELECT COUNT(*) FROM dbo.Users WHERE username=@user AND pass=@pass";
            try
            {
                using (SqlConnection con = new SqlConnection(Program.ConnectionString))
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@user", txtname.Text.Trim());
                    cmd.Parameters.AddWithValue("@pass", txtpassword.Text);
                    con.Open();
                    if ((int)cmd.ExecuteScalar() == 0)
                    {
                        MessageBox.Show("Incorrect username or password.");
                        return;
                    }
                }
            }
            catch (SqlException ex)
            {
                Program.DatabaseError(ex);
                return;
            }

            txtpassword.Clear();
            checkBox1.Checked = false;
            Hide();
            using (MainForm dashboard = new MainForm())
                dashboard.ShowDialog();
            Show();
            txtpassword.Focus();
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            using (RegisterForm registration = new RegisterForm())
                registration.ShowDialog(this);
            txtname.Focus();
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            txtpassword.PasswordChar = checkBox1.Checked ? '\0' : '*';
        }

        private void btncancel_Click(object sender, EventArgs e) { Close(); }
        private void Form1_Load(object sender, EventArgs e) { ActiveControl = txtname; }
        private void label1_Click(object sender, EventArgs e) { }
        private void lbl_name_Click(object sender, EventArgs e) { txtname.Focus(); }
        private void lblpassword_Click(object sender, EventArgs e) { txtpassword.Focus(); }
        private void textBox1_TextChanged(object sender, EventArgs e) { }
    }
}
