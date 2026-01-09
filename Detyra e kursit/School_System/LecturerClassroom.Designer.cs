namespace School_System
{
    partial class LecturerClassroom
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
            createACLassroomToolStripMenuItem = new ToolStripMenuItem();
            exitToolStripMenuItem = new ToolStripMenuItem();
            takeToolStripMenuItem = new ToolStripMenuItem();
            raportsToolStripMenuItem = new ToolStripMenuItem();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            textBox1 = new TextBox();
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            textBox2 = new TextBox();
            textBox3 = new TextBox();
            textBox4 = new TextBox();
            radioButton1 = new RadioButton();
            radioButton2 = new RadioButton();
            radioButton3 = new RadioButton();
            radioButton4 = new RadioButton();
            radioButton5 = new RadioButton();
            label6 = new Label();
            textBox5 = new TextBox();
            dataGridView1 = new DataGridView();
            label7 = new Label();
            panel1 = new Panel();
            radioButton7 = new RadioButton();
            radioButton8 = new RadioButton();
            menuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { createACLassroomToolStripMenuItem, takeToolStripMenuItem, raportsToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(646, 24);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // createACLassroomToolStripMenuItem
            // 
            createACLassroomToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { exitToolStripMenuItem });
            createACLassroomToolStripMenuItem.Name = "createACLassroomToolStripMenuItem";
            createACLassroomToolStripMenuItem.Size = new Size(124, 20);
            createACLassroomToolStripMenuItem.Text = "Create a CLassroom";
            // 
            // exitToolStripMenuItem
            // 
            exitToolStripMenuItem.Name = "exitToolStripMenuItem";
            exitToolStripMenuItem.Size = new Size(93, 22);
            exitToolStripMenuItem.Text = "Exit";
            exitToolStripMenuItem.Click += exitToolStripMenuItem_Click;
            // 
            // takeToolStripMenuItem
            // 
            takeToolStripMenuItem.Name = "takeToolStripMenuItem";
            takeToolStripMenuItem.Size = new Size(101, 20);
            takeToolStripMenuItem.Text = "Attendance List";
            takeToolStripMenuItem.Click += takeToolStripMenuItem_Click;
            // 
            // raportsToolStripMenuItem
            // 
            raportsToolStripMenuItem.Name = "raportsToolStripMenuItem";
            raportsToolStripMenuItem.Size = new Size(59, 20);
            raportsToolStripMenuItem.Text = "Raports";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(0, 6);
            label1.Name = "label1";
            label1.Size = new Size(51, 19);
            label1.TabIndex = 1;
            label1.Text = "Group";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(46, 136);
            label2.Name = "label2";
            label2.Size = new Size(58, 19);
            label2.TabIndex = 2;
            label2.Text = "Subject";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(46, 177);
            label3.Name = "label3";
            label3.Size = new Size(166, 19);
            label3.TabIndex = 3;
            label3.Text = "Academic Year of Study";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(40, 269);
            label4.Name = "label4";
            label4.Size = new Size(172, 19);
            label4.TabIndex = 4;
            label4.Text = "Online Classroom Name";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(46, 50);
            label5.Name = "label5";
            label5.Size = new Size(89, 19);
            label5.TabIndex = 5;
            label5.Text = "Lecturer ID";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(288, 50);
            textBox1.Name = "textBox1";
            textBox1.PlaceholderText = "Please insert your ID";
            textBox1.Size = new Size(313, 26);
            textBox1.TabIndex = 6;
            // 
            // button1
            // 
            button1.BackColor = Color.MediumOrchid;
            button1.ForeColor = SystemColors.ActiveCaptionText;
            button1.Location = new Point(287, 339);
            button1.Name = "button1";
            button1.Size = new Size(71, 41);
            button1.TabIndex = 7;
            button1.Text = "SAVE";
            button1.TextImageRelation = TextImageRelation.ImageBeforeText;
            button1.UseMnemonic = false;
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.BackColor = Color.MediumOrchid;
            button2.ForeColor = SystemColors.ActiveCaptionText;
            button2.Location = new Point(388, 339);
            button2.Name = "button2";
            button2.Size = new Size(92, 41);
            button2.TabIndex = 8;
            button2.Text = "UPDATE";
            button2.TextImageRelation = TextImageRelation.ImageBeforeText;
            button2.UseMnemonic = false;
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // button3
            // 
            button3.BackColor = Color.MediumOrchid;
            button3.ForeColor = SystemColors.ActiveCaptionText;
            button3.Location = new Point(521, 339);
            button3.Name = "button3";
            button3.Size = new Size(79, 41);
            button3.TabIndex = 9;
            button3.Text = "DELETE";
            button3.TextImageRelation = TextImageRelation.ImageBeforeText;
            button3.UseMnemonic = false;
            button3.UseVisualStyleBackColor = false;
            button3.Click += button3_Click;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(288, 133);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(313, 26);
            textBox2.TabIndex = 10;
            // 
            // textBox3
            // 
            textBox3.Location = new Point(288, 174);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(313, 26);
            textBox3.TabIndex = 11;
            // 
            // textBox4
            // 
            textBox4.Location = new Point(288, 215);
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(313, 26);
            textBox4.TabIndex = 12;
            // 
            // radioButton1
            // 
            radioButton1.AutoSize = true;
            radioButton1.Location = new Point(242, 4);
            radioButton1.Name = "radioButton1";
            radioButton1.Size = new Size(38, 23);
            radioButton1.TabIndex = 13;
            radioButton1.Text = "A";
            radioButton1.UseVisualStyleBackColor = true;
            // 
            // radioButton2
            // 
            radioButton2.AutoSize = true;
            radioButton2.Location = new Point(310, 4);
            radioButton2.Name = "radioButton2";
            radioButton2.Size = new Size(38, 23);
            radioButton2.TabIndex = 14;
            radioButton2.TabStop = true;
            radioButton2.Text = "B";
            radioButton2.UseVisualStyleBackColor = true;
            // 
            // radioButton3
            // 
            radioButton3.AutoSize = true;
            radioButton3.Location = new Point(380, 4);
            radioButton3.Name = "radioButton3";
            radioButton3.Size = new Size(38, 23);
            radioButton3.TabIndex = 15;
            radioButton3.TabStop = true;
            radioButton3.Text = "C";
            radioButton3.UseVisualStyleBackColor = true;
            // 
            // radioButton4
            // 
            radioButton4.AutoSize = true;
            radioButton4.Location = new Point(456, 2);
            radioButton4.Name = "radioButton4";
            radioButton4.Size = new Size(39, 23);
            radioButton4.TabIndex = 16;
            radioButton4.TabStop = true;
            radioButton4.Text = "D";
            radioButton4.UseVisualStyleBackColor = true;
            // 
            // radioButton5
            // 
            radioButton5.AutoSize = true;
            radioButton5.Location = new Point(510, 4);
            radioButton5.Name = "radioButton5";
            radioButton5.Size = new Size(37, 23);
            radioButton5.TabIndex = 17;
            radioButton5.TabStop = true;
            radioButton5.Text = "E";
            radioButton5.UseVisualStyleBackColor = true;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(46, 222);
            label6.Name = "label6";
            label6.Size = new Size(101, 19);
            label6.TabIndex = 18;
            label6.Text = "Course Name";
            // 
            // textBox5
            // 
            textBox5.Location = new Point(287, 262);
            textBox5.Name = "textBox5";
            textBox5.Size = new Size(313, 26);
            textBox5.TabIndex = 19;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(40, 399);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(560, 150);
            dataGridView1.TabIndex = 20;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(46, 93);
            label7.Name = "label7";
            label7.Size = new Size(127, 19);
            label7.TabIndex = 21;
            label7.Text = "Type of Lecturing";
            // 
            // panel1
            // 
            panel1.Controls.Add(radioButton4);
            panel1.Controls.Add(radioButton3);
            panel1.Controls.Add(radioButton2);
            panel1.Controls.Add(radioButton1);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(radioButton5);
            panel1.Location = new Point(46, 294);
            panel1.Name = "panel1";
            panel1.Size = new Size(554, 30);
            panel1.TabIndex = 22;
            panel1.Visible = false;
            // 
            // radioButton7
            // 
            radioButton7.AutoSize = true;
            radioButton7.Location = new Point(496, 93);
            radioButton7.Name = "radioButton7";
            radioButton7.Size = new Size(82, 23);
            radioButton7.TabIndex = 23;
            radioButton7.Text = "Seminar";
            radioButton7.UseVisualStyleBackColor = true;
            radioButton7.CheckedChanged += radioButton7_CheckedChanged;
            // 
            // radioButton8
            // 
            radioButton8.AutoSize = true;
            radioButton8.Location = new Point(315, 93);
            radioButton8.Name = "radioButton8";
            radioButton8.Size = new Size(79, 23);
            radioButton8.TabIndex = 24;
            radioButton8.TabStop = true;
            radioButton8.Text = "Lecture";
            radioButton8.UseVisualStyleBackColor = true;
            // 
            // LecturerClassroom
            // 
            AutoScaleDimensions = new SizeF(9F, 19F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Thistle;
            ClientSize = new Size(646, 570);
            Controls.Add(radioButton8);
            Controls.Add(radioButton7);
            Controls.Add(panel1);
            Controls.Add(label7);
            Controls.Add(dataGridView1);
            Controls.Add(textBox5);
            Controls.Add(label6);
            Controls.Add(textBox4);
            Controls.Add(textBox3);
            Controls.Add(textBox2);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(textBox1);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(menuStrip1);
            Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            ForeColor = Color.Indigo;
            MainMenuStrip = menuStrip1;
            Margin = new Padding(4);
            Name = "LecturerClassroom";
            Text = "Lecturer Classroom";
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
        private ToolStripMenuItem createACLassroomToolStripMenuItem;
        private ToolStripMenuItem exitToolStripMenuItem;
        private ToolStripMenuItem takeToolStripMenuItem;
        private ToolStripMenuItem raportsToolStripMenuItem;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private TextBox textBox1;
        private Button button1;
        private Button button2;
        private Button button3;
        private TextBox textBox2;
        private TextBox textBox3;
        private TextBox textBox4;
        private RadioButton radioButton1;
        private RadioButton radioButton2;
        private RadioButton radioButton3;
        private RadioButton radioButton4;
        private RadioButton radioButton5;
        private Label label6;
        private TextBox textBox5;
        private DataGridView dataGridView1;
        private Label label7;
        private Panel panel1;
        private RadioButton radioButton7;
        private RadioButton radioButton8;
    }
}