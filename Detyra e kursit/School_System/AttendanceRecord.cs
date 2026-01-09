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
using static School_System.Form1;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace School_System
{
    public partial class AttendanceRecord : Form
    {
        MySqlConnection sqlConnection = new MySqlConnection();

        String SQLserver = "localhost";
        String SQLusername = "root";
        String SQLpassword = "root";
        String SQLdatabase = "schoolsystem";

        public AttendanceRecord()
        {
            InitializeComponent();
            sqlConnection.ConnectionString = "server=" + SQLserver + ";user id=" + SQLusername + ";password=" + SQLpassword + ";database=" + SQLdatabase + ";";

        }

        private void AttendanceRecord_Load(object sender, EventArgs e)
        {
            try
            {
                sqlConnection.Open();
                MySqlCommand cmd = new MySqlCommand("LogInAttendance", sqlConnection);

                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@studID", UserSession.StudentID.ToString());

                MySqlDataAdapter my = new MySqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                my.Fill(dt);
                dataGridView1.DataSource = dt;
                sqlConnection.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        private void studentLogInFormToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
            StudentForm studentForm = new StudentForm();
            studentForm.Show();
        }

        private void attendanceRecordToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form1 frm = new Form1();
            frm.Show();
        }
    }
}
