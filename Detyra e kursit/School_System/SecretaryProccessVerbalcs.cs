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
    public partial class SecretaryProccessVerbalcs : Form
    {
        MySqlConnection mySql = new MySqlConnection();
        String SQLserver = "localhost";
        String SQLusername = "root";
        String SQLpassword = "root";
        String SQLdatabase = "schoolsystem";

        public SecretaryProccessVerbalcs()
        {
            InitializeComponent();
            mySql.ConnectionString = "server=" + SQLserver + ";user id=" + SQLusername + ";password=" + SQLpassword + ";database=" + SQLdatabase + ";";
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form1 form1 = new Form1();
            form1.Show();
        }

        private void registerNewStudentToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
            RegistrationStudend registrationStudend = new RegistrationStudend();
            registrationStudend.Show();
        }

        private void teachingScheduleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
            TeachingSchedule teachingSchedule = new TeachingSchedule();
            teachingSchedule.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string rb = " ";
            if (radioButton1.Checked)
            {
                rb = "A";
            }
            else if (radioButton2.Checked)
            {
                rb = "B";
            }
            else if (radioButton3.Checked)
            {
                rb = "C";
            }
            else if (radioButton4.Checked)
            {
                rb = "D";
            }
            else if (radioButton5.Checked)
            {
                rb = "E";
            }
            else
            {
                MessageBox.Show("Please choose a group ");
                return;
            }

            int rdyear = 0;
            if (radioButton6.Checked)
            {
                rdyear = 1;
            }
            else if (radioButton7.Checked)
            {
                rdyear = 2;
            }
            else if (radioButton8.Checked)
            {
                rdyear = 3;
            }
            else if (radioButton9.Checked)
            {
                rdyear = 4;
            }
            else if (radioButton10.Checked)
            {
                rdyear = 5;            }
            else
            {
                MessageBox.Show("Please choose a year ");
                return;
            }

            try
            {
                mySql.Open();
                MySqlCommand sqlCommand = new MySqlCommand("GenerateProccessVerbal", mySql);
                sqlCommand.CommandType = CommandType.StoredProcedure;

                sqlCommand.Parameters.AddWithValue("grOfSchool", rb);
                sqlCommand.Parameters.AddWithValue("subjectName", textBox1.Text);
                sqlCommand.Parameters.AddWithValue("acYear", rdyear);
                sqlCommand.Parameters.AddWithValue("courseName", textBox2.Text);
                sqlCommand.ExecuteNonQuery();

                MessageBox.Show("Classroom created Succesfully");

                MySqlCommand mySqlCom = new MySqlCommand("select* from attendance", mySql);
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
