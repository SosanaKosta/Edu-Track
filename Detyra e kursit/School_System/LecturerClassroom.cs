using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using MySqlX.XDevAPI;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace School_System
{
    public partial class LecturerClassroom : Form
    {
        MySqlConnection mySql = new MySqlConnection();

        String SQLserver = "localhost";
        String SQLusername = "root";
        String SQLpassword = "root";
        String SQLdatabase = "schoolsystem";
        public LecturerClassroom()
        {
            InitializeComponent();
            mySql.ConnectionString = "server=" + SQLserver + ";user id=" + SQLusername + ";password=" + SQLpassword + ";database=" + SQLdatabase + ";";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            String rb = " ";

            string type = " ";
            if (radioButton8.Checked)
            {
                type = "Lecture";
                rb = "all groups";
            }
            else if (radioButton7.Checked)
            {
                type = "Seminar";
                if (radioButton1.Checked)
                {
                    rb = "A";
                }
                else if (radioButton5.Checked)
                {
                    rb = "B";
                }
                else if (radioButton2.Checked)
                {
                    rb = "C";
                }
                else if (radioButton3.Checked)
                {
                    rb = "D";
                }
                else if (radioButton4.Checked)
                {
                    rb = "E";
                }
                else
                {
                    MessageBox.Show("Please choose a group ");
                    return;
                }
            }
            else
            {
                MessageBox.Show("Please choose the type of lecturing ");
                return;
            }

            try
            {
                mySql.Open();
                MySqlCommand sqlCommand = new MySqlCommand("SaveOnlineClassroom", mySql);
                sqlCommand.CommandType = CommandType.StoredProcedure;

                sqlCommand.Parameters.AddWithValue("groupName", rb);
                sqlCommand.Parameters.AddWithValue("LecturerID", int.Parse(textBox1.Text));
                sqlCommand.Parameters.AddWithValue("SubjectName", textBox2.Text);
                sqlCommand.Parameters.AddWithValue("typeOfLecturing", type);
                sqlCommand.Parameters.AddWithValue("academicYear", int.Parse(textBox4.Text));
                sqlCommand.Parameters.AddWithValue("classroomNames", textBox5.Text);
                sqlCommand.Parameters.AddWithValue("degree", textBox4.Text);
                sqlCommand.ExecuteNonQuery();

                MessageBox.Show("Classroom created Succesfully");

                MySqlCommand mySqlCom = new MySqlCommand("select* from onlineclassroom", mySql);
                MySqlDataAdapter my = new MySqlDataAdapter(mySqlCom);
                DataTable dt = new DataTable();
                my.Fill(dt);
                dataGridView1.DataSource = dt;


                mySql.Close();

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error " + ex);
                mySql.Close();
            }
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form1 frm = new Form1();
            frm.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string rb = " ";
            string type = " ";
            if (radioButton8.Checked)
            {
                type = "Lecture";
                rb = "all groups";
            }
            else if (radioButton7.Checked)
            {
                type = "Seminar";
                if (radioButton1.Checked)
                {
                    rb = "A";
                }
                else if (radioButton5.Checked)
                {
                    rb = "B";
                }
                else if (radioButton2.Checked)
                {
                    rb = "C";
                }
                else if (radioButton3.Checked)
                {
                    rb = "D";
                }
                else if (radioButton4.Checked)
                {
                    rb = "E";
                }
                else
                {
                    MessageBox.Show("Please choose a group ");
                    return;
                }
            }
            else
            {
                MessageBox.Show("Please choose the type of lecturing ");
                return;
            }

            try
            {
                mySql.Open();
                MySqlCommand sqlCommand = new MySqlCommand("UpdateOnlineClassroom", mySql);
                sqlCommand.CommandType = CommandType.StoredProcedure;

                sqlCommand.Parameters.AddWithValue("groupName", rb);
                sqlCommand.Parameters.AddWithValue("LecturerID", int.Parse(textBox1.Text));
                sqlCommand.Parameters.AddWithValue("typeOfLecturing", type);
                sqlCommand.Parameters.AddWithValue("SubjectName", textBox2.Text);
                sqlCommand.Parameters.AddWithValue("academicYear", textBox3.Text);
                sqlCommand.Parameters.AddWithValue("classroomNames", textBox5.Text);
                sqlCommand.Parameters.AddWithValue("degree", textBox4.Text);
                sqlCommand.ExecuteNonQuery();

                MessageBox.Show("Classroom updated Succesfully");

                MySqlCommand mySqlCom = new MySqlCommand("select* from onlineclassroom", mySql);
                MySqlDataAdapter my = new MySqlDataAdapter(mySqlCom);
                DataTable dt = new DataTable();
                my.Fill(dt);
                dataGridView1.DataSource = dt;

                mySql.Close();

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error " + ex);
                mySql.Close();
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            string rb = " ";
            string type = " ";
            if (radioButton8.Checked)
            {
                type = "Lecture";
                rb = "all groups";
            }
            else if (radioButton7.Checked)
            {
                type = "Seminar";
                if (radioButton1.Checked)
                {
                    rb = "A";
                }
                else if (radioButton5.Checked)
                {
                    rb = "B";
                }
                else if (radioButton2.Checked)
                {
                    rb = "C";
                }
                else if (radioButton3.Checked)
                {
                    rb = "D";
                }
                else if (radioButton4.Checked)
                {
                    rb = "E";
                }
                else
                {
                    MessageBox.Show("Please choose a group ");
                    return;
                }
            }
            else
            {
                MessageBox.Show("Please choose the type of lecturing ");
                return;
            }

            try
            {
                mySql.Open();
                MySqlCommand sqlCommand = new MySqlCommand("deleteOnlineClassroom", mySql);
                sqlCommand.CommandType = CommandType.StoredProcedure;

                sqlCommand.Parameters.AddWithValue("groupName", rb);
                sqlCommand.Parameters.AddWithValue("LecturerID", int.Parse(textBox1.Text));
                sqlCommand.Parameters.AddWithValue("typeOfLecturing", type);
                sqlCommand.Parameters.AddWithValue("SubjectName", textBox2.Text);
                sqlCommand.Parameters.AddWithValue("academicYear", textBox3.Text);
                sqlCommand.Parameters.AddWithValue("classroomNames", textBox5.Text);
                sqlCommand.Parameters.AddWithValue("degree", textBox4.Text);
                sqlCommand.ExecuteNonQuery();

                MessageBox.Show("Classroom deleted Succesfully");

                MySqlCommand mySqlCom = new MySqlCommand("select* from onlineclassroom", mySql);
                MySqlDataAdapter my = new MySqlDataAdapter(mySqlCom);
                DataTable dt = new DataTable();
                my.Fill(dt);
                dataGridView1.DataSource = dt;

                mySql.Close();

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error " + ex);
                mySql.Close();
            }
        }

        private void radioButton7_CheckedChanged(object sender, EventArgs e)
        {
            panel1.Visible = true;
        }

        private void radioButton6_CheckedChanged(object sender, EventArgs e)
        {
            panel1.Visible = false;
        }

        private void takeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
            AttendenceList attendenceList = new AttendenceList();
            attendenceList.Show();
        }
    }
}
