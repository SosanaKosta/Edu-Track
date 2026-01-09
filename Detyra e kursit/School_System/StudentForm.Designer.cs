using System.Data;

namespace School_System
{
    partial class StudentForm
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
            components = new System.ComponentModel.Container();
            panel1 = new Panel();
            pictureBox1 = new PictureBox();
            comboBox1 = new ComboBox();
            button2 = new Button();
            button1 = new Button();
            panel2 = new Panel();
            label10 = new Label();
            textBox10 = new TextBox();
            textBox9 = new TextBox();
            textBox8 = new TextBox();
            label9 = new Label();
            textBox7 = new TextBox();
            textBox6 = new TextBox();
            textBox5 = new TextBox();
            textBox4 = new TextBox();
            textBox3 = new TextBox();
            textBox2 = new TextBox();
            textBox1 = new TextBox();
            label8 = new Label();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            timer1 = new System.Windows.Forms.Timer(components);
            menuStrip1 = new MenuStrip();
            studentLogInFormToolStripMenuItem = new ToolStripMenuItem();
            exitToolStripMenuItem = new ToolStripMenuItem();
            attendanceRecordToolStripMenuItem = new ToolStripMenuItem();
            timer2 = new System.Windows.Forms.Timer(components);
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel2.SuspendLayout();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.LightBlue;
            panel1.Controls.Add(pictureBox1);
            panel1.Controls.Add(comboBox1);
            panel1.Controls.Add(button2);
            panel1.Controls.Add(button1);
            panel1.ForeColor = Color.PeachPuff;
            panel1.Location = new Point(0, 28);
            panel1.Margin = new Padding(4);
            panel1.Name = "panel1";
            panel1.Size = new Size(297, 687);
            panel1.TabIndex = 0;
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.Azure;
            pictureBox1.Location = new Point(26, 126);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(242, 173);
            pictureBox1.TabIndex = 4;
            pictureBox1.TabStop = false;
            // 
            // comboBox1
            // 
            comboBox1.AllowDrop = true;
            comboBox1.DropDownStyle = ComboBoxStyle.Simple;
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(26, 83);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(242, 27);
            comboBox1.TabIndex = 3;
            comboBox1.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // button2
            // 
            button2.BackColor = Color.Lavender;
            button2.ForeColor = SystemColors.ActiveCaptionText;
            button2.Location = new Point(68, 348);
            button2.Margin = new Padding(4);
            button2.Name = "button2";
            button2.Size = new Size(150, 29);
            button2.TabIndex = 2;
            button2.Text = "Open Camera";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // button1
            // 
            button1.BackColor = Color.Lavender;
            button1.ForeColor = SystemColors.ActiveCaptionText;
            button1.Location = new Point(68, 478);
            button1.Margin = new Padding(4);
            button1.Name = "button1";
            button1.Size = new Size(150, 29);
            button1.TabIndex = 1;
            button1.Text = "Scan QR Code";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // panel2
            // 
            panel2.Controls.Add(label10);
            panel2.Controls.Add(textBox10);
            panel2.Controls.Add(textBox9);
            panel2.Controls.Add(textBox8);
            panel2.Controls.Add(label9);
            panel2.Controls.Add(textBox7);
            panel2.Controls.Add(textBox6);
            panel2.Controls.Add(textBox5);
            panel2.Controls.Add(textBox4);
            panel2.Controls.Add(textBox3);
            panel2.Controls.Add(textBox2);
            panel2.Controls.Add(textBox1);
            panel2.Controls.Add(label8);
            panel2.Controls.Add(label7);
            panel2.Controls.Add(label6);
            panel2.Controls.Add(label5);
            panel2.Controls.Add(label4);
            panel2.Controls.Add(label3);
            panel2.Controls.Add(label2);
            panel2.Controls.Add(label1);
            panel2.Location = new Point(328, 54);
            panel2.Name = "panel2";
            panel2.Size = new Size(1273, 549);
            panel2.TabIndex = 1;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.ForeColor = SystemColors.ActiveCaptionText;
            label10.Location = new Point(50, 278);
            label10.Name = "label10";
            label10.Size = new Size(48, 19);
            label10.TabIndex = 20;
            label10.Text = "RFID";
            // 
            // textBox10
            // 
            textBox10.Location = new Point(205, 271);
            textBox10.Name = "textBox10";
            textBox10.ReadOnly = true;
            textBox10.Size = new Size(244, 26);
            textBox10.TabIndex = 19;
            // 
            // textBox9
            // 
            textBox9.Location = new Point(978, 271);
            textBox9.Multiline = true;
            textBox9.Name = "textBox9";
            textBox9.ReadOnly = true;
            textBox9.Size = new Size(244, 189);
            textBox9.TabIndex = 18;
            // 
            // textBox8
            // 
            textBox8.Location = new Point(978, 149);
            textBox8.Name = "textBox8";
            textBox8.ReadOnly = true;
            textBox8.Size = new Size(244, 26);
            textBox8.TabIndex = 17;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.ForeColor = SystemColors.ActiveCaptionText;
            label9.Location = new Point(733, 149);
            label9.Name = "label9";
            label9.Size = new Size(47, 19);
            label9.TabIndex = 16;
            label9.Text = "Email";
            // 
            // textBox7
            // 
            textBox7.Location = new Point(978, 199);
            textBox7.Name = "textBox7";
            textBox7.ReadOnly = true;
            textBox7.Size = new Size(244, 26);
            textBox7.TabIndex = 14;
            // 
            // textBox6
            // 
            textBox6.Location = new Point(978, 99);
            textBox6.Name = "textBox6";
            textBox6.ReadOnly = true;
            textBox6.Size = new Size(244, 26);
            textBox6.TabIndex = 13;
            // 
            // textBox5
            // 
            textBox5.Location = new Point(978, 28);
            textBox5.Name = "textBox5";
            textBox5.ReadOnly = true;
            textBox5.Size = new Size(244, 26);
            textBox5.TabIndex = 12;
            // 
            // textBox4
            // 
            textBox4.Location = new Point(205, 199);
            textBox4.Name = "textBox4";
            textBox4.ReadOnly = true;
            textBox4.Size = new Size(244, 26);
            textBox4.TabIndex = 11;
            // 
            // textBox3
            // 
            textBox3.Location = new Point(205, 149);
            textBox3.Name = "textBox3";
            textBox3.ReadOnly = true;
            textBox3.Size = new Size(244, 26);
            textBox3.TabIndex = 10;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(205, 92);
            textBox2.Name = "textBox2";
            textBox2.ReadOnly = true;
            textBox2.Size = new Size(244, 26);
            textBox2.TabIndex = 9;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(205, 28);
            textBox1.Name = "textBox1";
            textBox1.ReadOnly = true;
            textBox1.Size = new Size(244, 26);
            textBox1.TabIndex = 8;
            textBox1.TextChanged += textBox1_TextChanged;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.ForeColor = SystemColors.ActiveCaptionText;
            label8.Location = new Point(733, 278);
            label8.Name = "label8";
            label8.Size = new Size(201, 19);
            label8.TabIndex = 7;
            label8.Text = "Subjects to take for this year";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.ForeColor = SystemColors.ActiveCaptionText;
            label7.Location = new Point(733, 99);
            label7.Name = "label7";
            label7.Size = new Size(208, 19);
            label7.TabIndex = 6;
            label7.Text = "Expected End Date of Studies";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.ForeColor = SystemColors.ActiveCaptionText;
            label6.Location = new Point(733, 35);
            label6.Name = "label6";
            label6.Size = new Size(149, 19);
            label6.TabIndex = 5;
            label6.Text = "Start Date of Studies";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.ForeColor = SystemColors.ActiveCaptionText;
            label5.Location = new Point(733, 206);
            label5.Name = "label5";
            label5.Size = new Size(99, 19);
            label5.TabIndex = 4;
            label5.Text = "School Group";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.ForeColor = SystemColors.ActiveCaptionText;
            label4.Location = new Point(50, 206);
            label4.Name = "label4";
            label4.Size = new Size(107, 19);
            label4.TabIndex = 3;
            label4.Text = "Academic Year";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.ForeColor = SystemColors.ActiveCaptionText;
            label3.Location = new Point(50, 156);
            label3.Name = "label3";
            label3.Size = new Size(105, 19);
            label3.TabIndex = 2;
            label3.Text = "Field Of Study";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.ForeColor = SystemColors.ActiveCaptionText;
            label2.Location = new Point(50, 99);
            label2.Name = "label2";
            label2.Size = new Size(77, 19);
            label2.TabIndex = 1;
            label2.Text = "Username";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.ForeColor = SystemColors.ActiveCaptionText;
            label1.Location = new Point(50, 35);
            label1.Name = "label1";
            label1.Size = new Size(27, 19);
            label1.TabIndex = 0;
            label1.Text = "ID";
            // 
            // timer1
            // 
            timer1.Tick += timer1_Tick;
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { studentLogInFormToolStripMenuItem, attendanceRecordToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(1648, 24);
            menuStrip1.TabIndex = 2;
            menuStrip1.Text = "menuStrip1";
            // 
            // studentLogInFormToolStripMenuItem
            // 
            studentLogInFormToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { exitToolStripMenuItem });
            studentLogInFormToolStripMenuItem.Name = "studentLogInFormToolStripMenuItem";
            studentLogInFormToolStripMenuItem.Size = new Size(127, 20);
            studentLogInFormToolStripMenuItem.Text = "Student Log In Form";
            studentLogInFormToolStripMenuItem.Click += studentLogInFormToolStripMenuItem_Click;
            // 
            // exitToolStripMenuItem
            // 
            exitToolStripMenuItem.Name = "exitToolStripMenuItem";
            exitToolStripMenuItem.Size = new Size(180, 22);
            exitToolStripMenuItem.Text = "Exit";
            exitToolStripMenuItem.Click += exitToolStripMenuItem_Click;
            // 
            // attendanceRecordToolStripMenuItem
            // 
            attendanceRecordToolStripMenuItem.Name = "attendanceRecordToolStripMenuItem";
            attendanceRecordToolStripMenuItem.Size = new Size(120, 20);
            attendanceRecordToolStripMenuItem.Text = "Attendance Record";
            attendanceRecordToolStripMenuItem.Click += attendanceRecordToolStripMenuItem_Click;
            // 
            // StudentForm
            // 
            AutoScaleDimensions = new SizeF(9F, 19F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LavenderBlush;
            ClientSize = new Size(1648, 714);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Controls.Add(menuStrip1);
            Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            ForeColor = Color.MistyRose;
            MainMenuStrip = menuStrip1;
            Margin = new Padding(4);
            Name = "StudentForm";
            Text = "StudentForm";
            FormClosing += StudentForm_FormClosing;
            Load += StudentForm_Load;
            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private Button button2;
        private Button button1;
        private Panel panel2;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        private TextBox textBox1;
        private Label label8;
        private Label label7;
        private Label label6;
        private Label label5;
        private TextBox textBox7;
        private TextBox textBox6;
        private TextBox textBox5;
        private TextBox textBox4;
        private TextBox textBox3;
        private TextBox textBox2;
        private DataGridView dataGridView1;
        private ComboBox comboBox1;
        private PictureBox pictureBox1;
        private System.Windows.Forms.Timer timer1;
        private TextBox textBox8;
        private Label label9;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem studentLogInFormToolStripMenuItem;
        private ToolStripMenuItem exitToolStripMenuItem;
        private TextBox textBox9;
        private Label label10;
        private TextBox textBox10;
        private System.Windows.Forms.Timer timer2;
        private ToolStripMenuItem attendanceRecordToolStripMenuItem;
    }
}