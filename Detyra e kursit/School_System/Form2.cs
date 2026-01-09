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
using QRCoder;
using System.Drawing;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using SixLabors.ImageSharp.Formats.Png;
using System.Linq.Expressions;

namespace School_System
{
    public partial class RegistrationStudend : Form
    {
        MySqlConnection mySql = new MySqlConnection();
        String SQLserver = "localhost";
        String SQLusername = "root";
        String SQLpassword = "root";
        String SQLdatabase = "schoolsystem";

        public RegistrationStudend()
        {
            InitializeComponent();
            mySql.ConnectionString = "server=" + SQLserver + ";user id=" + SQLusername + ";password=" + SQLpassword + ";database=" + SQLdatabase + ";";
        }

        private void RegistrationStudend_Load(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void SaveStudentButton1_Click(object sender, EventArgs e)
        {

            QRCoder.QRCodeGenerator qrGenerator = new QRCoder.QRCodeGenerator();
            var qrData = qrGenerator.CreateQrCode(IDtextBox1.Text, QRCoder.QRCodeGenerator.ECCLevel.H);
            QRCoder.QRCode qrCode = new QRCoder.QRCode(qrData);
            var imageSharpImage = qrCode.GetGraphic(50);

            System.Drawing.Image systemDrawningImage;
            using (MemoryStream ms = new MemoryStream())
            {
                imageSharpImage.Save(ms, new PngEncoder());
                ms.Position = 0;
                using (var tempImage = System.Drawing.Image.FromStream(ms))
                {
                    systemDrawningImage = new Bitmap(tempImage);
                }
            }
            pictureBox2.Image = systemDrawningImage;
            pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox2.Refresh();

            using (MemoryStream ms = new MemoryStream())
            {
                imageSharpImage.Save(ms, new PngEncoder());
                File.WriteAllBytes("testQR.png", ms.ToArray());
            }
            try
            {


                char rb = ' ';
                if (radioButton1.Checked)
                {
                    rb = 'A';
                }
                else if (radioButton2.Checked)
                {
                    rb = 'B';
                }
                else if (radioButton3.Checked)
                {
                    rb = 'C';
                }
                else if (radioButton4.Checked)
                {
                    rb = 'D';
                }
                else if (radioButton5.Checked)
                {
                    rb = 'E';
                }
                else
                {
                    MessageBox.Show("Please choose a group");
                    return;
                }

                Random rmd = new Random();
                double rmdNR = rmd.NextDouble();
                textBox1.Text = rmdNR.ToString();

                mySql.Open();
                MySqlCommand sqlCommand = new MySqlCommand("RegisterForNewStudents", mySql);
                {
                    sqlCommand.CommandType = CommandType.StoredProcedure;

                    using (MemoryStream ms = new MemoryStream())
                    {
                        pictureBox2.Image.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
                        byte[] data = ms.ToArray();
                        sqlCommand.Parameters.AddWithValue("@QRCode", data);
                    }

                    sqlCommand.Parameters.AddWithValue("@StudentName", usernamTextBox5.Text);
                    sqlCommand.Parameters.AddWithValue("@idStudent", IDtextBox1.Text);
                    sqlCommand.Parameters.AddWithValue("@StudentEmail", emailTextBox2.Text);
                    sqlCommand.Parameters.AddWithValue("@courseDegree", textBox3.Text);
                    sqlCommand.Parameters.AddWithValue("@schoolGr", rb);
                    sqlCommand.Parameters.AddWithValue("@academicYr", textBox4.Text);
                    sqlCommand.Parameters.AddWithValue("@startDt", DateTime.Now);
                    sqlCommand.Parameters.AddWithValue("@endDt", EndDateTimePicker2.Value);


                    sqlCommand.Parameters.AddWithValue("@RFID", rmdNR);


                    sqlCommand.ExecuteNonQuery();

                }
                mySql.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error " + ex.Message);
                mySql.Close();
            }


            try
            {
                string directory = @"C:\Users\Sosana\Downloads\Master\Viti i I\Programim i avancuar\Detyra e kursit\School_System\QR generator";
                var dialog = new SaveFileDialog();
                dialog.InitialDirectory = directory;
                dialog.Filter = "PNG|*.png|JPEG|*jpeg|BMP|*.bmp|GIF|*.gif";

                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    pictureBox2.Image.Save(dialog.FileName);
                    MessageBox.Show("QR Code saved successfully");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving QR COde" + ex);
            }

        }



        private void verbalProccessGroupSubjectToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
            SecretaryProccessVerbalcs secretaryProccessVerbalcs = new SecretaryProccessVerbalcs();
            secretaryProccessVerbalcs.Show();
        }

        private void teachingScheduleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
            TeachingSchedule teachingSchedule = new TeachingSchedule();
            teachingSchedule.Show();
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form1 form = new Form1();
            form.Show();
        }

        private void label9_Click(object sender, EventArgs e)
        {

        }
    }
}
