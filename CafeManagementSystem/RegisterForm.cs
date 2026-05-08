using System;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace CafeManagementSystem
{

    public partial class RegisterForm : Form
    {
        private string connectionString = "Server=localhost;Database=cafedb;Uid=root;Pwd=WinziundZinzi61!;";

        public RegisterForm()
        {
            InitializeComponent();
           
        }

        private void btnCreate_Click(object sender, EventArgs e)
        {
            if (txtUsername.Text == "" || txtPassword.Text == "")
            {
                MessageBox.Show("Please fill in all fields.");
                return;
            }

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();

                string query = "INSERT INTO admins (username, password,hint_message) VALUES (@username, @password,@hint_message)";

                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@username", txtUsername.Text);
                cmd.Parameters.AddWithValue("@password", txtPassword.Text);
                cmd.Parameters.AddWithValue("@hint_message", hint_message.Text);

                cmd.ExecuteNonQuery();

                MessageBox.Show("Account created successfully.");
                this.Close();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form x = new LoginForm();
            x.Show();
            this.Hide();
        }

        private void RegisterForm_Load(object sender, EventArgs e)
        {
            this.BackColor = System.Drawing.Color.FromArgb(235, 225, 205);
            button1.BackColor = System.Drawing.Color.MintCream;
            btnCreate.BackColor = System.Drawing.Color.MintCream;
        }

       
    }
}