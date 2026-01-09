using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using MySqlX.XDevAPI;

namespace School_System
{
    public partial class AttendenceList : Form
    {
        MySqlConnection mySql = new MySqlConnection();

        String SQLserver = "localhost";
        String SQLusername = "root";
        String SQLpassword = "root";
        String SQLdatabase = "schoolsystem";
        public AttendenceList()
        {
            InitializeComponent();
            mySql.ConnectionString = "server=" + SQLserver + ";user id=" + SQLusername + ";password=" + SQLpassword + ";database=" + SQLdatabase + ";";
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form1 form = new Form1();
            form.Show();
        }

        private void createAClassroomToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
            LecturerClassroom lecturerClassroom = new LecturerClassroom();
            lecturerClassroom.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            String rb = " ";

            string type = " ";
            if (radioButton3.Checked)
            {
                type = "Lecture";
                rb = "all groups";
            }
            else if (radioButton4.Checked)
            {
                type = "Seminar";
                if (radioButton5.Checked)
                {
                    rb = "A";
                }
                else if (radioButton6.Checked)
                {
                    rb = "B";
                }
                else if (radioButton9.Checked)
                {
                    rb = "C";
                }
                else if (radioButton7.Checked)
                {
                    rb = "D";
                }
                else if (radioButton8.Checked)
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
                MySqlCommand sqlCommand = new MySqlCommand("GenerateStudentList", mySql);
                sqlCommand.CommandType = CommandType.StoredProcedure;

                sqlCommand.Parameters.AddWithValue("groupSchool", rb);
                sqlCommand.Parameters.AddWithValue("lecturID", int.Parse(textBox1.Text));
                sqlCommand.Parameters.AddWithValue("StudySubject", textBox2.Text);
                sqlCommand.Parameters.AddWithValue("LectureType", type);
                sqlCommand.Parameters.AddWithValue("academicYR", int.Parse(textBox4.Text));
                sqlCommand.Parameters.AddWithValue("CourseName", textBox5.Text);

                panel1.Show();

                sqlCommand.ExecuteNonQuery();


                MySqlCommand mySqlCom = new MySqlCommand("GenerateStudentList", mySql);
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

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                mySql.Open();
                MySqlCommand sqlCommand = new MySqlCommand("ListofAbsentStudents", mySql);
                sqlCommand.CommandType = CommandType.StoredProcedure;

                sqlCommand.Parameters.AddWithValue("@studID", textBox6.Text);
                sqlCommand.Parameters.AddWithValue("@attendanceTp", "Absent");
                

                panel1.Show();

                sqlCommand.ExecuteNonQuery();


                MySqlCommand mySqlCom = new MySqlCommand("ListofAbsentStudents", mySql);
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
    }
}
