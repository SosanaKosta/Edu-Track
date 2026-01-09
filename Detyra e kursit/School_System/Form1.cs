using System.Data;
using System.Net;
using System.Net.Sockets;
using System.Text.RegularExpressions;
using Google.Protobuf.WellKnownTypes;
using MySql.Data.MySqlClient;
using MySqlX.XDevAPI.Common;
using ZXing;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;
using static School_System.Form1;

namespace School_System
{
    public partial class Form1 : Form
    {
        MySqlConnection sqlConnection = new MySqlConnection();

        String SQLserver = "localhost";
        String SQLusername = "root";
        String SQLpassword = "root";
        String SQLdatabase = "schoolsystem";

        public static class UserSession
        {
            public static int StudentID { get; set; }
            public static string UserName { get; set; }
            public static string fieldofStudy { get; set; }
            public static string SchoolGroup { get; set; }
            public static int academicYear { get; set; }
            public static DateTime startdDate { get; set; }
            public static DateTime endDate { get; set; }

            public static string Email { get; set; }
            public static double RFID { get; set; }
            public static string QRCode { get; set; }
            public static string Subject { get; set; }

            public static void Clear()
            {
                StudentID = 0;
                UserName = null;
                fieldofStudy = null;
                Email = null;
                RFID = 0;
                QRCode = null;
                academicYear = 0;
                startdDate = DateTime.MinValue;
                endDate = DateTime.MinValue;
                SchoolGroup = null;
                Subject = null;
            }
        }

        
           
            class Programs
            {
                public static void Server()
                {
                    int port = 13000;
                    String IpAddress = "127.0.0.156";
                    Socket ClientSocket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
                    IPEndPoint ep = new IPEndPoint(IPAddress.Parse(IpAddress), port);
                    ClientSocket.Connect(ep);
                    Console.WriteLine("Client is connected");

                    while (true)
                    {
                        string messageFromClient = null;
                        Console.WriteLine("Enter the message");
                        messageFromClient = Console.ReadLine();
                        ClientSocket.Send(System.Text.Encoding.ASCII.GetBytes(messageFromClient), 0, messageFromClient.Length, SocketFlags.None);

                        byte[] MsgFromServer = new byte[1024];
                        int size = ClientSocket.Receive(MsgFromServer);
                        Console.WriteLine("Server" + System.Text.Encoding.ASCII.GetString(MsgFromServer, 0, size));
                    }

                }
            }


        
        public Form1()
        {
            InitializeComponent();
            
        }

        private void label1_Click_1(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            panel2.BackColor = Color.FromArgb(50, 0, 0, 0);
            Thread serverThread = new Thread(new ThreadStart(Programs.Server));
            serverThread.IsBackground = true;
            serverThread.Start();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (sqlConnection.State == ConnectionState.Open)
            {
                sqlConnection.Close();
            }
            sqlConnection.ConnectionString = "server=" + SQLserver + ";user id=" + SQLusername + ";password=" + SQLpassword + ";database=" + SQLdatabase + ";";

            string name = NameTextBox1.Text;
            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Please fill with your username");
            }

            string password = passwordTextBox.Text;
            string pattern = @"^(?=.*[A-Z]).{8,}$";
            if (StudentRadioButton.Checked)
            {
                passwordTextBox.Visible = false;
            }
            else if(!Regex.IsMatch(password, pattern))
            {
                MessageBox.Show("Password must be at least 8 characters long and contain at least one uppercase letter.");
                passwordTextBox.Visible = true;
                return;
            }
             
            String hashedPs = null;

            if (NameTextBox1.Text == string.Empty)
            {
                MessageBox.Show("Please put your username");
            }
            if (StudentRadioButton.Checked)
            {
                passwordTextBox.Visible = false;
            }
            else if(passwordTextBox.Text == string.Empty)
            {
                passwordTextBox.Visible = true;
                MessageBox.Show("Please put your password");
            }
             

            //String hashedPs = BCrypt.Net.BCrypt.EnhancedHashPassword(password , 13);

