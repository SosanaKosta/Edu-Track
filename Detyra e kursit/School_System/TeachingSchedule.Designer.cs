namespace School_System
{
    partial class TeachingSchedule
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
            menuStrip1 = new MenuStrip();
            teachingScheduleToolStripMenuItem = new ToolStripMenuItem();
            exitToolStripMenuItem = new ToolStripMenuItem();
            registerNewStudentToolStripMenuItem = new ToolStripMenuItem();
            verbalProccessGroupSubjectToolStripMenuItem = new ToolStripMenuItem();
            workRaportToolStripMenuItem = new ToolStripMenuItem();
            dataGridView1 = new DataGridView();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            textBox2 = new TextBox();
            textBox3 = new TextBox();
            textBox4 = new TextBox();
            textBox5 = new TextBox();
            textBox6 = new TextBox();
            label7 = new Label();
            label8 = new Label();
            textBox8 = new TextBox();
            radioButton1 = new RadioButton();
            radioButton2 = new RadioButton();
            radioButton3 = new RadioButton();
            radioButton4 = new RadioButton();
            radioButton5 = new RadioButton();
            radioButton6 = new RadioButton();
            radioButton7 = new RadioButton();
            radioButton8 = new RadioButton();
            radioButton9 = new RadioButton();
            radioButton10 = new RadioButton();
            panel1 = new Panel();
            menuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { teachingScheduleToolStripMenuItem, registerNewStudentToolStripMenuItem, verbalProccessGroupSubjectToolStripMenuItem, workRaportToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(800, 24);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // teachingScheduleToolStripMenuItem
            // 
            teachingScheduleToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { exitToolStripMenuItem });
            teachingScheduleToolStripMenuItem.Name = "teachingScheduleToolStripMenuItem";
            teachingScheduleToolStripMenuItem.Size = new Size(117, 20);
            teachingScheduleToolStripMenuItem.Text = "Teaching Schedule";
            // 
            // exitToolStripMenuItem
            // 
            exitToolStripMenuItem.Name = "exitToolStripMenuItem";
            exitToolStripMenuItem.Size = new Size(93, 22);
            exitToolStripMenuItem.Text = "Exit";
            exitToolStripMenuItem.Click += exitToolStripMenuItem_Click;
            // 
            // registerNewStudentToolStripMenuItem
            // 
            registerNewStudentToolStripMenuItem.Name = "registerNewStudentToolStripMenuItem";
            registerNewStudentToolStripMenuItem.Size = new Size(130, 20);
            registerNewStudentToolStripMenuItem.Text = "Register new Student";
            registerNewStudentToolStripMenuItem.Click += registerNewStudentToolStripMenuItem_Click;
            // 
            // verbalProccessGroupSubjectToolStripMenuItem
            // 
            verbalProccessGroupSubjectToolStripMenuItem.Name = "verbalProccessGroupSubjectToolStripMenuItem";
            verbalProccessGroupSubjectToolStripMenuItem.Size = new Size(180, 20);
            verbalProccessGroupSubjectToolStripMenuItem.Text = "Verbal Proccess Group-Subject";
            // 
            // workRaportToolStripMenuItem
            // 
            workRaportToolStripMenuItem.Name = "workRaportToolStripMenuItem";
            workRaportToolStripMenuItem.Size = new Size(85, 20);
            workRaportToolStripMenuItem.Text = "Work Raport";
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(41, 384);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(686, 150);
            dataGridView1.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(82, 59);
            label1.Name = "label1";
            label1.Size = new Size(95, 19);
            label1.TabIndex = 2;
            label1.Text = "Group Name";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(82, 98);
            label2.Name = "label2";
            label2.Size = new Size(89, 19);
            label2.TabIndex = 3;
            label2.Text = "Lecturer ID";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(82, 137);
            label3.Name = "label3";
            label3.Size = new Size(138, 19);
            label3.TabIndex = 4;
            label3.Text = "Classroom Number";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(82, 213);
            label4.Name = "label4";
            label4.Size = new Size(80, 19);
            label4.TabIndex = 5;
            label4.Text = "Start Time";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(82, 251);
            label5.Name = "label5";
            label5.Size = new Size(73, 19);
            label5.TabIndex = 6;
            label5.Text = "End Time";
            label5.Click += label5_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(82, 172);
            label6.Name = "label6";
            label6.Size = new Size(102, 19);
            label6.TabIndex = 7;
            label6.Text = "Subject Name";
            // 
            // button1
            // 
            button1.BackColor = Color.CornflowerBlue;
            button1.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.ForeColor = Color.Black;
            button1.Location = new Point(254, 346);
            button1.Name = "button1";
            button1.Size = new Size(69, 32);
            button1.TabIndex = 9;
            button1.Text = "SAVE";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.BackColor = Color.CornflowerBlue;
            button2.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button2.ForeColor = Color.Black;
            button2.Location = new Point(362, 346);
            button2.Name = "button2";
            button2.Size = new Size(92, 32);
            button2.TabIndex = 10;
            button2.Text = "UPDATE";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click_1;
            // 
            // button3
            // 
            button3.BackColor = Color.CornflowerBlue;
            button3.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button3.ForeColor = Color.Black;
            button3.Location = new Point(489, 346);
            button3.Name = "button3";
            button3.Size = new Size(91, 32);
            button3.TabIndex = 11;
            button3.Text = "DELETE";
            button3.UseVisualStyleBackColor = false;
            button3.Click += button3_Click;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(254, 137);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(326, 23);
            textBox2.TabIndex = 12;
            // 
            // textBox3
            // 
            textBox3.Location = new Point(254, 98);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(326, 23);
            textBox3.TabIndex = 13;
            // 
            // textBox4
            // 
            textBox4.Location = new Point(254, 172);
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(326, 23);
            textBox4.TabIndex = 14;
            // 
            // textBox5
            // 
            textBox5.Location = new Point(254, 213);
            textBox5.Name = "textBox5";
            textBox5.Size = new Size(326, 23);
            textBox5.TabIndex = 15;
            // 
            // textBox6
            // 
            textBox6.Location = new Point(254, 251);
            textBox6.Name = "textBox6";
            textBox6.Size = new Size(326, 23);
            textBox6.TabIndex = 16;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.Location = new Point(82, 288);
            label7.Name = "label7";
            label7.Size = new Size(166, 19);
            label7.TabIndex = 17;
            label7.Text = "Academic Year of Study";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.Location = new Point(82, 322);
            label8.Name = "label8";
            label8.Size = new Size(108, 19);
            label8.TabIndex = 19;
            label8.Text = "Courses Name";
            // 
            // textBox8
            // 
            textBox8.Location = new Point(254, 317);
            textBox8.Name = "textBox8";
            textBox8.Size = new Size(326, 23);
            textBox8.TabIndex = 20;
            // 
            // radioButton1
            // 
            radioButton1.AutoSize = true;
            radioButton1.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            radioButton1.Location = new Point(271, 57);
            radioButton1.Name = "radioButton1";
            radioButton1.Size = new Size(38, 23);
            radioButton1.TabIndex = 21;
            radioButton1.TabStop = true;
            radioButton1.Text = "A";
            radioButton1.UseVisualStyleBackColor = true;
            // 
            // radioButton2
            // 
            radioButton2.AutoSize = true;
            radioButton2.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            radioButton2.Location = new Point(406, 57);
            radioButton2.Name = "radioButton2";
            radioButton2.Size = new Size(38, 23);
            radioButton2.TabIndex = 22;
            radioButton2.TabStop = true;
            radioButton2.Text = "C";
            radioButton2.UseVisualStyleBackColor = true;
            // 
            // radioButton3
            // 
            radioButton3.AutoSize = true;
            radioButton3.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            radioButton3.Location = new Point(474, 57);
            radioButton3.Name = "radioButton3";
            radioButton3.Size = new Size(39, 23);
            radioButton3.TabIndex = 23;
            radioButton3.TabStop = true;
            radioButton3.Text = "D";
            radioButton3.UseVisualStyleBackColor = true;
            // 
            // radioButton4
            // 
            radioButton4.AutoSize = true;
            radioButton4.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            radioButton4.Location = new Point(543, 59);
            radioButton4.Name = "radioButton4";
            radioButton4.Size = new Size(37, 23);
            radioButton4.TabIndex = 24;
            radioButton4.TabStop = true;
            radioButton4.Text = "E";
            radioButton4.UseVisualStyleBackColor = true;
            // 
            // radioButton5
            // 
            radioButton5.AutoSize = true;
            radioButton5.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            radioButton5.Location = new Point(333, 57);
            radioButton5.Name = "radioButton5";
            radioButton5.Size = new Size(38, 23);
            radioButton5.TabIndex = 25;
            radioButton5.TabStop = true;
            radioButton5.Text = "B";
            radioButton5.UseVisualStyleBackColor = true;
            // 
            // radioButton6
            // 
            radioButton6.AutoSize = true;
            radioButton6.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            radioButton6.Location = new Point(20, 5);
            radioButton6.Name = "radioButton6";
            radioButton6.Size = new Size(35, 23);
            radioButton6.TabIndex = 26;
            radioButton6.TabStop = true;
            radioButton6.Text = "1";
            radioButton6.UseVisualStyleBackColor = true;
            // 
            // radioButton7
            // 
            radioButton7.AutoSize = true;
            radioButton7.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            radioButton7.Location = new Point(82, 5);
            radioButton7.Name = "radioButton7";
            radioButton7.Size = new Size(35, 23);
            radioButton7.TabIndex = 27;
            radioButton7.TabStop = true;
            radioButton7.Text = "2";
            radioButton7.UseVisualStyleBackColor = true;
            // 
            // radioButton8
            // 
            radioButton8.AutoSize = true;
            radioButton8.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            radioButton8.Location = new Point(155, 5);
            radioButton8.Name = "radioButton8";
            radioButton8.Size = new Size(35, 23);
            radioButton8.TabIndex = 28;
            radioButton8.TabStop = true;
            radioButton8.Text = "3";
            radioButton8.UseVisualStyleBackColor = true;
            // 
            // radioButton9
            // 
            radioButton9.AutoSize = true;
            radioButton9.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            radioButton9.Location = new Point(223, 3);
            radioButton9.Name = "radioButton9";
            radioButton9.Size = new Size(35, 23);
            radioButton9.TabIndex = 29;
            radioButton9.TabStop = true;
            radioButton9.Text = "4";
            radioButton9.UseVisualStyleBackColor = true;
            // 
            // radioButton10
            // 
            radioButton10.AutoSize = true;
            radioButton10.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            radioButton10.Location = new Point(292, 5);
            radioButton10.Name = "radioButton10";
            radioButton10.Size = new Size(35, 23);
            radioButton10.TabIndex = 30;
            radioButton10.TabStop = true;
            radioButton10.Text = "5";
            radioButton10.UseVisualStyleBackColor = true;
            // 
            // panel1
            // 
            panel1.Controls.Add(radioButton10);
            panel1.Controls.Add(radioButton9);
            panel1.Controls.Add(radioButton8);
            panel1.Controls.Add(radioButton7);
            panel1.Controls.Add(radioButton6);
            panel1.Location = new Point(251, 283);
            panel1.Name = "panel1";
            panel1.Size = new Size(334, 30);
            panel1.TabIndex = 31;
            // 
            // TeachingSchedule
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.PowderBlue;
            ClientSize = new Size(800, 557);
            Controls.Add(panel1);
            Controls.Add(radioButton5);
            Controls.Add(radioButton4);
            Controls.Add(radioButton3);
            Controls.Add(radioButton2);
            Controls.Add(radioButton1);
            Controls.Add(textBox8);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(textBox6);
            Controls.Add(textBox5);
            Controls.Add(textBox4);
            Controls.Add(textBox3);
            Controls.Add(textBox2);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(dataGridView1);
            Controls.Add(menuStrip1);
            ForeColor = Color.MediumBlue;
            MainMenuStrip = menuStrip1;
            Name = "TeachingSchedule";
            Text = "Teaching Schedule";
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem teachingScheduleToolStripMenuItem;
        private ToolStripMenuItem exitToolStripMenuItem;
        private ToolStripMenuItem registerNewStudentToolStripMenuItem;
        private ToolStripMenuItem verbalProccessGroupSubjectToolStripMenuItem;
        private ToolStripMenuItem workRaportToolStripMenuItem;
        private DataGridView dataGridView1;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Button button1;
        private Button button2;
        private Button button3;
        private TextBox textBox2;
        private TextBox textBox3;
        private TextBox textBox4;
        private TextBox textBox5;
        private TextBox textBox6;
        private Label label7;
        private Label label8;
        private TextBox textBox8;
        private RadioButton radioButton1;
        private RadioButton radioButton2;
        private RadioButton radioButton3;
        private RadioButton radioButton4;
        private RadioButton radioButton5;
        private RadioButton radioButton6;
        private RadioButton radioButton7;
        private RadioButton radioButton8;
        private RadioButton radioButton9;
        private RadioButton radioButton10;
        private Panel panel1;
    }
}