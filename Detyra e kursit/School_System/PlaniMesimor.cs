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

namespace School_System
{
    public partial class PlaniMesimor : Form
    {
        MySqlConnection mySql = new MySqlConnection();
        String SQLserver = "localhost";
        String SQLusername = "root";
        String SQLpassword = "root";
        String SQLdatabase = "schoolsystem";

        public PlaniMesimor()
        {
            InitializeComponent();
            mySql.ConnectionString = "server=" + SQLserver + ";user id=" + SQLusername + ";password=" + SQLpassword + ";database=" + SQLdatabase + ";";

        }

        private void reToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                int rb = 0;
                if (radioButton1.Checked)
                {
                    rb = 1;
                }
                else if (radioButton2.Checked)
                {
                    rb = 2;
                }
                else if (radioButton3.Checked)
                {
                    rb = 3;
                }
                else if (radioButton4.Checked)
                {
                    rb = 4;
                }
                else if (radioButton5.Checked)
                {
                    rb = 5;
                }
                else
                {
                    MessageBox.Show("Please choose the year that this subject will be held");
                }

                if (string.IsNullOrWhiteSpace(textBox5.Text))
                {
                    MessageBox.Show("Id field is mandatory");
                }

                mySql.Open();
                MySqlCommand sqlCommand = new MySqlCommand("CreateCurriculm", mySql);
                sqlCommand.CommandType = CommandType.StoredProcedure;

                sqlCommand.Parameters.AddWithValue("yearCuriculum", rb);
                sqlCommand.Parameters.AddWithValue("subjects", textBox2.Text);
                sqlCommand.Parameters.AddWithValue("degrees", textBox3.Text);
                sqlCommand.Parameters.AddWithValue("department", textBox4.Text);
                sqlCommand.Parameters.AddWithValue("id_of_lecturer", int.Parse(textBox5.Text));
                sqlCommand.ExecuteNonQuery();

                MySqlCommand mySqlCom = new MySqlCommand("select* from curriculum", mySql);
                MySqlDataAdapter my = new MySqlDataAdapter(mySqlCom);
                DataTable dt = new DataTable();
                my.Fill(dt);
                dataGridView1.DataSource = dt;

                mySql.Close();
                MessageBox.Show("Inserted Successfully");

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
                int rb = 0;
                if (radioButton1.Checked)
                {
                    rb = 1;
                }
                else if (radioButton2.Checked)
                {
                    rb = 2;
                }
                else if (radioButton3.Checked)
                {
                    rb = 3;
                }
                else if (radioButton4.Checked)
                {
                    rb = 4;
                }
                else if (radioButton5.Checked)
                {
                    rb = 5;
                }

                if (string.IsNullOrWhiteSpace(textBox5.Text))
                {
                    MessageBox.Show("Id field is mandatory");
                }

                mySql.Open();
                MySqlCommand sqlCommand = new MySqlCommand("UpdateCurriculm", mySql);
                sqlCommand.CommandType = CommandType.StoredProcedure;

                sqlCommand.Parameters.AddWithValue("yearCuriculum", rb);
                sqlCommand.Parameters.AddWithValue("subjects", textBox2.Text);
                sqlCommand.Parameters.AddWithValue("degrees", textBox3.Text);
                sqlCommand.Parameters.AddWithValue("department", textBox4.Text);
                sqlCommand.Parameters.AddWithValue("id_of_lecturer", int.Parse(textBox5.Text));

                if (textBox5.Text == null)
                {
                    MessageBox.Show("Please put the id of the lecturer");
                    mySql.Close();
                }
                sqlCommand.ExecuteNonQuery();

                MySqlCommand mySqlCom = new MySqlCommand("select* from curriculum", mySql);
                MySqlDataAdapter my = new MySqlDataAdapter(mySqlCom);
                DataTable dt = new DataTable();
                my.Fill(dt);
                dataGridView1.DataSource = dt;

                mySql.Close();
                MessageBox.Show("Updated Successfully");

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
                if (string.IsNullOrWhiteSpace(textBox5.Text))
                {
                    MessageBox.Show("Id field is mandatory");
                }

                mySql.Open();
                MySqlCommand sqlCommand = new MySqlCommand("DeleteCurriculm", mySql);
                sqlCommand.CommandType = CommandType.StoredProcedure;

                if (int.TryParse(textBox1.Text, out int year))
                    sqlCommand.Parameters.AddWithValue("yearCuriculum", year);
                else
                    sqlCommand.Parameters.AddWithValue("yearCuriculum", DBNull.Value);
                sqlCommand.Parameters.AddWithValue("subjects", textBox2.Text);
                sqlCommand.Parameters.AddWithValue("degrees", textBox3.Text);
                sqlCommand.Parameters.AddWithValue("department", textBox4.Text);
                sqlCommand.Parameters.AddWithValue("id_of_lecturer", int.Parse(textBox5.Text));

                if (string.IsNullOrWhiteSpace(textBox1.Text) &&
             string.IsNullOrWhiteSpace(textBox2.Text) &&
             string.IsNullOrWhiteSpace(textBox3.Text) &&
             string.IsNullOrWhiteSpace(textBox4.Text) &&
             string.IsNullOrWhiteSpace(textBox5.Text))
                {
                    MessageBox.Show("Please fill at least one field that you would like to delete.");
                    mySql.Close(); // Stop execution
                }
                sqlCommand.ExecuteNonQuery();

                MySqlCommand mySqlCom = new MySqlCommand("select* from curriculum", mySql);
                MySqlDataAdapter my = new MySqlDataAdapter(mySqlCom);
                DataTable dt = new DataTable();
                my.Fill(dt);
                dataGridView1.DataSource = dt;

                mySql.Close();
                MessageBox.Show("Deleted Successfully");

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
            Form1 form1 = new Form1();
            form1.Show();
        }

        private void registerNewUserToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
            RegisterLecturerOrSecretary registerLecturerOrSecretary = new RegisterLecturerOrSecretary();
            registerLecturerOrSecretary.Show();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