            try
            {
                if (!string.IsNullOrWhiteSpace(name) && !string.IsNullOrWhiteSpace(password) && AdminRadioButton.Checked)
                {
                    sqlConnection.Open();
                    MySqlCommand mySqlCommand = new MySqlCommand("adminLogIn", sqlConnection);
                    mySqlCommand.CommandType = CommandType.StoredProcedure;

                    mySqlCommand.Parameters.AddWithValue("@user_username", name);

                    using (MySqlDataReader reader = mySqlCommand.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            hashedPs = reader["user_Password"]?.ToString();
                        }
                        else
                        {
                            MessageBox.Show("Invalid password");
                        }
                    }
                    //mySqlCommand.Parameters.AddWithValue("@user_Password", password);
                    mySqlCommand.Parameters.AddWithValue("@user_role", "Administrator");


                    mySqlCommand.ExecuteNonQuery();

                    sqlConnection.Close();
                    this.Hide();
                    RegisterLecturerOrSecretary registerLecturerOrSecretary = new RegisterLecturerOrSecretary();
                    registerLecturerOrSecretary.Show();
                }
                else if (!string.IsNullOrWhiteSpace(name)  && StudentRadioButton.Checked)
                {
                    

                    if (!string.IsNullOrWhiteSpace(textBox2.Text)) {
                        sqlConnection.Open();
                        MySqlCommand mySqlCommand1 = new MySqlCommand("LogIn", sqlConnection);
                        mySqlCommand1.CommandType = CommandType.StoredProcedure;
                        mySqlCommand1.Parameters.AddWithValue("@username", name);
                    mySqlCommand1.Parameters.AddWithValue("@rfid", textBox2.Text);
                        using (MySqlDataReader reader = mySqlCommand1.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                UserSession.StudentID = reader.GetInt32("idStudentInfo");
                                UserSession.academicYear = reader.GetInt32("AcademicYear");
                                UserSession.UserName = reader.GetString("userName");
                                UserSession.fieldofStudy = reader.GetString("fieldOfStudy");
                                UserSession.Subject = reader.GetString("SubjectForDegree");
                                UserSession.Email = reader.GetString("email");
                                UserSession.RFID = reader.GetDouble("rfidCard");
                                UserSession.SchoolGroup = reader.GetString("GroupOfSchool");
                                UserSession.startdDate = reader["StartDate"] != DBNull.Value ? reader.GetDateTime(reader.GetOrdinal("StartDate")) : DateTime.MinValue;
                                UserSession.endDate = reader["EndDate"] != DBNull.Value ? reader.GetDateTime(reader.GetOrdinal("EndDate")) : DateTime.MinValue;

                                reader.Close();  
                                sqlConnection.Close();  

                                MessageBox.Show("Login Successful");

                                this.Hide();
                                StudentForm studentForm = new StudentForm();
                                studentForm.Show();
                            }
                        }
                    }else if (radioButton1.Checked)
                    {
                        UserSession.UserName = NameTextBox1.Text;
                        sqlConnection.Open();
                        MySqlCommand mySqlCommand1 = new MySqlCommand("LogInqrCOde", sqlConnection);
                        mySqlCommand1.CommandType = CommandType.StoredProcedure;
                        mySqlCommand1.Parameters.AddWithValue("@username", textBox2.Text);
                        mySqlCommand1.Parameters.AddWithValue("@Qrcode", radioButton1); // <-- Add the missing parameter

                        using (MySqlDataReader reader3 = mySqlCommand1.ExecuteReader())
                        {
                            if (reader3.Read())
                            {
                                UserSession.StudentID = reader3.GetInt32("idStudentInfo");
                                UserSession.UserName = reader3.GetString("userName");
                                UserSession.Email = reader3.GetString("email");
                                UserSession.academicYear = reader3.GetInt32("AcademicYear");
                                UserSession.fieldofStudy = reader3.GetString("fieldOfStudy");
                                UserSession.RFID = reader3.GetDouble("rfidCard");
                                UserSession.SchoolGroup = reader3.GetString("GroupOfSchool");
                                UserSession.startdDate = reader3["StartDate"] != DBNull.Value ? reader3.GetDateTime("StartDate") : DateTime.MinValue;
                                UserSession.endDate = reader3["EndDate"] != DBNull.Value ? reader3.GetDateTime("EndDate") : DateTime.MinValue;
                                UserSession.Subject = reader3.GetString("SubjectForDegree");
                            }
                        }
                        sqlConnection.Close();
                        this.Hide();
                        StudentForm studentForm = new StudentForm();
                        studentForm.Show();
                    }
                   //serSession.QRCode = reader["barcode"].ToString();


