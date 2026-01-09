namespace School_System
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            AdminRadioButton = new RadioButton();
            StudentRadioButton = new RadioButton();
            PetagogRadioButton = new RadioButton();
            NameTextBox1 = new TextBox();
            passwordTextBox = new TextBox();
            label1 = new Label();
            textBox2 = new TextBox();
            panel1 = new Panel();
            radioButton1 = new RadioButton();
            label2 = new Label();
            button1 = new Button();
            panel2 = new Panel();
            button3 = new Button();
            button2 = new Button();
            SecretaryRadioButton1 = new RadioButton();
            textBox4 = new TextBox();
            label3 = new Label();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // AdminRadioButton
            // 
            AdminRadioButton.AutoSize = true;
            AdminRadioButton.BackColor = Color.Transparent;
            AdminRadioButton.Font = new Font("Javanese Text", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            AdminRadioButton.ForeColor = Color.Black;
            AdminRadioButton.Location = new Point(29, 89);
            AdminRadioButton.Name = "AdminRadioButton";
            AdminRadioButton.Size = new Size(111, 33);
            AdminRadioButton.TabIndex = 0;
            AdminRadioButton.TabStop = true;
            AdminRadioButton.Text = "Administrator";
            AdminRadioButton.TextImageRelation = TextImageRelation.TextAboveImage;
            AdminRadioButton.UseVisualStyleBackColor = false;
            AdminRadioButton.CheckedChanged += AdminRadioButton_CheckedChanged;
            // 
            // StudentRadioButton
            // 
            StudentRadioButton.AutoSize = true;
            StudentRadioButton.BackColor = Color.Transparent;
            StudentRadioButton.Font = new Font("Javanese Text", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            StudentRadioButton.ForeColor = Color.Black;
            StudentRadioButton.Location = new Point(148, 89);
            StudentRadioButton.Name = "StudentRadioButton";
            StudentRadioButton.Size = new Size(75, 33);
            StudentRadioButton.TabIndex = 1;
            StudentRadioButton.TabStop = true;
            StudentRadioButton.Text = "Student";
            StudentRadioButton.UseVisualStyleBackColor = false;
            StudentRadioButton.CheckedChanged += StudentRadioButton_CheckedChanged;
            // 
            // PetagogRadioButton
            // 
            PetagogRadioButton.AutoSize = true;
            PetagogRadioButton.BackColor = Color.Transparent;
            PetagogRadioButton.Font = new Font("Javanese Text", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            PetagogRadioButton.Location = new Point(243, 89);
            PetagogRadioButton.Name = "PetagogRadioButton";
            PetagogRadioButton.Size = new Size(79, 33);
            PetagogRadioButton.TabIndex = 2;
            PetagogRadioButton.TabStop = true;
            PetagogRadioButton.Text = "Lecturer";
            PetagogRadioButton.UseVisualStyleBackColor = false;
            PetagogRadioButton.CheckedChanged += PetagogRadioButton_CheckedChanged;
            // 
            // NameTextBox1
            // 
            NameTextBox1.Font = new Font("MingLiU_HKSCS-ExtB", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            NameTextBox1.Location = new Point(16, 50);
            NameTextBox1.Name = "NameTextBox1";
            NameTextBox1.PlaceholderText = "Name Surname";
            NameTextBox1.Size = new Size(105, 27);
            NameTextBox1.TabIndex = 4;
            NameTextBox1.TextChanged += NameTextBox1_TextChanged;
            // 
            // passwordTextBox
            // 
            passwordTextBox.AcceptsTab = true;
            passwordTextBox.Font = new Font("MingLiU_HKSCS-ExtB", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            passwordTextBox.HideSelection = false;
            passwordTextBox.Location = new Point(166, 52);
            passwordTextBox.Name = "passwordTextBox";
            passwordTextBox.PlaceholderText = "The Password";
            passwordTextBox.ScrollBars = ScrollBars.Both;
            passwordTextBox.Size = new Size(105, 27);
            passwordTextBox.TabIndex = 6;
            passwordTextBox.TextChanged += passwordTextBox_TextChanged;
            // 
            // label1
            // 
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Javanese Text", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(29, 271);
            label1.Name = "label1";
            label1.Size = new Size(271, 36);
            label1.TabIndex = 7;
            label1.Text = "Have you forgotten your password ?";
            label1.Click += label1_Click_1;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(16, 69);
            textBox2.Name = "textBox2";
            textBox2.PlaceholderText = "RFID";
            textBox2.ScrollBars = ScrollBars.Both;
            textBox2.Size = new Size(105, 23);
            textBox2.TabIndex = 8;
            // 
            // panel1
            // 
            panel1.Controls.Add(radioButton1);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(textBox2);
            panel1.Location = new Point(65, 142);
            panel1.Name = "panel1";
            panel1.Size = new Size(318, 104);
            panel1.TabIndex = 9;
            panel1.Visible = false;
            // 
            // radioButton1
            // 
            radioButton1.AutoSize = true;
            radioButton1.Font = new Font("MingLiU_HKSCS-ExtB", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            radioButton1.Location = new Point(178, 72);
            radioButton1.Name = "radioButton1";
            radioButton1.Size = new Size(121, 20);
            radioButton1.TabIndex = 11;
            radioButton1.TabStop = true;
            radioButton1.Text = "Scan QR Code";
            radioButton1.UseVisualStyleBackColor = true;
            radioButton1.CheckedChanged += radioButton1_CheckedChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.ForeColor = Color.Black;
            label2.Location = new Point(45, 38);
            label2.Name = "label2";
            label2.Size = new Size(226, 15);
            label2.TabIndex = 10;
            label2.Text = "Fill the way that you wold want to sign in ";
            // 
            // button1
            // 
            button1.BackColor = Color.PaleGoldenrod;
            button1.Font = new Font("Tahoma", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button1.ForeColor = Color.DodgerBlue;
            button1.Location = new Point(360, 44);
            button1.Name = "button1";
            button1.Size = new Size(88, 33);
            button1.TabIndex = 11;
            button1.Text = "LOG IN";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // panel2
            // 
            panel2.BackColor = Color.White;
            panel2.Controls.Add(button3);
            panel2.Controls.Add(button2);
            panel2.Controls.Add(SecretaryRadioButton1);
            panel2.Controls.Add(textBox4);
            panel2.Controls.Add(label3);
            panel2.Controls.Add(button1);
            panel2.Controls.Add(panel1);
            panel2.Controls.Add(label1);
            panel2.Controls.Add(passwordTextBox);
            panel2.Controls.Add(NameTextBox1);
            panel2.Controls.Add(PetagogRadioButton);
            panel2.Controls.Add(StudentRadioButton);
            panel2.Controls.Add(AdminRadioButton);
            panel2.Location = new Point(141, 45);
            panel2.Name = "panel2";
            panel2.Size = new Size(467, 341);
            panel2.TabIndex = 12;
            // 
            // button3
            // 
            button3.BackColor = Color.PaleGoldenrod;
            button3.Font = new Font("Tahoma", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button3.ForeColor = Color.DodgerBlue;
            button3.Location = new Point(360, 274);
            button3.Name = "button3";
            button3.Size = new Size(88, 33);
            button3.TabIndex = 16;
            button3.Text = "SEND";
            button3.UseVisualStyleBackColor = false;
            button3.Click += button3_Click;
            // 
            // button2
            // 
            button2.Image = (Image)resources.GetObject("button2.Image");
            button2.Location = new Point(277, 53);
            button2.Name = "button2";
            button2.Size = new Size(33, 24);
            button2.TabIndex = 15;
            button2.Text = "Visible";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // SecretaryRadioButton1
            // 
            SecretaryRadioButton1.AutoSize = true;
            SecretaryRadioButton1.BackColor = Color.Transparent;
            SecretaryRadioButton1.Font = new Font("Javanese Text", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            SecretaryRadioButton1.ForeColor = Color.Black;
            SecretaryRadioButton1.Location = new Point(341, 89);
            SecretaryRadioButton1.Name = "SecretaryRadioButton1";
            SecretaryRadioButton1.Size = new Size(83, 33);
            SecretaryRadioButton1.TabIndex = 14;
            SecretaryRadioButton1.TabStop = true;
            SecretaryRadioButton1.Text = "Secretary";
            SecretaryRadioButton1.TextImageRelation = TextImageRelation.TextAboveImage;
            SecretaryRadioButton1.UseVisualStyleBackColor = false;
            SecretaryRadioButton1.CheckedChanged += SecretaryRadioButton1_CheckedChanged;
            // 
            // textBox4
            // 
            textBox4.Font = new Font("MingLiU_HKSCS-ExtB", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBox4.Location = new Point(65, 305);
            textBox4.Name = "textBox4";
            textBox4.PlaceholderText = "Email";
            textBox4.ScrollBars = ScrollBars.Both;
            textBox4.Size = new Size(206, 27);
            textBox4.TabIndex = 13;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Transparent;
            label3.Font = new Font("Segoe Print", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.Navy;
            label3.Location = new Point(166, 0);
            label3.Name = "label3";
            label3.Size = new Size(144, 36);
            label3.TabIndex = 12;
            label3.Text = "WELCOME !";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(731, 437);
            Controls.Add(panel2);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private RadioButton AdminRadioButton;
        private RadioButton StudentRadioButton;
        private RadioButton PetagogRadioButton;
        private TextBox NameTextBox1;
        private TextBox passwordTextBox;
        private Label label1;
        private TextBox textBox2;
        private Panel panel1;
        private Label label2;
        private Button button1;
        private Panel panel2;
        private Label label3;
        protected internal TextBox textBox4;
        private RadioButton SecretaryRadioButton1;
        private Button button2;
        private Button button3;
        private RadioButton radioButton1;
    }
}
