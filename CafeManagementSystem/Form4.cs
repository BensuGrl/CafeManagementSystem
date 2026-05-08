using ClosedXML.Excel;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CafeManagementSystem
{

    public partial class DailyReport : Form
    {
        string connectionString = "Server=localhost;Database=cafedb;Uid=root;Pwd=WinziundZinzi61!;";
        public DailyReport()
        {
            
            InitializeComponent();
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblInfo);
            this.Controls.Add(this.btnLoadToday);
            this.Controls.Add(this.btnExportExcel);
            this.Controls.Add(this.dataGridView1);
            dataGridView1.ReadOnly = true;// Sadece okunabilir yap 
        }

        private void Form4_Load(object sender, EventArgs e)
        {
            this.BackColor = System.Drawing.Color.FromArgb(235, 225, 205);
            dataGridView1.BackgroundColor = System.Drawing.Color.FromArgb(250, 248, 240);
            dataGridView1.BorderStyle = BorderStyle.None;
            btnExportExcel.BackColor = System.Drawing.Color.MintCream;
            btnLoadToday.BackColor = System.Drawing.Color.MintCream;
            button1.BackColor = System.Drawing.Color.MintCream;

            btnLoadToday.FlatStyle = FlatStyle.Flat;
            btnExportExcel.FlatStyle = FlatStyle.Flat;
            button1.FlatStyle = FlatStyle.Flat;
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

       
            private void btnLoadToday_Click(object sender, EventArgs e)
        {
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();

                string query = @"
        SELECT * FROM cafe_orders
        WHERE DATE(order_date) = CURDATE()";

                MySqlDataAdapter da = new MySqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dataGridView1.DataSource = dt;
            }
        

        }

        private void btnExportExcel_Click(object sender, EventArgs e)
        {
            if (dataGridView1.Rows.Count == 0)
            {
                MessageBox.Show("No data to export.");
                return;
            }

            XLWorkbook wb = new XLWorkbook();
            var ws = wb.Worksheets.Add("Daily Report");

            // Başlık
            ws.Cell(1, 1).Value = "Daily Sales Report";
            ws.Cell(1, 1).Style.Font.Bold = true;
            ws.Cell(1, 1).Style.Font.FontSize = 16;

            // Tarih
            ws.Cell(2, 1).Value = "Date:";
            ws.Cell(2, 2).Value = DateTime.Now.ToString("dd.MM.yyyy");

            // Header
            for (int i = 0; i < dataGridView1.Columns.Count; i++)
            {
                ws.Cell(4, i + 1).Value = dataGridView1.Columns[i].HeaderText;
                ws.Cell(4, i + 1).Style.Font.Bold = true;
            }

            // Data
            for (int i = 0; i < dataGridView1.Rows.Count; i++)
            {
                if (!dataGridView1.Rows[i].IsNewRow)
                {
                    for (int j = 0; j < dataGridView1.Columns.Count; j++)
                    {
                        ws.Cell(i + 5, j + 1).Value =
                            dataGridView1.Rows[i].Cells[j].Value?.ToString();
                    }
                }
            }

            // Toplam ciro
            int total = 0;

            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (!row.IsNewRow && row.Cells["total_price"].Value != null)
                {
                    total += Convert.ToInt32(row.Cells["total_price"].Value);
                }
            }

            int totalRow = dataGridView1.Rows.Count + 6;
            ws.Cell(totalRow, 1).Value = "Total Revenue:";
            ws.Cell(totalRow, 2).Value = total + " TL";
            ws.Cell(totalRow, 1).Style.Font.Bold = true;
            ws.Cell(totalRow, 2).Style.Font.Bold = true;

            ws.Columns().AdjustToContents();

            string fileName = DateTime.Now.ToString("dd.MM.yyyy") + "_Report.xlsx";
            string path = Environment.GetFolderPath(Environment.SpecialFolder.Desktop)
                          + "\\" + fileName;

            wb.SaveAs(path);

            MessageBox.Show("Excel report created:\n" + path);
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            dataGridView1.BackgroundColor = System.Drawing.Color.FromArgb(250, 248, 240);
            dataGridView1.BorderStyle = BorderStyle.None;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form x= new CafeManagementLogin();
            x.Show();
            this.Hide();
        }
    }
}
