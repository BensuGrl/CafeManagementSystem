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
    public partial class CafeManagementLogin : Form
    {
        public CafeManagementLogin()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            CreateOrder mainForm = new CreateOrder();
            mainForm.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            OrderManagement mainForm = new OrderManagement();
            mainForm.Show();
            this.Hide();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            DailyReport mainForm = new DailyReport();
            mainForm.Show();
            this.Hide();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            this.BackColor = Color.FromArgb(235, 225, 205);
            button1.BackColor = Color.MintCream;
            button2.BackColor = Color.MintCream;
            button3.BackColor = Color.MintCream;

        }
    }
}
