using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace CafeManagementSystem
{
    public partial class OrderManagement : Form
    {
        string connectionString = "Server=localhost;Database=cafedb;Uid=root;Pwd=WinziundZinzi61!;";

        public OrderManagement()
        {
            InitializeComponent();
        }

        private void Form3_Load(object sender, EventArgs e)
        {
            this.BackColor = System.Drawing.Color.FromArgb(235, 225, 205); LoadOrders();
            dataGridView1.BackgroundColor = System.Drawing.Color.FromArgb(250, 248, 240);
            dataGridView1.BorderStyle = BorderStyle.None;
            button1.BackColor = System.Drawing.Color.MintCream;
            btnDeleteOrder.BackColor = System.Drawing.Color.MintCream;
            btnUpdateOrder.BackColor = System.Drawing.Color.MintCream;

        }

            
        private void LoadOrders()
        {
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();

                string query = "SELECT * FROM cafe_orders";

                MySqlDataAdapter da = new MySqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dataGridView1.DataSource = dt;
            }
        }

        private void btnDeleteOrder_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Select an order.");
                return;
            }

            int id = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["order_id"].Value);

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();

                string query = "DELETE FROM cafe_orders WHERE order_id=@id";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Deleted.");
            LoadOrders();
        }

        private void btnUpdateOrder_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Select an order.");
                return;
            }

            DataGridViewRow row = dataGridView1.SelectedRows[0];

            int id = Convert.ToInt32(row.Cells["order_id"].Value);

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();

                string query = @"UPDATE cafe_orders SET
                    customer_name=@name,
                    tea=@tea,
                    coffee=@coffee,
                    extra=@extra,
                    note_text=@note,
                    total_price=@total
                    WHERE order_id=@id";

                MySqlCommand cmd = new MySqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@name", row.Cells["customer_name"].Value);
                cmd.Parameters.AddWithValue("@tea", row.Cells["tea"].Value);
                cmd.Parameters.AddWithValue("@coffee", row.Cells["coffee"].Value);
                cmd.Parameters.AddWithValue("@extra", row.Cells["extra"].Value);
                cmd.Parameters.AddWithValue("@note", row.Cells["note_text"].Value);
                cmd.Parameters.AddWithValue("@total", row.Cells["total_price"].Value);
                cmd.Parameters.AddWithValue("@id", id);

                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Updated.");
            LoadOrders();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form x= new CafeManagementLogin();
            x.Show();
            this.Hide();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            
        }
    }
}