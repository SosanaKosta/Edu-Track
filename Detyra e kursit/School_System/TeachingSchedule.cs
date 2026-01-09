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

//Kujdes validimin per rb kur nuk klikon

namespace School_System
{
    public partial class TeachingSchedule : Form
    {
        MySqlConnection mySql = new MySqlConnection();
        String SQLserver = "localhost";
        String SQLusername = "root";
        String SQLpassword = "root";
        String SQLdatabase = "schoolsystem";

        public TeachingSchedule()
        {
            InitializeComponent();
            mySql.ConnectionString = "server=" + SQLserver + ";user id=" + SQLusername + ";password=" + SQLpassword + ";database=" + SQLdatabase + ";";
        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            char rb = ' ';
            if (radioButton1.Checked)
            {
                rb = 'A';
            }
            else if (radioButton5.Checked)
            {
                rb = 'B';
            }
            else if (radioButton2.Checked)
            {
                rb = 'C';
            }
            else if (radioButton3.Checked)
            {
                rb = 'D';
            }
            else if (radioButton4.Checked)
            {
                rb = 'E';
            }
            else
            {
                MessageBox.Show("Please choose a group");
                return;
            }

            int nr;
            if (radioButton6.Checked)
            {
                nr = 1;
            }
            else if (radioButton7.Checked)
            {
                nr = 2;
            }
            else if (radioButton8.Checked)
            {
                nr = 3;
            }
            else if (radioButton9.Checked)
            {
                nr = 4;
            }
            else if (radioButton10.Checked)
            {
                nr = 5;
            }
            else
            {
                MessageBox.Show("Please choose the year ");
                return;
            }

            try
            {
                mySql.Open();
                MySqlCommand sqlCommand = new MySqlCommand("CreateTeachingSchedule", mySql);
                sqlCommand.CommandType = CommandType.StoredProcedure;

                sqlCommand.Parameters.AddWithValue("@GrName", rb);
                sqlCommand.Parameters.AddWithValue("LecturerID", int.Parse(textBox3.Text));
                sqlCommand.Parameters.AddWithValue("classroomNr", int.Parse(textBox2.Text));
                sqlCommand.Parameters.AddWithValue("SubjectName", textBox4.Text);
                sqlCommand.Parameters.AddWithValue("startTime", textBox5.Text);
                sqlCommand.Parameters.AddWithValue("endTime", textBox6.Text);
                sqlCommand.Parameters.AddWithValue("academicYearOfStudy", nr);
                sqlCommand.Parameters.AddWithValue("NameOfCourses", textBox8.Text);


                sqlCommand.ExecuteNonQuery();

                MySqlCommand mySqlCom = new MySqlCommand("select* from schedule", mySql);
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

        private void registerNewStudentToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
            RegistrationStudend registrationStudend = new RegistrationStudend();
            registrationStudend.Show();
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form1 frm = new Form1();
            frm.Show();
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            mySql.Open();
            char rb = ' ';
            if (radioButton1.Checked)
            {
                rb = 'A';
            }
            else if (radioButton5.Checked)
            {
                rb = 'B';
            }
            else if (radioButton2.Checked)
            {
                rb = 'C';
            }
            else if (radioButton3.Checked)
            {
                rb = 'D';
            }
            else if (radioButton4.Checked)
            {
                rb = 'E';
            }





            int nr = -1;
            if (radioButton6.Checked)
            {
                nr = 1;
            }
            else if (radioButton7.Checked)
            {
                nr = 2;
            }
            else if (radioButton8.Checked)
            {
                nr = 3;
            }
            else if (radioButton9.Checked)
            {
                nr = 4;
            }
            else if (radioButton10.Checked)
            {
                nr = 5;
            }
            




            try
            {

                MySqlCommand sqlCommand = new MySqlCommand("UpdateTeachingSchedule", mySql);
                sqlCommand.CommandType = CommandType.StoredProcedure;

                sqlCommand.Parameters.AddWithValue("@GrName", rb);
                sqlCommand.Parameters.AddWithValue("LecturerID", int.Parse(textBox3.Text));
                sqlCommand.Parameters.AddWithValue("classroomNr", int.Parse(textBox2.Text));
                sqlCommand.Parameters.AddWithValue("SubjectName", textBox4.Text);
                sqlCommand.Parameters.AddWithValue("startTime", textBox5.Text);
                sqlCommand.Parameters.AddWithValue("endTime", textBox6.Text);

                sqlCommand.Parameters.AddWithValue("academicYearOfStudy", nr);

                sqlCommand.Parameters.AddWithValue("NameOfCourses", textBox8.Text);


                sqlCommand.ExecuteNonQuery();

                MySqlCommand mySqlCom = new MySqlCommand("select* from schedule", mySql);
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
            char rb = ' ';
            if (radioButton1.Checked)
            {
                rb = 'A';
            }
            else if (radioButton5.Checked)
            {
                rb = 'B';
            }
            else if (radioButton2.Checked)
            {
                rb = 'C';
            }
            else if (radioButton3.Checked)
            {
                rb = 'D';
            }
            else if (radioButton4.Checked)
            {
                rb = 'E';
            }
            else
            {
                MessageBox.Show("Please choose a group");
                return;
            }

            int nr;
            if (radioButton6.Checked)
            {
                nr = 1;
            }
            else if (radioButton7.Checked)
            {
                nr = 2;
            }
            else if (radioButton8.Checked)
            {
                nr = 3;
            }
            else if (radioButton9.Checked)
            {
                nr = 4;
            }
            else if (radioButton10.Checked)
            {
                nr = 5;
            }
            else
            {
                MessageBox.Show("Please choose the year ");
                return;
            }

            try
            {
                mySql.Open();
                MySqlCommand sqlCommand = new MySqlCommand("DeleteTeachingSchedule", mySql);
                sqlCommand.CommandType = CommandType.StoredProcedure;

                sqlCommand.Parameters.AddWithValue("@GrName", rb);
                sqlCommand.Parameters.AddWithValue("LecturerID", int.Parse(textBox3.Text));
                sqlCommand.Parameters.AddWithValue("classroomNr", int.Parse(textBox2.Text));
                sqlCommand.Parameters.AddWithValue("SubjectName", textBox4.Text);
                sqlCommand.Parameters.AddWithValue("startTime", textBox5.Text);
                sqlCommand.Parameters.AddWithValue("endTime", textBox6.Text);
                sqlCommand.Parameters.AddWithValue("academicYearOfStudy", nr);
                sqlCommand.Parameters.AddWithValue("NameOfCourses", textBox8.Text);


                sqlCommand.ExecuteNonQuery();

                MySqlCommand mySqlCom = new MySqlCommand("select* from schedule", mySql);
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