                    //barcode mySqlCommand.Parameters.AddWithValue("@" , textBox2.Text);

                    
                }
                else if (!string.IsNullOrWhiteSpace(name) && !string.IsNullOrWhiteSpace(password) && SecretaryRadioButton1.Checked)
                {
                    sqlConnection.Open();
                    MySqlCommand mySqlCommand2 = new MySqlCommand("secretaryLogIn", sqlConnection);
                    mySqlCommand2.CommandType = CommandType.StoredProcedure;

                    mySqlCommand2.Parameters.AddWithValue("@user_username", name);
                    mySqlCommand2.Parameters.AddWithValue("@user_Password", password);
                    mySqlCommand2.Parameters.AddWithValue("@user_role", "Secretary");

                    mySqlCommand2.ExecuteNonQuery();
                    sqlConnection.Close();

                    this.Hide();
                    RegistrationStudend registrationStudend = new RegistrationStudend();
                    registrationStudend.Show();
                }
                else if (!string.IsNullOrWhiteSpace(name) && !string.IsNullOrWhiteSpace(password) && PetagogRadioButton.Checked)
                {
                    sqlConnection.Open();
                    MySqlCommand mySqlCommand3 = new MySqlCommand("lecturerLogIn", sqlConnection);
                    mySqlCommand3.CommandType = CommandType.StoredProcedure;

                    mySqlCommand3.Parameters.AddWithValue("@user_username", name);
                    mySqlCommand3.Parameters.AddWithValue("@user_Password", password);
                    mySqlCommand3.Parameters.AddWithValue("@user_role", "Lecturer");

                    mySqlCommand3.ExecuteNonQuery();
                    sqlConnection.Close();

                    this.Hide();
                    LecturerClassroom lecturerClassroom = new LecturerClassroom();
                    lecturerClassroom.Show();
                }
                else
                {
                    MessageBox.Show("The creditials that you have provided are wrong for user ");
                    sqlConnection.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error " + ex);
                sqlConnection.Close();
            }
        }

        private void SecretaryRadioButton1_CheckedChanged(object sender, EventArgs e)
        {
            panel1.Visible = false;
        }

        private void AdminRadioButton_CheckedChanged(object sender, EventArgs e)
        {
            panel1.Visible = false;
        }

        private void PetagogRadioButton_CheckedChanged(object sender, EventArgs e)
        {
            panel1.Visible = false;
        }

        private void StudentRadioButton_CheckedChanged(object sender, EventArgs e)
        {
            panel1.Visible = true;
        }

        private void NameTextBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void passwordTextBox_TextChanged(object sender, EventArgs e)
        {
            passwordTextBox.PasswordChar = '*';
        }

        private void button2_Click(object sender, EventArgs e)
        {
            passwordTextBox.PasswordChar = '\0';
        }

        private void button3_Click(object sender, EventArgs e)
        {
            sqlConnection.ConnectionString = "server=" + SQLserver + ";user id=" + SQLusername + ";password=" + SQLpassword + ";database=" + SQLdatabase + ";";

            if (string.IsNullOrWhiteSpace(textBox4.Text))
            {
                MessageBox.Show("Please write your email");
                return;
            }

            string mail = textBox4.Text;
            string pattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";

            if (Regex.IsMatch(mail, pattern))
            {
                try
                {
                    sqlConnection.Open();
                    using (MySqlCommand mySqlCommand = new MySqlCommand("ChangePassword", sqlConnection))
                    {
                        mySqlCommand.CommandType = CommandType.StoredProcedure;
                        mySqlCommand.Parameters.AddWithValue("emailUser", mail);


                        object result = mySqlCommand.ExecuteScalar();
                        int emailExists = (result != null) ? Convert.ToInt32(result) : 0;

                        if (emailExists == 1)
                        {
                            this.Hide();
                            ChangePassword nextForm = new ChangePassword();
                            nextForm.Show();
                        }
                        else
                        {
                            // Email does not exist, throw or show an exception
                            throw new Exception("Email does not exist in the database.");
                        }

                        sqlConnection.Close();

                    }

                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                    sqlConnection.Close();
                }
            }
            else
            {
                MessageBox.Show("Email format is invalid.");
            }

        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {

        }
    }
}
