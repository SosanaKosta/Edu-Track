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
using AForge.Video.DirectShow;
using AForge.Video;
using ZXing;
using ZXing.Aztec;
using static School_System.Form1;
using ZXing.SkiaSharp;
using SkiaSharp;


namespace School_System
{
    public partial class StudentForm : Form
    {
        MySqlConnection sqlConnection = new MySqlConnection();

        String SQLserver = "localhost";
        String SQLusername = "root";
        String SQLpassword = "root";
        String SQLdatabase = "schoolsystem";


        FilterInfoCollection CaptureDevice;
        VideoCaptureDevice finalFrame;

        public StudentForm()
        {
            InitializeComponent();
            sqlConnection.ConnectionString = "server=" + SQLserver + ";user id=" + SQLusername + ";password=" + SQLpassword + ";database=" + SQLdatabase + ";";

            textBox1.Text = UserSession.StudentID.ToString();
            textBox2.Text = UserSession.UserName;
            textBox3.Text = UserSession.fieldofStudy;
            textBox4.Text = UserSession.academicYear.ToString();
            textBox8.Text = UserSession.Email;
            textBox10.Text = UserSession.RFID.ToString();
            textBox7.Text = UserSession.SchoolGroup;
            textBox5.Text = UserSession.startdDate.ToShortDateString();
            textBox6.Text = UserSession.endDate.ToShortDateString();
            textBox9.Text = UserSession.fieldofStudy;


            sqlConnection.Open();
            MySqlCommand mySqlCommand = new MySqlCommand("SendMessageIfNumberOFAbsenceTOOHigh", sqlConnection);
            mySqlCommand.CommandType = CommandType.StoredProcedure;
            mySqlCommand.Parameters.AddWithValue("@studentID", UserSession.StudentID.ToString());

            using(MySqlDataReader reader = mySqlCommand.ExecuteReader()) // ✅ Execute the stored procedure
    {
                if (reader.Read()) // ✅ Check if there is a message
                {
                    string message = reader.GetString(0); // ✅ Read the message
                    MessageBox.Show(message, "Attendance Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            sqlConnection.Close();

        }
        private void StudentForm_Load(object sender, EventArgs e)
        {
            CaptureDevice = new FilterInfoCollection(FilterCategory.VideoInputDevice);
            foreach (FilterInfo device in CaptureDevice)
            {
                comboBox1.Items.Add(device.Name);
                comboBox1.SelectedIndex = 0;
                finalFrame = new VideoCaptureDevice();

            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            finalFrame = new VideoCaptureDevice(CaptureDevice[comboBox1.SelectedIndex].MonikerString);
            finalFrame.NewFrame += new NewFrameEventHandler(finalFrame_NewFrame);
            finalFrame.Start();
        }

        private void finalFrame_NewFrame(object sender, NewFrameEventArgs eventArgs)
        {
            pictureBox1.Image = (Bitmap)eventArgs.Frame.Clone();
        }

        private void StudentForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            try
            {
                if (finalFrame.IsRunning == true)
                {
                    finalFrame.SignalToStop();
                    finalFrame.WaitForStop();
                    finalFrame = null;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (pictureBox1.Image != null)
            {
                BarcodeReader reader = new BarcodeReader();

                // Convert Bitmap to SKBitmap
                using (Bitmap bitmap = new Bitmap(pictureBox1.Image))
                using (MemoryStream ms = new MemoryStream())
                {
                    bitmap.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
                    ms.Seek(0, SeekOrigin.Begin);
                    SKBitmap skBitmap = SKBitmap.Decode(ms);

                    // Decode the barcode
                    Result result = reader.Decode(skBitmap);


                    try
                    {
                        if (result != null)
                        {
                            string decode = result.Text;
                            textBox1.Text = decode;

                            // Stop scanning to avoid multiple scans
                            timer1.Stop();

                            // Open DB connection
                            if (sqlConnection.State == ConnectionState.Closed)
                            {
                                sqlConnection.Open();
                            }

                            MySqlCommand mySqlCommand1 = new MySqlCommand("LogInqrCOde", sqlConnection);
                            mySqlCommand1.CommandType = CommandType.StoredProcedure;
                            mySqlCommand1.Parameters.AddWithValue("@username", textBox2.Text);
                            mySqlCommand1.Parameters.AddWithValue("@Qrcode", decode); // <-- Add the missing parameter
                            using (MySqlDataReader reader3 = mySqlCommand1.ExecuteReader())
                            {
                                if (reader3.Read())
                                {

                                    byte[] img = ((byte[])reader3["Qrcode"]);
                                    MemoryStream msImg = new MemoryStream(img);
                                    pictureBox1.Image = Image.FromStream(msImg);




                                    // Updating the UserSession values


                                    // Updating the textboxes in the form after scanning

                                }



                            }

                            // Close reader and connection properly
                        }
                        //reader3.Close();
                        sqlConnection.Close();
                    }

                    catch (Exception exx)
                    {
                        MessageBox.Show("Error: " + exx.Message);
                        sqlConnection.Close();
                    }
                }
            }
        }



        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void studentLogInFormToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form1 form1 = new Form1();
            form1.Show();
        }



        private void button1_Click(object sender, EventArgs e)
        {
            timer1.Start();
        }

        private void attendanceRecordToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
            AttendanceRecord attendanceRecord = new AttendanceRecord(); 
            attendanceRecord.Show();
        }
    }
}
