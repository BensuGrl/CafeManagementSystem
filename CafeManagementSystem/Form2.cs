using MySql.Data.MySqlClient;
using System;
using System.Windows.Forms;

namespace CafeManagementSystem
{
    public partial class CreateOrder : Form
    {
        string connectionString = "Server=localhost;Database=cafedb;Uid=root;Pwd=WinziundZinzi61!;";
        public CreateOrder()
        {
            InitializeComponent();

            // Seçim değişince toplam hesapla
            cmbTea.SelectedIndexChanged += (s, e) => CalculateTotal();
            cmbCoffee.SelectedIndexChanged += (s, e) => CalculateTotal();
            cmbExtra.SelectedIndexChanged += (s, e) => CalculateTotal();
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            this.BackColor = System.Drawing.Color.FromArgb(235, 225, 205);
            button1.BackColor= System.Drawing.Color.MintCream;
            btnAdd.BackColor = System.Drawing.Color.MintCream;
            cmbTea.Items.Clear();
            cmbCoffee.Items.Clear();
            cmbExtra.Items.Clear();

            cmbTea.Items.Add("Black Tea - 20");
            cmbTea.Items.Add("Green Tea - 25");
            cmbTea.Items.Add("Mint Tea - 25");
            cmbTea.Items.Add("Lemon Tea - 30");
            cmbTea.Items.Add("Iced Tea - 35");

            cmbCoffee.Items.Add("Espresso - 45");
            cmbCoffee.Items.Add("Americano - 50");
            cmbCoffee.Items.Add("Latte - 60");
            cmbCoffee.Items.Add("Cappuccino - 60");
            cmbCoffee.Items.Add("Mocha - 70");
            cmbCoffee.Items.Add("Turkish Coffee - 55");
            cmbCoffee.Items.Add("Iced Latte - 70");

            cmbExtra.Items.Add("Caramel Syrup - 10");
            cmbExtra.Items.Add("Vanilla Syrup - 10");
            cmbExtra.Items.Add("Chocolate Syrup - 10");
            cmbExtra.Items.Add("Extra Shot - 20");
            cmbExtra.Items.Add("Whipped Cream - 15");
            cmbExtra.Items.Add("Cookie - 30");
            cmbExtra.Items.Add("Brownie - 45");
            cmbExtra.Items.Add("Cheesecake - 70");

            lblTotal.Text = "0 CHF";
        }

        private int GetPrice(string text)
        {
            if (string.IsNullOrEmpty(text)) return 0;

            return Convert.ToInt32(text.Split('-')[1].Trim());
        }

        private void CalculateTotal()
        {
            int total = 0;

            total += GetPrice(cmbTea.Text);
            total += GetPrice(cmbCoffee.Text);
            total += GetPrice(cmbExtra.Text);

            lblTotal.Text = total.ToString() + " CHF";
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "Name: " + txtName.Text +
                "\nTotal: " + lblTotal.Text +
                "\nNote: " + txtNote.Text
            );
          
        
            CalculateTotal();

            string tea = cmbTea.Text;
            string coffee = cmbCoffee.Text;
            string extra = cmbExtra.Text;
            string note = txtNote.Text;
            string name = txtName.Text;

            int total = Convert.ToInt32(lblTotal.Text.Replace(" CHF", ""));

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();

                string query = @"INSERT INTO cafe_orders 
        (customer_name, tea, coffee, extra, note_text, total_price)
        VALUES 
        (@name, @tea, @coffee, @extra, @note, @total)";

                MySqlCommand cmd = new MySqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@name", name);
                cmd.Parameters.AddWithValue("@tea", tea);
                cmd.Parameters.AddWithValue("@coffee", coffee);
                cmd.Parameters.AddWithValue("@extra", extra);
                cmd.Parameters.AddWithValue("@note", note);
                cmd.Parameters.AddWithValue("@total", total);

                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Order saved successfully.");
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form x = new CafeManagementLogin();
            x.Show();
            this.Hide();
        }
    }
    
}