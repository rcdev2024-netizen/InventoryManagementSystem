namespace InventoryManagementSystem
{
    partial class frmProductStock
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmProductStock));
            dataGridView1 = new DataGridView();
            groupBox1 = new GroupBox();
            label1 = new Label();
            groupBox2 = new GroupBox();
            button7 = new Button();
            button6 = new Button();
            button5 = new Button();
            button4 = new Button();
            button3 = new Button();
            button2 = new Button();
            label2 = new Label();
            groupBox3 = new GroupBox();
            comboBox1 = new ComboBox();
            textBox1 = new TextBox();
            button1 = new Button();
            groupBox4 = new GroupBox();
            label3 = new Label();
            dataGridView2 = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            groupBox4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView2).BeginInit();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.BackgroundColor = Color.FromArgb(64, 64, 64);
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(9, 22);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(836, 510);
            dataGridView1.TabIndex = 17;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(dataGridView1);
            groupBox1.FlatStyle = FlatStyle.Flat;
            groupBox1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            groupBox1.ForeColor = Color.FloralWhite;
            groupBox1.Location = new Point(137, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(854, 557);
            groupBox1.TabIndex = 18;
            groupBox1.TabStop = false;
            groupBox1.Text = "PRODUCT LIST";
            groupBox1.Enter += groupBox1_Enter;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9F);
            label1.ForeColor = Color.FloralWhite;
            label1.Location = new Point(738, 535);
            label1.Name = "label1";
            label1.Size = new Size(106, 15);
            label1.TabIndex = 23;
            label1.Text = "Total Products: 107";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(button7);
            groupBox2.Controls.Add(button6);
            groupBox2.Controls.Add(button5);
            groupBox2.Controls.Add(button4);
            groupBox2.Controls.Add(button3);
            groupBox2.Controls.Add(button2);
            groupBox2.Controls.Add(label2);
            groupBox2.FlatStyle = FlatStyle.Flat;
            groupBox2.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            groupBox2.ForeColor = Color.FloralWhite;
            groupBox2.Location = new Point(11, 12);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(120, 557);
            groupBox2.TabIndex = 24;
            groupBox2.TabStop = false;
            groupBox2.Text = "MENU OPTIONS";
            groupBox2.Enter += groupBox2_Enter;
            // 
            // button7
            // 
            button7.BackColor = Color.FromArgb(64, 64, 64);
            button7.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            button7.ForeColor = Color.GhostWhite;
            button7.Image = (Image)resources.GetObject("button7.Image");
            button7.Location = new Point(16, 452);
            button7.Name = "button7";
            button7.Size = new Size(87, 80);
            button7.TabIndex = 41;
            button7.Text = "&CLOSE";
            button7.TextAlign = ContentAlignment.BottomCenter;
            button7.UseVisualStyleBackColor = false;
            // 
            // button6
            // 
            button6.BackColor = Color.FromArgb(64, 64, 64);
            button6.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            button6.ForeColor = Color.GhostWhite;
            button6.Image = (Image)resources.GetObject("button6.Image");
            button6.Location = new Point(16, 366);
            button6.Name = "button6";
            button6.Size = new Size(87, 80);
            button6.TabIndex = 40;
            button6.Text = "&REFRESH";
            button6.TextAlign = ContentAlignment.BottomCenter;
            button6.UseVisualStyleBackColor = false;
            // 
            // button5
            // 
            button5.BackColor = Color.FromArgb(64, 64, 64);
            button5.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            button5.ForeColor = Color.GhostWhite;
            button5.Image = (Image)resources.GetObject("button5.Image");
            button5.Location = new Point(16, 280);
            button5.Name = "button5";
            button5.Size = new Size(87, 80);
            button5.TabIndex = 39;
            button5.Text = "&STOCKS";
            button5.TextAlign = ContentAlignment.BottomCenter;
            button5.UseVisualStyleBackColor = false;
            // 
            // button4
            // 
            button4.BackColor = Color.FromArgb(64, 64, 64);
            button4.BackgroundImage = (Image)resources.GetObject("button4.BackgroundImage");
            button4.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            button4.ForeColor = Color.GhostWhite;
            button4.Image = (Image)resources.GetObject("button4.Image");
            button4.Location = new Point(16, 22);
            button4.Name = "button4";
            button4.Size = new Size(87, 80);
            button4.TabIndex = 38;
            button4.Text = "&PRODUCTS";
            button4.TextAlign = ContentAlignment.BottomCenter;
            button4.UseVisualStyleBackColor = false;
            // 
            // button3
            // 
            button3.BackColor = Color.FromArgb(64, 64, 64);
            button3.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            button3.ForeColor = Color.GhostWhite;
            button3.Image = (Image)resources.GetObject("button3.Image");
            button3.Location = new Point(16, 108);
            button3.Name = "button3";
            button3.Size = new Size(87, 80);
            button3.TabIndex = 37;
            button3.Text = "&SUPPLIER";
            button3.TextAlign = ContentAlignment.BottomCenter;
            button3.UseVisualStyleBackColor = false;
            // 
            // button2
            // 
            button2.BackColor = Color.FromArgb(64, 64, 64);
            button2.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            button2.ForeColor = Color.GhostWhite;
            button2.Image = (Image)resources.GetObject("button2.Image");
            button2.Location = new Point(16, 194);
            button2.Name = "button2";
            button2.Size = new Size(87, 80);
            button2.TabIndex = 36;
            button2.Text = "&CATERGORY";
            button2.TextAlign = ContentAlignment.BottomCenter;
            button2.UseVisualStyleBackColor = false;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(824, 581);
            label2.Name = "label2";
            label2.Size = new Size(113, 15);
            label2.TabIndex = 23;
            label2.Text = "Total Products: 107";
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(comboBox1);
            groupBox3.Controls.Add(textBox1);
            groupBox3.Controls.Add(button1);
            groupBox3.FlatStyle = FlatStyle.Flat;
            groupBox3.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            groupBox3.ForeColor = Color.FloralWhite;
            groupBox3.Location = new Point(997, 12);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(290, 130);
            groupBox3.TabIndex = 24;
            groupBox3.TabStop = false;
            groupBox3.Text = "SEARCH ITEM";
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(12, 54);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(269, 23);
            comboBox1.TabIndex = 33;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(12, 25);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(269, 23);
            textBox1.TabIndex = 31;
            // 
            // button1
            // 
            button1.ForeColor = Color.DimGray;
            button1.Location = new Point(12, 83);
            button1.Name = "button1";
            button1.Size = new Size(269, 26);
            button1.TabIndex = 32;
            button1.Text = "&SEARCH";
            button1.UseVisualStyleBackColor = true;
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(label3);
            groupBox4.Controls.Add(dataGridView2);
            groupBox4.FlatStyle = FlatStyle.Flat;
            groupBox4.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            groupBox4.ForeColor = Color.FloralWhite;
            groupBox4.Location = new Point(997, 148);
            groupBox4.Name = "groupBox4";
            groupBox4.Size = new Size(290, 421);
            groupBox4.TabIndex = 34;
            groupBox4.TabStop = false;
            groupBox4.Text = "ITEM HISTORY";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9F);
            label3.ForeColor = Color.FloralWhite;
            label3.Location = new Point(178, 399);
            label3.Name = "label3";
            label3.Size = new Size(106, 15);
            label3.TabIndex = 24;
            label3.Text = "Total Products: 107";
            // 
            // dataGridView2
            // 
            dataGridView2.BackgroundColor = Color.FromArgb(64, 64, 64);
            dataGridView2.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView2.Location = new Point(8, 22);
            dataGridView2.Name = "dataGridView2";
            dataGridView2.Size = new Size(276, 374);
            dataGridView2.TabIndex = 19;
            // 
            // frmProductStock
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSizeMode = AutoSizeMode.GrowAndShrink;
            BackColor = Color.FromArgb(64, 64, 64);
            ClientSize = new Size(1301, 578);
            ControlBox = false;
            Controls.Add(groupBox4);
            Controls.Add(groupBox3);
            Controls.Add(groupBox1);
            Controls.Add(groupBox2);
            FormBorderStyle = FormBorderStyle.None;
            ImeMode = ImeMode.Off;
            MdiChildrenMinimizedAnchorBottom = false;
            MinimizeBox = false;
            Name = "frmProductStock";
            StartPosition = FormStartPosition.CenterScreen;
            Load += frmProductStock_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            groupBox4.ResumeLayout(false);
            groupBox4.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView2).EndInit();
            ResumeLayout(false);
        }
        private void groupBox1_Enter(object sender, EventArgs e)
        {
            // intentionally empty
        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {
            // intentionally empty
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // intentionally empty
        }

        #endregion

        private DataGridView dataGridView1;
        private GroupBox groupBox1;
        private Label label1;
        private GroupBox groupBox2;
        private Label label2;
        private Button button4;
        private Button button3;
        private Button button2;
        private Button button5;
        private Button button7;
        private Button button6;
        private GroupBox groupBox3;
        private ComboBox comboBox1;
        private TextBox textBox1;
        private Button button1;
        private GroupBox groupBox4;
        private Label label3;
        private DataGridView dataGridView2;
    }

}