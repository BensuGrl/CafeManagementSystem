using System;
using System.Data;
using System.Windows.Forms;
using DocumentFormat.OpenXml.Office2013.Word;
using MySql.Data.MySqlClient;

namespace CafeManagementSystem
{
  
    public partial class LoginForm : Form
    {
        private string connectionString = "Server=localhost;Database=cafedb;Uid=root;Pwd=WinziundZinzi61!;";

        public LoginForm()
        {
            InitializeComponent();

        }
        private void btnRegister_Click(object sender, EventArgs e)
        {
            new RegisterForm().Show();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();

                string query = "SELECT COUNT(*) FROM admins WHERE username=@username AND password=@password";

                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@username", txtUsername.Text);
                cmd.Parameters.AddWithValue("@password", txtPassword.Text);

                int result = Convert.ToInt32(cmd.ExecuteScalar());

                if (result > 0)
                {
                    CafeManagementLogin mainForm = new CafeManagementLogin();
                    mainForm.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Username or password is incorrect.");
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form x = new RegisterForm();
            x.Show();
            this.Hide();
        }

        private void linkForgot_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            if (txtUsername.Text == "")
            {
                MessageBox.Show("Enter username first.");
                return;
            }

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();

                string query = "SELECT password, hint_message FROM admins WHERE username=@username";

                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@username", txtUsername.Text);

                MySqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    string hint = reader["hint_message"].ToString();
                    

                    MessageBox.Show("Hint: " + hint );
                }
                else
                {
                    MessageBox.Show("User not found.");
                }
            }
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {
           this.BackColor = System.Drawing.Color.FromArgb(235, 225, 205);
            button1.BackColor = System.Drawing.Color.MintCream;
            btnLogin.BackColor = System.Drawing.Color.MintCream;
           
        }
    }
    
}

     
