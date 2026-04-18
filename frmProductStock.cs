using Microsoft.Extensions.Configuration;

namespace InventoryManagementSystem
{
    public partial class frmProductStock : Form
    {
        private readonly IConfiguration _config;
        private cnSettings _db;

        public frmProductStock(IConfiguration config)
        {
            InitializeComponent();
            _config = config;
            _db = new cnSettings(_config);
        }

        private void frmDashboard_Load(object sender, EventArgs e)
        {
            dataGridView1.DataSource = _db.GetProducts();

            // =========================
            // BASIC GRID SETUP
            // =========================
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.MultiSelect = false;
            dataGridView1.ReadOnly = true;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToResizeRows = false;

            dataGridView1.BorderStyle = BorderStyle.None;
            dataGridView1.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridView1.GridColor = Color.FromArgb(235, 235, 235);

            // =========================
            // HEADER STYLE (CLEAN DARK)
            // =========================
            dataGridView1.EnableHeadersVisualStyles = false;
            dataGridView1.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridView1.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(30, 30, 30);
            dataGridView1.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dataGridView1.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 11);
            dataGridView1.ColumnHeadersHeight = 40;

            // =========================
            // ROW STYLE
            // =========================
            dataGridView1.DefaultCellStyle.Font = new Font("Segoe UI", 10);
            dataGridView1.DefaultCellStyle.BackColor = Color.White;
            dataGridView1.DefaultCellStyle.ForeColor = Color.FromArgb(50, 50, 50);

            dataGridView1.DefaultCellStyle.SelectionForeColor = Color.Black;

            dataGridView1.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 248, 248);
            dataGridView1.RowTemplate.Height = 35;

            // =========================
            // COLUMN SETUP (BASED ON SP)
            // =========================

            // Hide ID (internal use only)
            dataGridView1.Columns["productid"].Visible = false;

            // Rename headers
            dataGridView1.Columns["productname"].HeaderText = "Product";
            dataGridView1.Columns["category"].HeaderText = "Category";
            dataGridView1.Columns["suppliername"].HeaderText = "Supplier";
            dataGridView1.Columns["sku"].HeaderText = "SKU";
            dataGridView1.Columns["unitprice"].HeaderText = "Price";
            dataGridView1.Columns["stock"].HeaderText = "Stock";
            dataGridView1.Columns["reorderlevel"].HeaderText = "Restock Limit";
            dataGridView1.Columns["stockstatus"].HeaderText = "Status";
            dataGridView1.Columns["status"].HeaderText = "Active";

            // =========================
            // FORMATTING
            // =========================
            dataGridView1.Columns["unitprice"].DefaultCellStyle.Format = "₱#,##0.00";

            dataGridView1.Columns["unitprice"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleRight;

            dataGridView1.Columns["stock"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;

            dataGridView1.Columns["reorderlevel"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;

            // =========================
            // CONDITIONAL FORMATTING
            // =========================
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                int stock = Convert.ToInt32(row.Cells["stock"].Value);
                int limit = Convert.ToInt32(row.Cells["reorderlevel"].Value);

                if (stock == 0)
                {
                    row.DefaultCellStyle.BackColor = Color.FromArgb(255, 235, 235);
                    row.DefaultCellStyle.ForeColor = Color.FromArgb(150, 0, 0);
                }
                else if (stock <= limit)
                {
                    row.DefaultCellStyle.BackColor = Color.FromArgb(255, 248, 220);
                }
            }

            // =========================
            // FIX HEADER SELECTION BUG
            // =========================
            dataGridView1.ColumnHeadersDefaultCellStyle.SelectionBackColor =
                dataGridView1.ColumnHeadersDefaultCellStyle.BackColor;

            dataGridView1.ColumnHeadersDefaultCellStyle.SelectionForeColor =
                dataGridView1.ColumnHeadersDefaultCellStyle.ForeColor;

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }
    }
}