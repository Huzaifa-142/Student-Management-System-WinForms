namespace Project1_CS_412
{
    partial class FeeCalculatorForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FeeCalculatorForm));
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.dt = new System.Windows.Forms.DateTimePicker();
            this.comboBox2 = new System.Windows.Forms.ComboBox();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.txtname = new System.Windows.Forms.TextBox();
            this.lbldate = new System.Windows.Forms.Label();
            this.lblsamester = new System.Windows.Forms.Label();
            this.lblclass = new System.Windows.Forms.Label();
            this.lblname = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.txtother = new System.Windows.Forms.TextBox();
            this.txttransport = new System.Windows.Forms.TextBox();
            this.txtlibrary = new System.Windows.Forms.TextBox();
            this.txtlab = new System.Windows.Forms.TextBox();
            this.txttuition = new System.Windows.Forms.TextBox();
            this.lblother = new System.Windows.Forms.Label();
            this.lbltransport = new System.Windows.Forms.Label();
            this.lbllibrary = new System.Windows.Forms.Label();
            this.lbllabfee = new System.Windows.Forms.Label();
            this.lbltuition = new System.Windows.Forms.Label();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.button3 = new System.Windows.Forms.Button();
            this.btnclear = new System.Windows.Forms.Button();
            this.btncalculate = new System.Windows.Forms.Button();
            this.txttaxamount = new System.Windows.Forms.TextBox();
            this.txtdiscountamount = new System.Windows.Forms.TextBox();
            this.txtgrandtotal = new System.Windows.Forms.TextBox();
            this.txttax = new System.Windows.Forms.TextBox();
            this.txtdiscount = new System.Windows.Forms.TextBox();
            this.lblgrandtotal = new System.Windows.Forms.Label();
            this.txttotalafterdiscount = new System.Windows.Forms.TextBox();
            this.txtsubtotal = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.lbldiscountamount = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.lblafterdiscount = new System.Windows.Forms.Label();
            this.lbldiscount = new System.Windows.Forms.Label();
            this.lblsubtotal = new System.Windows.Forms.Label();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.dt);
            this.groupBox1.Controls.Add(this.comboBox2);
            this.groupBox1.Controls.Add(this.comboBox1);
            this.groupBox1.Controls.Add(this.txtname);
            this.groupBox1.Controls.Add(this.lbldate);
            this.groupBox1.Controls.Add(this.lblsamester);
            this.groupBox1.Controls.Add(this.lblclass);
            this.groupBox1.Controls.Add(this.lblname);
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.ForeColor = System.Drawing.Color.Blue;
            this.groupBox1.Location = new System.Drawing.Point(15, 13);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(4);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(4);
            this.groupBox1.Size = new System.Drawing.Size(466, 292);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Student Information";
            // 
            // dt
            // 
            this.dt.Location = new System.Drawing.Point(263, 226);
            this.dt.Margin = new System.Windows.Forms.Padding(4);
            this.dt.Name = "dt";
            this.dt.Size = new System.Drawing.Size(182, 26);
            this.dt.TabIndex = 7;
            // 
            // comboBox2
            // 
            this.comboBox2.FormattingEnabled = true;
            this.comboBox2.Items.AddRange(new object[] {
            "1",
            "2",
            "3",
            "4",
            "5",
            "6",
            "7",
            "8"});
            this.comboBox2.Location = new System.Drawing.Point(263, 164);
            this.comboBox2.Margin = new System.Windows.Forms.Padding(4);
            this.comboBox2.Name = "comboBox2";
            this.comboBox2.Size = new System.Drawing.Size(182, 28);
            this.comboBox2.TabIndex = 6;
            this.comboBox2.Text = "select semester";
            // 
            // comboBox1
            // 
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Items.AddRange(new object[] {
            "BSCS",
            "BSSE",
            "BSIT",
            "BSDS",
            "BSAI",
            "BSBI"});
            this.comboBox1.Location = new System.Drawing.Point(263, 102);
            this.comboBox1.Margin = new System.Windows.Forms.Padding(4);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(182, 28);
            this.comboBox1.TabIndex = 5;
            this.comboBox1.Text = "select degree";
            // 
            // txtname
            // 
            this.txtname.Location = new System.Drawing.Point(263, 44);
            this.txtname.Margin = new System.Windows.Forms.Padding(4);
            this.txtname.Name = "txtname";
            this.txtname.Size = new System.Drawing.Size(182, 26);
            this.txtname.TabIndex = 4;
            // 
            // lbldate
            // 
            this.lbldate.AutoSize = true;
            this.lbldate.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.lbldate.Location = new System.Drawing.Point(101, 226);
            this.lbldate.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbldate.Name = "lbldate";
            this.lbldate.Size = new System.Drawing.Size(61, 20);
            this.lbldate.TabIndex = 3;
            this.lbldate.Text = "Date :";
            // 
            // lblsamester
            // 
            this.lblsamester.AutoSize = true;
            this.lblsamester.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.lblsamester.Location = new System.Drawing.Point(93, 164);
            this.lblsamester.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblsamester.Name = "lblsamester";
            this.lblsamester.Size = new System.Drawing.Size(101, 20);
            this.lblsamester.TabIndex = 2;
            this.lblsamester.Text = "Semester :";
            // 
            // lblclass
            // 
            this.lblclass.AutoSize = true;
            this.lblclass.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.lblclass.Location = new System.Drawing.Point(93, 110);
            this.lblclass.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblclass.Name = "lblclass";
            this.lblclass.Size = new System.Drawing.Size(69, 20);
            this.lblclass.TabIndex = 1;
            this.lblclass.Text = "Class :";
            // 
            // lblname
            // 
            this.lblname.AutoSize = true;
            this.lblname.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.lblname.Location = new System.Drawing.Point(93, 50);
            this.lblname.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblname.Name = "lblname";
            this.lblname.Size = new System.Drawing.Size(139, 20);
            this.lblname.TabIndex = 0;
            this.lblname.Text = "Student Name :";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.txtother);
            this.groupBox2.Controls.Add(this.txttransport);
            this.groupBox2.Controls.Add(this.txtlibrary);
            this.groupBox2.Controls.Add(this.txtlab);
            this.groupBox2.Controls.Add(this.txttuition);
            this.groupBox2.Controls.Add(this.lblother);
            this.groupBox2.Controls.Add(this.lbltransport);
            this.groupBox2.Controls.Add(this.lbllibrary);
            this.groupBox2.Controls.Add(this.lbllabfee);
            this.groupBox2.Controls.Add(this.lbltuition);
            this.groupBox2.ForeColor = System.Drawing.Color.Blue;
            this.groupBox2.Location = new System.Drawing.Point(15, 313);
            this.groupBox2.Margin = new System.Windows.Forms.Padding(4);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Padding = new System.Windows.Forms.Padding(4);
            this.groupBox2.Size = new System.Drawing.Size(466, 304);
            this.groupBox2.TabIndex = 1;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Fee Details";
            // 
            // txtother
            // 
            this.txtother.Location = new System.Drawing.Point(263, 263);
            this.txtother.Margin = new System.Windows.Forms.Padding(4);
            this.txtother.Name = "txtother";
            this.txtother.Size = new System.Drawing.Size(182, 26);
            this.txtother.TabIndex = 12;
            // 
            // txttransport
            // 
            this.txttransport.Location = new System.Drawing.Point(263, 200);
            this.txttransport.Margin = new System.Windows.Forms.Padding(4);
            this.txttransport.Name = "txttransport";
            this.txttransport.Size = new System.Drawing.Size(182, 26);
            this.txttransport.TabIndex = 11;
            // 
            // txtlibrary
            // 
            this.txtlibrary.Location = new System.Drawing.Point(263, 146);
            this.txtlibrary.Margin = new System.Windows.Forms.Padding(4);
            this.txtlibrary.Name = "txtlibrary";
            this.txtlibrary.Size = new System.Drawing.Size(182, 26);
            this.txtlibrary.TabIndex = 10;
            // 
            // txtlab
            // 
            this.txtlab.Location = new System.Drawing.Point(263, 97);
            this.txtlab.Margin = new System.Windows.Forms.Padding(4);
            this.txtlab.Name = "txtlab";
            this.txtlab.Size = new System.Drawing.Size(182, 26);
            this.txtlab.TabIndex = 9;
            // 
            // txttuition
            // 
            this.txttuition.Location = new System.Drawing.Point(263, 49);
            this.txttuition.Margin = new System.Windows.Forms.Padding(4);
            this.txttuition.Name = "txttuition";
            this.txttuition.Size = new System.Drawing.Size(182, 26);
            this.txttuition.TabIndex = 8;
            // 
            // lblother
            // 
            this.lblother.AutoSize = true;
            this.lblother.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.lblother.Location = new System.Drawing.Point(34, 268);
            this.lblother.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblother.Name = "lblother";
            this.lblother.Size = new System.Drawing.Size(144, 20);
            this.lblother.TabIndex = 8;
            this.lblother.Text = "Other Charges :";
            // 
            // lbltransport
            // 
            this.lbltransport.AutoSize = true;
            this.lbltransport.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.lbltransport.Location = new System.Drawing.Point(34, 205);
            this.lbltransport.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbltransport.Name = "lbltransport";
            this.lbltransport.Size = new System.Drawing.Size(139, 20);
            this.lbltransport.TabIndex = 7;
            this.lbltransport.Text = "Transport Fee :";
            // 
            // lbllibrary
            // 
            this.lbllibrary.AutoSize = true;
            this.lbllibrary.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.lbllibrary.Location = new System.Drawing.Point(34, 151);
            this.lbllibrary.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbllibrary.Name = "lbllibrary";
            this.lbllibrary.Size = new System.Drawing.Size(117, 20);
            this.lbllibrary.TabIndex = 6;
            this.lbllibrary.Text = "Library Fee :";
            // 
            // lbllabfee
            // 
            this.lbllabfee.AutoSize = true;
            this.lbllabfee.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.lbllabfee.Location = new System.Drawing.Point(34, 97);
            this.lbllabfee.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbllabfee.Name = "lbllabfee";
            this.lbllabfee.Size = new System.Drawing.Size(95, 20);
            this.lbllabfee.TabIndex = 5;
            this.lbllabfee.Text = " Lab Fee :";
            // 
            // lbltuition
            // 
            this.lbltuition.AutoSize = true;
            this.lbltuition.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.lbltuition.Location = new System.Drawing.Point(34, 49);
            this.lbltuition.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbltuition.Name = "lbltuition";
            this.lbltuition.Size = new System.Drawing.Size(115, 20);
            this.lbltuition.TabIndex = 4;
            this.lbltuition.Text = "Tuition Fee :";
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.button3);
            this.groupBox3.Controls.Add(this.btnclear);
            this.groupBox3.Controls.Add(this.btncalculate);
            this.groupBox3.Controls.Add(this.txttaxamount);
            this.groupBox3.Controls.Add(this.txtdiscountamount);
            this.groupBox3.Controls.Add(this.txtgrandtotal);
            this.groupBox3.Controls.Add(this.txttax);
            this.groupBox3.Controls.Add(this.txtdiscount);
            this.groupBox3.Controls.Add(this.lblgrandtotal);
            this.groupBox3.Controls.Add(this.txttotalafterdiscount);
            this.groupBox3.Controls.Add(this.txtsubtotal);
            this.groupBox3.Controls.Add(this.label6);
            this.groupBox3.Controls.Add(this.lbldiscountamount);
            this.groupBox3.Controls.Add(this.label4);
            this.groupBox3.Controls.Add(this.lblafterdiscount);
            this.groupBox3.Controls.Add(this.lbldiscount);
            this.groupBox3.Controls.Add(this.lblsubtotal);
            this.groupBox3.ForeColor = System.Drawing.Color.Blue;
            this.groupBox3.Location = new System.Drawing.Point(501, 13);
            this.groupBox3.Margin = new System.Windows.Forms.Padding(4);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Padding = new System.Windows.Forms.Padding(4);
            this.groupBox3.Size = new System.Drawing.Size(582, 617);
            this.groupBox3.TabIndex = 1;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Calculation";
            // 
            // button3
            // 
            this.button3.ForeColor = System.Drawing.Color.Brown;
            this.button3.Image = ((System.Drawing.Image)(resources.GetObject("button3.Image")));
            this.button3.Location = new System.Drawing.Point(230, 500);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(139, 53);
            this.button3.TabIndex = 20;
            this.button3.Text = "Close";
            this.button3.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.button3.UseVisualStyleBackColor = true;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // btnclear
            // 
            this.btnclear.ForeColor = System.Drawing.Color.Brown;
            this.btnclear.Image = ((System.Drawing.Image)(resources.GetObject("btnclear.Image")));
            this.btnclear.Location = new System.Drawing.Point(96, 433);
            this.btnclear.Name = "btnclear";
            this.btnclear.Size = new System.Drawing.Size(200, 53);
            this.btnclear.TabIndex = 19;
            this.btnclear.Text = "Clear";
            this.btnclear.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnclear.UseVisualStyleBackColor = true;
            this.btnclear.Click += new System.EventHandler(this.button2_Click);
            // 
            // btncalculate
            // 
            this.btncalculate.ForeColor = System.Drawing.Color.Brown;
            this.btncalculate.Image = ((System.Drawing.Image)(resources.GetObject("btncalculate.Image")));
            this.btncalculate.Location = new System.Drawing.Point(312, 433);
            this.btncalculate.Name = "btncalculate";
            this.btncalculate.Size = new System.Drawing.Size(170, 53);
            this.btncalculate.TabIndex = 18;
            this.btncalculate.Text = "Calculate";
            this.btncalculate.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btncalculate.UseVisualStyleBackColor = true;
            this.btncalculate.Click += new System.EventHandler(this.btncalculate_Click);
            // 
            // txttaxamount
            // 
            this.txttaxamount.BackColor = System.Drawing.Color.LightGray;
            this.txttaxamount.Enabled = false;
            this.txttaxamount.ForeColor = System.Drawing.Color.GreenYellow;
            this.txttaxamount.Location = new System.Drawing.Point(260, 294);
            this.txttaxamount.Margin = new System.Windows.Forms.Padding(4);
            this.txttaxamount.Name = "txttaxamount";
            this.txttaxamount.Size = new System.Drawing.Size(119, 26);
            this.txttaxamount.TabIndex = 17;
            // 
            // txtdiscountamount
            // 
            this.txtdiscountamount.BackColor = System.Drawing.Color.LightGray;
            this.txtdiscountamount.Enabled = false;
            this.txtdiscountamount.ForeColor = System.Drawing.Color.GreenYellow;
            this.txtdiscountamount.Location = new System.Drawing.Point(260, 139);
            this.txtdiscountamount.Margin = new System.Windows.Forms.Padding(4);
            this.txtdiscountamount.Name = "txtdiscountamount";
            this.txtdiscountamount.Size = new System.Drawing.Size(119, 26);
            this.txtdiscountamount.TabIndex = 16;
            // 
            // txtgrandtotal
            // 
            this.txtgrandtotal.Location = new System.Drawing.Point(338, 391);
            this.txtgrandtotal.Margin = new System.Windows.Forms.Padding(4);
            this.txtgrandtotal.Name = "txtgrandtotal";
            this.txtgrandtotal.Size = new System.Drawing.Size(123, 26);
            this.txtgrandtotal.TabIndex = 15;
            // 
            // txttax
            // 
            this.txttax.Location = new System.Drawing.Point(260, 254);
            this.txttax.Margin = new System.Windows.Forms.Padding(4);
            this.txttax.Name = "txttax";
            this.txttax.Size = new System.Drawing.Size(123, 26);
            this.txttax.TabIndex = 14;
            // 
            // txtdiscount
            // 
            this.txtdiscount.Location = new System.Drawing.Point(260, 84);
            this.txtdiscount.Margin = new System.Windows.Forms.Padding(4);
            this.txtdiscount.Name = "txtdiscount";
            this.txtdiscount.Size = new System.Drawing.Size(123, 26);
            this.txtdiscount.TabIndex = 13;
            // 
            // lblgrandtotal
            // 
            this.lblgrandtotal.AutoSize = true;
            this.lblgrandtotal.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblgrandtotal.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.lblgrandtotal.Location = new System.Drawing.Point(8, 384);
            this.lblgrandtotal.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblgrandtotal.Name = "lblgrandtotal";
            this.lblgrandtotal.Size = new System.Drawing.Size(185, 31);
            this.lblgrandtotal.TabIndex = 12;
            this.lblgrandtotal.Text = "Grand Total :";
            // 
            // txttotalafterdiscount
            // 
            this.txttotalafterdiscount.BackColor = System.Drawing.Color.LightGray;
            this.txttotalafterdiscount.Enabled = false;
            this.txttotalafterdiscount.ForeColor = System.Drawing.Color.Black;
            this.txttotalafterdiscount.Location = new System.Drawing.Point(260, 186);
            this.txttotalafterdiscount.Margin = new System.Windows.Forms.Padding(4);
            this.txttotalafterdiscount.Name = "txttotalafterdiscount";
            this.txttotalafterdiscount.Size = new System.Drawing.Size(123, 26);
            this.txttotalafterdiscount.TabIndex = 11;
            // 
            // txtsubtotal
            // 
            this.txtsubtotal.BackColor = System.Drawing.Color.Gainsboro;
            this.txtsubtotal.Enabled = false;
            this.txtsubtotal.Location = new System.Drawing.Point(260, 39);
            this.txtsubtotal.Margin = new System.Windows.Forms.Padding(4);
            this.txtsubtotal.Name = "txtsubtotal";
            this.txtsubtotal.Size = new System.Drawing.Size(123, 26);
            this.txtsubtotal.TabIndex = 10;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.label6.Location = new System.Drawing.Point(25, 300);
            this.label6.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(120, 20);
            this.label6.TabIndex = 9;
            this.label6.Text = "Tax Amount :";
            this.label6.Click += new System.EventHandler(this.label6_Click);
            // 
            // lbldiscountamount
            // 
            this.lbldiscountamount.AutoSize = true;
            this.lbldiscountamount.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.lbldiscountamount.Location = new System.Drawing.Point(25, 145);
            this.lbldiscountamount.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbldiscountamount.Name = "lbldiscountamount";
            this.lbldiscountamount.Size = new System.Drawing.Size(165, 20);
            this.lbldiscountamount.TabIndex = 8;
            this.lbldiscountamount.Text = "Discount Amount :";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.label4.Location = new System.Drawing.Point(25, 260);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(81, 20);
            this.label4.TabIndex = 7;
            this.label4.Text = "Tax(%) :";
            // 
            // lblafterdiscount
            // 
            this.lblafterdiscount.AutoSize = true;
            this.lblafterdiscount.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.lblafterdiscount.Location = new System.Drawing.Point(25, 189);
            this.lblafterdiscount.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblafterdiscount.Name = "lblafterdiscount";
            this.lblafterdiscount.Size = new System.Drawing.Size(191, 20);
            this.lblafterdiscount.TabIndex = 6;
            this.lblafterdiscount.Text = "Total After Discount :";
            // 
            // lbldiscount
            // 
            this.lbldiscount.AutoSize = true;
            this.lbldiscount.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.lbldiscount.Location = new System.Drawing.Point(25, 90);
            this.lbldiscount.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbldiscount.Name = "lbldiscount";
            this.lbldiscount.Size = new System.Drawing.Size(120, 20);
            this.lbldiscount.TabIndex = 5;
            this.lbldiscount.Text = "Discount(%):";
            // 
            // lblsubtotal
            // 
            this.lblsubtotal.AutoSize = true;
            this.lblsubtotal.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.lblsubtotal.Location = new System.Drawing.Point(25, 44);
            this.lblsubtotal.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblsubtotal.Name = "lblsubtotal";
            this.lblsubtotal.Size = new System.Drawing.Size(101, 20);
            this.lblsubtotal.TabIndex = 4;
            this.lblsubtotal.Text = "Sub Total :";
            // 
            // FeeCalculatorForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(11F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1140, 659);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ForeColor = System.Drawing.Color.DarkBlue;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "FeeCalculatorForm";
            this.Text = "FeeCalculatorForm";
            this.Load += new System.EventHandler(this.FeeCalculatorForm_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.Label lbldate;
        private System.Windows.Forms.Label lblsamester;
        private System.Windows.Forms.Label lblclass;
        private System.Windows.Forms.Label lblname;
        private System.Windows.Forms.TextBox txtname;
        private System.Windows.Forms.ComboBox comboBox2;
        private System.Windows.Forms.ComboBox comboBox1;
        private System.Windows.Forms.DateTimePicker dt;
        private System.Windows.Forms.Label lblother;
        private System.Windows.Forms.Label lbltransport;
        private System.Windows.Forms.Label lbllibrary;
        private System.Windows.Forms.Label lbllabfee;
        private System.Windows.Forms.Label lbltuition;
        private System.Windows.Forms.TextBox txtother;
        private System.Windows.Forms.TextBox txttransport;
        private System.Windows.Forms.TextBox txtlibrary;
        private System.Windows.Forms.TextBox txtlab;
        private System.Windows.Forms.TextBox txttuition;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label lbldiscountamount;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label lblafterdiscount;
        private System.Windows.Forms.Label lbldiscount;
        private System.Windows.Forms.Label lblsubtotal;
        private System.Windows.Forms.TextBox txtsubtotal;
        private System.Windows.Forms.TextBox txtdiscount;
        private System.Windows.Forms.Label lblgrandtotal;
        private System.Windows.Forms.TextBox txttotalafterdiscount;
        private System.Windows.Forms.TextBox txttaxamount;
        private System.Windows.Forms.TextBox txtdiscountamount;
        private System.Windows.Forms.TextBox txtgrandtotal;
        private System.Windows.Forms.TextBox txttax;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button btnclear;
        private System.Windows.Forms.Button btncalculate;
    }
}