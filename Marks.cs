using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace Project1_CS_412
{
    public partial class Marks : Form
    {
        private TextBox[] scores, totals, percentages;
        private int[] marks = new int[5];
        private int obtained, total;
        private decimal percentage;

        public Marks()
        {
            InitializeComponent();
            Theme.Setup(this, "Marks", 1000, 560);
            Theme.Group(groupBox1, "Student information", 20, 20, 960, 84);
            Theme.Group(groupBox2, "Subject marks", 20, 120, 628, 324);
            Theme.Group(groupBox3, "Result", 666, 120, 314, 220);
            Theme.Group(groupBox4, "Grading scale", 666, 354, 314, 180);
            Theme.LabelStyle(lblname, "Student name", 20, 32, 112);
            txtname.MaxLength = 50;
            Theme.Field(txtname, 140, 34, 245);
            Theme.LabelStyle(lblclass, "Class", 413, 32, 65);
            Theme.Field(comboBox1, 478, 34, 155);
            Theme.LabelStyle(lblsamester, "Semester", 669, 32, 90);
            Theme.Field(comboBox2, 765, 34, 172);
            comboBox1.DropDownStyle = comboBox2.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox1.SelectedItem = "BSSE";
            comboBox2.SelectedItem = "4";

            scores = new[] { txtprogramming, txtmathematics, txtdatabase, txtenglish, txtpakstudies };
            totals = new[] { txttotalpro, txttotalmath, txttotaldb, txttotaleng, txttotalpakstudies };
            percentages = new[] { txtprogrammingpercentage, txtmathematicspercentage,
                txtdatabasepercentage, txtenglishpercentage, txtpakistanstudiespercentage };
            Label[] subjects = { label5, label6, label7, label8, label9 };
            Label[] headers = { label1, label2, label3, label4 };
            string[] columns = { "Subject", "Obtained", "Total", "Percentage" };
            for (int i = 0; i < 4; i++)
            {
                Theme.LabelStyle(headers[i], columns[i], 18 + i * 150, 34, 145);
                headers[i].Font = Theme.Bold;
                headers[i].ForeColor = Theme.Teal;
            }
            for (int i = 0; i < 5; i++)
            {
                int y = 80 + i * 46;
                Theme.LabelStyle(subjects[i], subjects[i].Text, 18, y, 148);
                Theme.Field(scores[i], 168, y, 124);
                Theme.Field(totals[i], 318, y, 124);
                Theme.Field(percentages[i], 468, y, 136);
                Theme.Output(percentages[i]);
                scores[i].TabIndex = i * 2;
                totals[i].TabIndex = i * 2 + 1;
            }

            Theme.LabelStyle(label10, "Total marks", 18, 30, 135);
            Theme.LabelStyle(label11, "Obtained marks", 18, 65, 135);
            Theme.LabelStyle(label12, "Percentage", 18, 100, 135);
            Theme.LabelStyle(label13, "Grade", 18, 135, 135);
            Theme.LabelStyle(label14, "Remarks", 18, 170, 135);
            Theme.Field(txttotalmarks, 160, 32, 132);
            Theme.Field(txtobtainedmarks, 160, 67, 132);
            Theme.Output(txttotalmarks);
            Theme.Output(txtobtainedmarks);
            Theme.LabelStyle(lblpercentage, "-", 160, 100, 132);
            Theme.LabelStyle(lblgrade, "-", 160, 135, 132);
            Theme.LabelStyle(lblremarks, "-", 160, 170, 132);
            lblgrade.Font = lblremarks.Font = Theme.Bold;

            Label[] ranges = { label23, label22, label21, label20, label19 };
            Label[] grades = { label24, label25, label18, label17, label16 };
            string[] scale = { "90% and above", "80% to <90%", "70% to <80%", "60% to <70%", "Below 60%" };
            for (int i = 0; i < 5; i++)
            {
                Theme.LabelStyle(ranges[i], scale[i], 18, 24 + 29 * i, 175);
                Theme.LabelStyle(grades[i], grades[i].Text, 230, 24 + 29 * i, 56);
                ranges[i].Height = grades[i].Height = 28;
                grades[i].Font = Theme.Bold;
                grades[i].ForeColor = Theme.Teal;
            }

            Theme.ButtonStyle(btncalculate, "Calculate & save", 20, 472, 206, Theme.Teal);
            btncalculate.UseMnemonic = false;
            Theme.ButtonStyle(btnUpdate, "Update", 238, 472, 132, Theme.Navy);
            Theme.ButtonStyle(btnclear, "Clear", 382, 472, 126, Theme.Navy);
            Theme.ButtonStyle(btnDelete, "Delete", 520, 472, 128, Theme.Red);
        }

        private bool HasStudent()
        {
            if (txtname.Text.Trim() != "" && comboBox1.SelectedIndex >= 0 && comboBox2.SelectedIndex >= 0)
                return true;
            MessageBox.Show("Enter a student name and select a class and semester.");
            return false;
        }

        private void ClearResult()
        {
            txtobtainedmarks.Clear();
            txttotalmarks.Clear();
            lblpercentage.Text = lblgrade.Text = lblremarks.Text = "-";
            foreach (TextBox box in percentages) box.Clear();
        }

        private bool Calculate()
        {
            ClearResult();
            if (!HasStudent()) return false;
            total = obtained = 0;
            int[] maximum = new int[5];
            for (int i = 0; i < 5; i++)
            {
                if (!int.TryParse(totals[i].Text, out maximum[i]) ||
                    maximum[i] <= 0 || maximum[i] > 1000000)
                {
                    MessageBox.Show("Enter a whole number from 1 to 1,000,000 for each subject total.");
                    totals[i].Focus();
                    return false;
                }
                if (!int.TryParse(scores[i].Text, out marks[i]) || marks[i] < 0 || marks[i] > maximum[i])
                {
                    MessageBox.Show("Enter whole marks between 0 and the subject total.");
                    scores[i].Focus();
                    return false;
                }
                obtained += marks[i];
                total += maximum[i];
            }

            for (int i = 0; i < 5; i++)
                percentages[i].Text = (marks[i] * 100m / maximum[i]).ToString("F2") + "%";

            percentage = obtained * 100m / total;
            txtobtainedmarks.Text = obtained.ToString("0.##");
            txttotalmarks.Text = total.ToString("0.##");
            lblpercentage.Text = percentage.ToString("F2") + "%";
            if (percentage >= 90) lblgrade.Text = "A+";
            else if (percentage >= 80) lblgrade.Text = "A";
            else if (percentage >= 70) lblgrade.Text = "B";
            else if (percentage >= 60) lblgrade.Text = "C";
            else lblgrade.Text = "F";
            lblremarks.Text = percentage >= 60 ? "Passed" : "Failed";
            lblremarks.ForeColor = percentage >= 60 ? Theme.Teal : Theme.Red;
            return true;
        }

        private void AddStudent(SqlCommand cmd)
        {
            cmd.Parameters.AddWithValue("@name", txtname.Text.Trim());
            cmd.Parameters.AddWithValue("@class", comboBox1.Text);
            cmd.Parameters.AddWithValue("@semester", comboBox2.Text);
        }

        private void AddMarks(SqlCommand cmd)
        {
            cmd.Parameters.AddWithValue("@pro", marks[0]);
            cmd.Parameters.AddWithValue("@math", marks[1]);
            cmd.Parameters.AddWithValue("@db", marks[2]);
            cmd.Parameters.AddWithValue("@eng", marks[3]);
            cmd.Parameters.AddWithValue("@pak", marks[4]);
            cmd.Parameters.AddWithValue("@obtained", obtained);
            cmd.Parameters.AddWithValue("@total", total);
            cmd.Parameters.AddWithValue("@percent", (double)percentage);
            cmd.Parameters.AddWithValue("@grade", lblgrade.Text);
            cmd.Parameters.AddWithValue("@remarks", lblremarks.Text);
        }

        // A name alone cannot identify a result. Refuse ambiguous matches.
        private void SaveResult(string action)
        {
            const string filter = " WHERE StudentName=@name AND [Class]=@class AND Semester=@semester";
            string sql;
            if (action == "Save")
                sql = @"INSERT INTO dbo.StudentResults (StudentName, [Class], Semester, Programming,
                    Mathematics, DatabaseSub, English, PakistanStudies, ObtainedMarks, TotalMarks,
                    Percentage, Grade, Remarks) VALUES (@name,@class,@semester,@pro,@math,@db,
                    @eng,@pak,@obtained,@total,@percent,@grade,@remarks)";
            else if (action == "Update")
                sql = @"UPDATE dbo.StudentResults SET Programming=@pro, Mathematics=@math,
                    DatabaseSub=@db, English=@eng, PakistanStudies=@pak, ObtainedMarks=@obtained,
                    TotalMarks=@total, Percentage=@percent, Grade=@grade, Remarks=@remarks" + filter;
            else if (action == "Delete")
                sql = "DELETE FROM dbo.StudentResults" + filter;
            else return;

            try
            {
                using (SqlConnection con = new SqlConnection(Program.ConnectionString))
                {
                    con.Open();
                    using (SqlTransaction transaction = con.BeginTransaction(IsolationLevel.Serializable))
                    using (SqlCommand check = new SqlCommand("SELECT COUNT(*) FROM dbo.StudentResults" + filter, con, transaction))
                    using (SqlCommand cmd = new SqlCommand(sql, con, transaction))
                    {
                        AddStudent(check);
                        int count = (int)check.ExecuteScalar();
                        if ((action == "Save" && count != 0) || (action != "Save" && count != 1))
                        {
                            transaction.Rollback();
                            if (count == 0) MessageBox.Show("No result matches this student, class and semester.");
                            else if (count > 1) MessageBox.Show("Multiple results match. No changes made.");
                            else MessageBox.Show("A result already exists. Use Update to change it.");
                            return;
                        }
                        AddStudent(cmd);
                        if (action != "Delete") AddMarks(cmd);
                        cmd.ExecuteNonQuery();
                        transaction.Commit();
                    }
                }
                MessageBox.Show(action + " successful.");
                if (action == "Delete") btnclear_Click(this, EventArgs.Empty);
            }
            catch (SqlException ex) { Program.DatabaseError(ex); }
        }

        private void btncalculate_Click(object sender, EventArgs e)
        {
            if (Calculate()) SaveResult("Save");
        }

        private bool Confirm(string action)
        {
            string message = action + " the result for " + txtname.Text.Trim() +
                " (" + comboBox1.Text + ", semester " + comboBox2.Text + ")?";
            return MessageBox.Show(message, action + " result", MessageBoxButtons.YesNo,
                MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes;
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (Calculate() && Confirm("Update")) SaveResult("Update");
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (HasStudent() && Confirm("Delete")) SaveResult("Delete");
        }

        private void btnclear_Click(object sender, EventArgs e)
        {
            ClearResult();
            txtname.Clear();
            foreach (TextBox box in scores) box.Clear();
            foreach (TextBox box in totals) box.Text = "100";
            txtname.Focus();
        }

        private void txttotaldb_TextChanged(object sender, EventArgs e) { }
        private void txtprogramming_TextChanged(object sender, EventArgs e) { }
        private void textBox10_TextChanged(object sender, EventArgs e) { }
    }
}
