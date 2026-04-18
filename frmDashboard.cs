using Microsoft.Extensions.Configuration;

namespace InventoryManagementSystem
{
    public partial class frmDashboard : Form
    {
        private readonly IConfiguration _config;
        private cnSettings _db;

        public frmDashboard(IConfiguration config)
        {
            InitializeComponent();
            _config = config;
            _db = new cnSettings(_config);
        }

        private void frmDashboard_Load(object sender, EventArgs e)
        {
            // Test connection
            if (_db.TestConnection(out string msg))
                MessageBox.Show(msg);
            else
                MessageBox.Show("Error: " + msg);

            // Load stock into grid (if you have one)
            dataGridView1.DataSource = _db.GetStock();
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.MultiSelect = false;
            dataGridView1.ReadOnly = true;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToResizeRows = false;
            dataGridView1.BorderStyle = BorderStyle.None;

            dataGridView1.EnableHeadersVisualStyles = false;
            dataGridView1.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(45, 45, 48);
            dataGridView1.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dataGridView1.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);

            dataGridView1.DefaultCellStyle.Font = new Font("Segoe UI", 10);
            dataGridView1.DefaultCellStyle.SelectionBackColor = Color.FromArgb(0, 120, 215);
            dataGridView1.DefaultCellStyle.SelectionForeColor = Color.White;

            dataGridView1.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(240, 240, 240);

            dataGridView1.Columns["productid"].HeaderText = "ID";
            dataGridView1.Columns["productname"].HeaderText = "Product";
            dataGridView1.Columns["quantity"].HeaderText = "Stock";
            dataGridView1.Columns["lastupdated"].HeaderText = "Last Updated";
            dataGridView1.Columns["lastupdated"].DefaultCellStyle.Format = "MMM dd, yyyy hh:mm tt";

            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                int qty = Convert.ToInt32(row.Cells["quantity"].Value);

                if (qty == 0)
                {
                    row.DefaultCellStyle.BackColor = Color.LightCoral;
                }
                else if (qty < 10)
                {
                    row.DefaultCellStyle.BackColor = Color.Khaki;
                }
            }

            dataGridView1.Columns["productid"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridView1.Columns["quantity"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            dataGridView1.Columns["productid"].Visible = false;

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}