namespace CafeManagementSystem
{
    partial class  CreateOrder
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.Label lblTea;
        private System.Windows.Forms.Label lblCoffee;
        private System.Windows.Forms.Label lblExtra;
        private System.Windows.Forms.Label lblNote;
        private System.Windows.Forms.Label lblTotalText;
        private System.Windows.Forms.Label lblTotal;

        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.TextBox txtNote;

        private System.Windows.Forms.ComboBox cmbTea;
        private System.Windows.Forms.ComboBox cmbCoffee;
        private System.Windows.Forms.ComboBox cmbExtra;

        private System.Windows.Forms.Button btnAdd;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblName = new System.Windows.Forms.Label();
            this.lblTea = new System.Windows.Forms.Label();
            this.lblCoffee = new System.Windows.Forms.Label();
            this.lblExtra = new System.Windows.Forms.Label();
            this.lblNote = new System.Windows.Forms.Label();
            this.lblTotalText = new System.Windows.Forms.Label();
            this.lblTotal = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.txtNote = new System.Windows.Forms.TextBox();
            this.cmbTea = new System.Windows.Forms.ComboBox();
            this.cmbCoffee = new System.Windows.Forms.ComboBox();
            this.cmbExtra = new System.Windows.Forms.ComboBox();
            this.btnAdd = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblName.Location = new System.Drawing.Point(40, 35);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(48, 16);
            this.lblName.TabIndex = 0;
            this.lblName.Text = "Name";
            // 
            // lblTea
            // 
            this.lblTea.AutoSize = true;
            this.lblTea.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblTea.Location = new System.Drawing.Point(40, 85);
            this.lblTea.Name = "lblTea";
            this.lblTea.Size = new System.Drawing.Size(43, 16);
            this.lblTea.TabIndex = 2;
            this.lblTea.Text = "Teas";
            // 
            // lblCoffee
            // 
            this.lblCoffee.AutoSize = true;
            this.lblCoffee.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblCoffee.Location = new System.Drawing.Point(40, 130);
            this.lblCoffee.Name = "lblCoffee";
            this.lblCoffee.Size = new System.Drawing.Size(60, 16);
            this.lblCoffee.TabIndex = 5;
            this.lblCoffee.Text = "Coffees";
            // 
            // lblExtra
            // 
            this.lblExtra.AutoSize = true;
            this.lblExtra.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblExtra.Location = new System.Drawing.Point(40, 220);
            this.lblExtra.Name = "lblExtra";
            this.lblExtra.Size = new System.Drawing.Size(50, 16);
            this.lblExtra.TabIndex = 8;
            this.lblExtra.Text = "Extras";
            // 
            // lblNote
            // 
            this.lblNote.AutoSize = true;
            this.lblNote.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblNote.Location = new System.Drawing.Point(40, 295);
            this.lblNote.Name = "lblNote";
            this.lblNote.Size = new System.Drawing.Size(48, 16);
            this.lblNote.TabIndex = 11;
            this.lblNote.Text = "Notes";
            // 
            // lblTotalText
            // 
            this.lblTotalText.AutoSize = true;
            this.lblTotalText.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblTotalText.Location = new System.Drawing.Point(40, 360);
            this.lblTotalText.Name = "lblTotalText";
            this.lblTotalText.Size = new System.Drawing.Size(83, 16);
            this.lblTotalText.TabIndex = 14;
            this.lblTotalText.Text = "Total Price";
            // 
            // lblTotal
            // 
            this.lblTotal.AutoSize = true;
            this.lblTotal.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblTotal.Location = new System.Drawing.Point(182, 360);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(37, 16);
            this.lblTotal.TabIndex = 15;
            this.lblTotal.Text = "0 TL";
            // 
            // txtName
            // 
            this.txtName.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtName.Location = new System.Drawing.Point(120, 32);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(160, 22);
            this.txtName.TabIndex = 1;
            // 
            // txtNote
            // 
            this.txtNote.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtNote.Location = new System.Drawing.Point(120, 292);
            this.txtNote.Name = "txtNote";
            this.txtNote.Size = new System.Drawing.Size(160, 22);
            this.txtNote.TabIndex = 13;
            // 
            // cmbTea
            // 
            this.cmbTea.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTea.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.cmbTea.Location = new System.Drawing.Point(120, 82);
            this.cmbTea.Name = "cmbTea";
            this.cmbTea.Size = new System.Drawing.Size(160, 24);
            this.cmbTea.TabIndex = 4;
            // 
            // cmbCoffee
            // 
            this.cmbCoffee.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCoffee.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.cmbCoffee.Location = new System.Drawing.Point(120, 127);
            this.cmbCoffee.Name = "cmbCoffee";
            this.cmbCoffee.Size = new System.Drawing.Size(160, 24);
            this.cmbCoffee.TabIndex = 7;
            // 
            // cmbExtra
            // 
            this.cmbExtra.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbExtra.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.cmbExtra.Location = new System.Drawing.Point(120, 217);
            this.cmbExtra.Name = "cmbExtra";
            this.cmbExtra.Size = new System.Drawing.Size(160, 24);
            this.cmbExtra.TabIndex = 10;
            // 
            // btnAdd
            // 
            this.btnAdd.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnAdd.Location = new System.Drawing.Point(12, 410);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(160, 35);
            this.btnAdd.TabIndex = 16;
            this.btnAdd.Text = "Add";
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // button1
            // 
            this.button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.button1.Location = new System.Drawing.Point(206, 410);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(102, 35);
            this.button1.TabIndex = 17;
            this.button1.Text = "Back";
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // CreateOrder
            // 
            this.ClientSize = new System.Drawing.Size(352, 489);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.lblName);
            this.Controls.Add(this.txtName);
            this.Controls.Add(this.lblTea);
            this.Controls.Add(this.cmbTea);
            this.Controls.Add(this.lblCoffee);
            this.Controls.Add(this.cmbCoffee);
            this.Controls.Add(this.lblExtra);
            this.Controls.Add(this.cmbExtra);
            this.Controls.Add(this.lblNote);
            this.Controls.Add(this.txtNote);
            this.Controls.Add(this.lblTotalText);
            this.Controls.Add(this.lblTotal);
            this.Controls.Add(this.btnAdd);
            this.Name = "CreateOrder";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Create Order";
            this.Load += new System.EventHandler(this.Form2_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private System.Windows.Forms.Button button1;
    }
}