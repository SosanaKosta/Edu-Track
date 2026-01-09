using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace School_System
{
    public partial class ChangePassword : Form
    {
        MySqlConnection sqlConnection = new MySqlConnection();

        String SQLserver = "localhost";
        String SQLusername = "root";
        String SQLpassword = "root";
        String SQLdatabase = "schoolsystem";

        public ChangePassword()
        {
            InitializeComponent();
            sqlConnection.ConnectionString = "server=" + SQLserver + ";user id=" + SQLusername + ";password=" + SQLpassword + ";database=" + SQLdatabase + ";";
        }

        private void ChangePassword_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string username = textBox3.Text;
            if (string.IsNullOrWhiteSpace(textBox3.Text))
            {
                MessageBox.Show("Please fill with your username");
            }
            string pas1 = textBox2.Text;

            if (pas1.Length < 8)
            {
                MessageBox.Show("Password must be at least 8 characters long.");
                return;
            }

            // 2) Check for at least one uppercase letter
            bool hasUppercase = pas1.Any(char.IsUpper);
            if (!hasUppercase)
            {
                MessageBox.Show("Password must contain at least one uppercase letter.");
                return;
            }
            String hashedPs = BCrypt.Net.BCrypt.EnhancedHashPassword(pas1);

            if (textBox2.Text == textBox1.Text)
            {

                try
                {
                    sqlConnection.Open();
                    MySqlCommand command = new MySqlCommand("ConfirmChangePassword", sqlConnection);
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("usernameUser", username);
                    command.Parameters.AddWithValue("passNew", hashedPs);

                    command.ExecuteNonQuery();
                    MessageBox.Show("Password changed succesfully");
                    sqlConnection.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error " + ex);
                    sqlConnection.Close();
                }
            }
            else
            {
                MessageBox.Show("Please write the same password");
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            textBox2.PasswordChar = '\0';
        }

        private void button3_Click(object sender, EventArgs e)
        {
            textBox3.PasswordChar = '\0';
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form1 form = new Form1();   
            form.Show();
        }
    }
}
