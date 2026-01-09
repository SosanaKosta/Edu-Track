using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using MySql.Data.MySqlClient;
using MySqlX.XDevAPI;
using Org.BouncyCastle.Asn1.X500;

namespace School_System
{
    public partial class RegisterLecturerOrSecretary : Form
    {
        MySqlConnection mySql = new MySqlConnection();
        String SQLserver = "localhost";
        String SQLusername = "root";
        String SQLpassword = "root";
        String SQLdatabase = "schoolsystem";
        public RegisterLecturerOrSecretary()
        {
            InitializeComponent();
            mySql.ConnectionString = "server=" + SQLserver + ";user id=" + SQLusername + ";password=" + SQLpassword + ";database=" + SQLdatabase + ";";

        }

        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void curriculumForThisSemesterToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
            PlaniMesimor planiMesimor = new PlaniMesimor();
            planiMesimor.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            
                string rb = "";
                if (radioButton1.Checked)
                {
                    rb = "Secretary";
                }
                else if (radioButton2.Checked)
                {
                    rb = "Lecturer";
                }
                else
                {
                    MessageBox.Show("Please choose a role for the new user");
                    return;
                }

                string name = textBox1.Text;
                if (string.IsNullOrWhiteSpace(name))
                {
                    MessageBox.Show("Please fill with your username");
                }

                string password = textBox2.Text;
                string pattern = @"^(?=.*[A-Z]).{8,}$";
                if (!Regex.IsMatch(password, pattern))
                {
                    MessageBox.Show("Password must be at least 8 characters long and contain at least one uppercase letter.");
                    return;
                }
            String hashedPs = BCrypt.Net.BCrypt.EnhancedHashPassword(password);

                if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(password) || string.IsNullOrWhiteSpace(textBox3.Text)|| string.IsNullOrWhiteSpace(textBox4.Text)
                    || string.IsNullOrWhiteSpace(textBox5.Text) || string.IsNullOrWhiteSpace(textBox6.Text))
                {
                    MessageBox.Show("All fields required");
                }

                string mail = textBox3.Text;
                string pattern2 = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";

                if (!Regex.IsMatch(mail, pattern2))
                {
                    MessageBox.Show("Email format is invalid.");
                }

                if (textBox2.Text == textBox6.Text) 
                {
                    try
                    {
                    mySql.Open();

                    MySqlCommand sqlCommand = new MySqlCommand("registerLecturerorSecretary", mySql);
                    {
                        sqlCommand.CommandType = CommandType.StoredProcedure;

                        sqlCommand.Parameters.AddWithValue("@usernames", textBox1.Text);
                        sqlCommand.Parameters.AddWithValue("@ID", textBox5.Text);
                        sqlCommand.Parameters.AddWithValue("@passwordUsers", hashedPs);                         
                        sqlCommand.Parameters.AddWithValue("@roleUsers", rb);
                        sqlCommand.Parameters.AddWithValue("@emailForUser", textBox3.Text);
                        sqlCommand.Parameters.AddWithValue("@departamentsUser", textBox4.Text);

                        sqlCommand.ExecuteNonQuery();

                    }


                    mySql.Close();
                    MessageBox.Show("User registerred successfully");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error " + ex);
                    mySql.Close();
                }
            }else
            {
                MessageBox.Show("Please write the same password");
            }
                    
        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                string rb = "";
                if (radioButton1.Checked)
                {
                    rb = "Secretary";
                }
                else if (radioButton2.Checked)
                {
                    rb = "Lecturer";
                }

                string password = textBox2.Text;
                string pattern = @"^(?=.*[A-Z]).{8,}$";
                if (!string.IsNullOrWhiteSpace(password))
                {
                    if (!Regex.IsMatch(password, pattern))
                    {
                        MessageBox.Show("Password must be at least 8 characters long and contain at least one uppercase letter.");
                        return;
                    }
                }

                string mail = textBox3.Text;
                string pattern2 = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
                if (!string.IsNullOrWhiteSpace(mail))
                {
                    if (!Regex.IsMatch(mail, pattern2))
                    {
                        MessageBox.Show("Email format is invalid.");
                    }
                }

                if (string.IsNullOrWhiteSpace(textBox5.Text))
                {
                    MessageBox.Show("ID field is mandatory");
                }
                mySql.Open();

                MySqlCommand sqlCommand = new MySqlCommand("UpdateRegisterLecturerOrSecretary", mySql);
                {
                    sqlCommand.CommandType = CommandType.StoredProcedure;

                    sqlCommand.Parameters.Clear();

                    sqlCommand.Parameters.AddWithValue("@usernames", textBox1.Text);
                    sqlCommand.Parameters.AddWithValue("@ID", textBox5.Text);
                    sqlCommand.Parameters.AddWithValue("@passwordUsers", textBox2.Text);
                    sqlCommand.Parameters.AddWithValue("@roleUsers", rb);
                    sqlCommand.Parameters.AddWithValue("@emailForUser", textBox3.Text);
                    sqlCommand.Parameters.AddWithValue("@departamentsUser", textBox4.Text);

                    sqlCommand.ExecuteNonQuery();

                }


                mySql.Close();
                MessageBox.Show("User updated successfully");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error " + ex);
                mySql.Close();
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(textBox5.Text))
                {
                    MessageBox.Show("ID field is mandatory");
                }

                mySql.Open();

                // Use a stored procedure to handle deletion directly
                MySqlCommand deleteCommand = new MySqlCommand("DeleteRegisterLecturerorSecretary", mySql);
                deleteCommand.CommandType = CommandType.StoredProcedure;

                deleteCommand.Parameters.AddWithValue("@ID", textBox5.Text);


                // Execute the stored procedure
                deleteCommand.ExecuteNonQuery();

                mySql.Close();
                MessageBox.Show("User with id " + textBox5.Text + " deleted successfully");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error " + ex);

                mySql.Close();
            }
        }

        private void exitToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            this.Hide();
            Form1 form1 = new Form1();
            form1.Show();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            textBox2.PasswordChar = '\0';
        }

        private void button5_Click(object sender, EventArgs e)
        {
            textBox6.PasswordChar = '\0';
        }
    }
}
