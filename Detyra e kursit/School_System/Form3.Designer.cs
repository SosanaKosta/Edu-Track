namespace School_System
{
    partial class RegisterLecturerOrSecretary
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
            label1 = new Label();
            label2 = new Label();
            contextMenuStrip1 = new ContextMenuStrip(components);
            menuStrip1 = new MenuStrip();
            registerNewUserToolStripMenuItem = new ToolStripMenuItem();
            exitToolStripMenuItem = new ToolStripMenuItem();
            curriculumForThisSemesterToolStripMenuItem = new ToolStripMenuItem();
            label3 = new Label();
            label4 = new Label();
            textBox1 = new TextBox();
            textBox3 = new TextBox();
            radioButton1 = new RadioButton();
            radioButton2 = new RadioButton();
            label5 = new Label();
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            textBox2 = new TextBox();
            label6 = new Label();
            textBox4 = new TextBox();
            label7 = new Label();
            textBox5 = new TextBox();
            button4 = new Button();
            label8 = new Label();
            textBox6 = new TextBox();
            button5 = new Button();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(0, 0);
            label1.Name = "label1";
            label1.Size = new Size(38, 15);
            label1.TabIndex = 0;
            label1.Text = "label1";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(85, 91);
            label2.Name = "label2";
            label2.Size = new Size(77, 19);
            label2.TabIndex = 1;
            label2.Text = "Username";
            // 
            // contextMenuStrip1
            // 
            contextMenuStrip1.Name = "contextMenuStrip1";
            contextMenuStrip1.Size = new Size(61, 4);
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { registerNewUserToolStripMenuItem, curriculumForThisSemesterToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(800, 24);
            menuStrip1.TabIndex = 3;
            menuStrip1.Text = "menuStrip1";
            menuStrip1.ItemClicked += menuStrip1_ItemClicked;
            // 
            // registerNewUserToolStripMenuItem
            // 
            registerNewUserToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { exitToolStripMenuItem });
            registerNewUserToolStripMenuItem.Name = "registerNewUserToolStripMenuItem";
            registerNewUserToolStripMenuItem.Size = new Size(114, 20);
            registerNewUserToolStripMenuItem.Text = "Register New User";
            // 
            // exitToolStripMenuItem
            // 
            exitToolStripMenuItem.Name = "exitToolStripMenuItem";
            exitToolStripMenuItem.Size = new Size(93, 22);
            exitToolStripMenuItem.Text = "Exit";
            exitToolStripMenuItem.Click += exitToolStripMenuItem_Click_1;
            // 
            // curriculumForThisSemesterToolStripMenuItem
            // 
            curriculumForThisSemesterToolStripMenuItem.Name = "curriculumForThisSemesterToolStripMenuItem";
            curriculumForThisSemesterToolStripMenuItem.Size = new Size(169, 20);
            curriculumForThisSemesterToolStripMenuItem.Text = "Curriculum for this semester";
            curriculumForThisSemesterToolStripMenuItem.Click += curriculumForThisSemesterToolStripMenuItem_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(85, 152);
            label3.Name = "label3";
            label3.Size = new Size(72, 19);
            label3.TabIndex = 4;
            label3.Text = "Password";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(85, 249);
            label4.Name = "label4";
            label4.Size = new Size(47, 19);
            label4.TabIndex = 5;
            label4.Text = "Email";
            // 
            // textBox1
            // 
            textBox1.ContextMenuStrip = contextMenuStrip1;
            textBox1.Location = new Point(224, 87);
            textBox1.Name = "textBox1";
            textBox1.PlaceholderText = "Name and Surname";
            textBox1.Size = new Size(294, 23);
            textBox1.TabIndex = 6;
            // 
            // textBox3
            // 
            textBox3.ContextMenuStrip = contextMenuStrip1;
            textBox3.Location = new Point(224, 249);
            textBox3.Name = "textBox3";
            textBox3.PlaceholderText = "email@domain.com";
            textBox3.Size = new Size(294, 23);
            textBox3.TabIndex = 8;
            // 
            // radioButton1
            // 
            radioButton1.AutoSize = true;
            radioButton1.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            radioButton1.Location = new Point(249, 286);
            radioButton1.Name = "radioButton1";
            radioButton1.Size = new Size(92, 23);
            radioButton1.TabIndex = 9;
            radioButton1.TabStop = true;
            radioButton1.Text = "Secretary";
            radioButton1.UseVisualStyleBackColor = true;
            // 
            // radioButton2
            // 
            radioButton2.AutoSize = true;
            radioButton2.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            radioButton2.Location = new Point(409, 286);
            radioButton2.Name = "radioButton2";
            radioButton2.Size = new Size(85, 23);
            radioButton2.TabIndex = 10;
            radioButton2.TabStop = true;
            radioButton2.Text = "Lecturer";
            radioButton2.UseVisualStyleBackColor = true;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(85, 286);
            label5.Name = "label5";
            label5.Size = new Size(41, 19);
            label5.TabIndex = 11;
            label5.Text = "Role";
            // 
            // button1
            // 
            button1.BackColor = Color.IndianRed;
            button1.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.ForeColor = Color.Black;
            button1.Location = new Point(224, 367);
            button1.Name = "button1";
            button1.Size = new Size(75, 37);
            button1.TabIndex = 12;
            button1.Text = "SAVE";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.BackColor = Color.IndianRed;
            button2.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button2.ForeColor = Color.Black;
            button2.Location = new Point(325, 367);
            button2.Name = "button2";
            button2.Size = new Size(83, 37);
            button2.TabIndex = 13;
            button2.Text = "UPDATE";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // button3
            // 
            button3.BackColor = Color.IndianRed;
            button3.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button3.ForeColor = Color.Black;
            button3.Location = new Point(430, 367);
            button3.Name = "button3";
            button3.Size = new Size(88, 37);
            button3.TabIndex = 14;
            button3.Text = "DELETE";
            button3.UseVisualStyleBackColor = false;
            button3.Click += button3_Click;
            // 
            // textBox2
            // 
            textBox2.ContextMenuStrip = contextMenuStrip1;
            textBox2.Location = new Point(224, 152);
            textBox2.Name = "textBox2";
            textBox2.PasswordChar = '*';
            textBox2.PlaceholderText = "Password";
            textBox2.Size = new Size(294, 23);
            textBox2.TabIndex = 15;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(85, 321);
            label6.Name = "label6";
            label6.Size = new Size(101, 19);
            label6.TabIndex = 16;
            label6.Text = "Departament ";
            // 
            // textBox4
            // 
            textBox4.ContextMenuStrip = contextMenuStrip1;
            textBox4.Location = new Point(224, 317);
            textBox4.Name = "textBox4";
            textBox4.PlaceholderText = "Departament Name";
            textBox4.Size = new Size(294, 23);
            textBox4.TabIndex = 17;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.Location = new Point(85, 46);
            label7.Name = "label7";
            label7.Size = new Size(27, 19);
            label7.TabIndex = 18;
            label7.Text = "ID";
            // 
            // textBox5
            // 
            textBox5.ContextMenuStrip = contextMenuStrip1;
            textBox5.Location = new Point(224, 46);
            textBox5.Name = "textBox5";
            textBox5.PlaceholderText = "ID";
            textBox5.Size = new Size(294, 23);
            textBox5.TabIndex = 19;
            // 
            // button4
            // 
            button4.BackColor = Color.Cornsilk;
            button4.Font = new Font("Times New Roman", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button4.ForeColor = Color.IndianRed;
            button4.Location = new Point(557, 152);
            button4.Name = "button4";
            button4.Size = new Size(75, 23);
            button4.TabIndex = 20;
            button4.Text = "VISIBLE";
            button4.UseVisualStyleBackColor = false;
            button4.Click += button4_Click;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.Location = new Point(85, 199);
            label8.Name = "label8";
            label8.Size = new Size(130, 19);
            label8.TabIndex = 21;
            label8.Text = "Confirm Password";
            // 
            // textBox6
            // 
            textBox6.ContextMenuStrip = contextMenuStrip1;
            textBox6.Location = new Point(224, 199);
            textBox6.Name = "textBox6";
            textBox6.PasswordChar = '*';
            textBox6.PlaceholderText = "Please write the same password";
            textBox6.Size = new Size(294, 23);
            textBox6.TabIndex = 22;
            // 
            // button5
            // 
            button5.BackColor = Color.Cornsilk;
            button5.Font = new Font("Times New Roman", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button5.ForeColor = Color.IndianRed;
            button5.Location = new Point(557, 199);
            button5.Name = "button5";
            button5.Size = new Size(75, 23);
            button5.TabIndex = 23;
            button5.Text = "VISIBLE";
            button5.UseVisualStyleBackColor = false;
            button5.Click += button5_Click;
            // 
            // RegisterLecturerOrSecretary
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.PapayaWhip;
            ClientSize = new Size(800, 450);
            Controls.Add(button5);
            Controls.Add(textBox6);
            Controls.Add(label8);
            Controls.Add(button4);
            Controls.Add(textBox5);
            Controls.Add(label7);
            Controls.Add(textBox4);
            Controls.Add(label6);
            Controls.Add(textBox2);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(label5);
            Controls.Add(radioButton2);
            Controls.Add(radioButton1);
            Controls.Add(textBox3);
            Controls.Add(textBox1);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(menuStrip1);
            Controls.Add(label2);
            Controls.Add(label1);
            ForeColor = Color.Brown;
            FormBorderStyle = FormBorderStyle.Fixed3D;
            MainMenuStrip = menuStrip1;
            Name = "RegisterLecturerOrSecretary";
            Text = "RegisterLecturerOrSecretary";
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private ContextMenuStrip contextMenuStrip1;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem registerNewUserToolStripMenuItem;
        private Label label3;
        private Label label4;
        private TextBox textBox1;
        private TextBox textBox3;
        private RadioButton radioButton1;
        private RadioButton radioButton2;
        private Label label5;
        private Button button1;
        private Button button2;
        private Button button3;
        private TextBox textBox2;
        private Label label6;
        private TextBox textBox4;
        private ToolStripMenuItem exitToolStripMenuItem;
        private ToolStripMenuItem curriculumForThisSemesterToolStripMenuItem;
        private Label label7;
        private TextBox textBox5;
        private Button button4;
        private Label label8;
        private TextBox textBox6;
        private Button button5;
    }
}