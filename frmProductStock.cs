using Microsoft.Extensions.Configuration;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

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

            this.Load += frmProductStock_Load;
        }

        // =========================
        // FORM LOAD
        // =========================
        private void frmProductStock_Load(object sender, EventArgs e)
        {
            LoadProducts();

            dataGridView1.CellPainting += dataGridView1_CellPainting;
            dataGridView1.CellClick += dataGridView1_CellClick;

            // FIX: Grid2 behaves like Grid1
            dataGridView2.CellClick += dataGridView2_CellClick;
            dataGridView2.CellMouseDown += dataGridView2_CellMouseDown;

            SetupGrid1();
        }

        // =========================
        // LOAD PRODUCTS
        // =========================
        private void LoadProducts()
        {
            DataTable dt = _db.GetProducts();

            if (dt == null || dt.Rows.Count == 0)
            {
                ShowEmptyGrid(dataGridView1, "NO RECORDS FOUND");
                return;
            }

            dataGridView1.DataSource = dt;

            if (dataGridView1.Columns.Contains("reorderlevel"))
                dataGridView1.Columns["reorderlevel"].HeaderText = "LIMIT";

            if (dataGridView1.Columns.Contains("unitprice"))
                dataGridView1.Columns["unitprice"].HeaderText = "PRICE";

            if (dataGridView1.Columns.Contains("stockstatus"))
                dataGridView1.Columns["stockstatus"].HeaderText = "INSTOCK";

            MakeHeadersUpperCase(dataGridView1);
        }

        // =========================
        // GRID 1 SETUP
        // =========================
        private void SetupGrid1()
        {
            if (dataGridView1.Columns.Count == 0) return;

            dataGridView1.BackgroundColor = Color.FromArgb(25, 25, 25);
            dataGridView1.BorderStyle = BorderStyle.None;
            dataGridView1.GridColor = Color.FromArgb(50, 50, 50);

            dataGridView1.EnableHeadersVisualStyles = false;

            dataGridView1.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(35, 35, 35);
            dataGridView1.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dataGridView1.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI Semibold", 10, FontStyle.Bold);

            dataGridView1.ColumnHeadersHeight = 40;

            dataGridView1.DefaultCellStyle.BackColor = Color.FromArgb(30, 30, 30);
            dataGridView1.DefaultCellStyle.ForeColor = Color.Gainsboro;
            dataGridView1.DefaultCellStyle.SelectionBackColor = Color.Gainsboro;
            dataGridView1.DefaultCellStyle.SelectionForeColor = Color.Black;

            dataGridView1.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(40, 40, 40);

            dataGridView1.RowHeadersVisible = false;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.MultiSelect = false;
            dataGridView1.ReadOnly = true;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToResizeRows = false;

            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;

            if (dataGridView1.Columns.Contains("productid"))
                dataGridView1.Columns["productid"].Visible = false;
        }

        // =========================
        // PRODUCT CLICK
        // =========================
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var cell = dataGridView1.Rows[e.RowIndex].Cells["productid"];
            if (cell?.Value == null) return;

            if (int.TryParse(cell.Value.ToString(), out int productId))
            {
                LoadStockHistory(productId);
            }
        }

        // =========================
        // GRID2 CLICK (FIXED BEHAVIOR LIKE GRID1)
        // =========================
        private void dataGridView2_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            SelectGrid2Row(e.RowIndex);
        }

        

        private void dataGridView2_CellMouseDown(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.RowIndex < 0) return;

            dataGridView2.ClearSelection();
            dataGridView2.Rows[e.RowIndex].Selected = true;

            foreach (DataGridViewCell cell in dataGridView2.Rows[e.RowIndex].Cells)
            {
                if (cell.Visible)
                {
                    dataGridView2.CurrentCell = cell;
                    break;
                }
            }
        }

        private void SelectGrid2Row(int rowIndex)
        {
            dataGridView2.ClearSelection();
            dataGridView2.Rows[rowIndex].Selected = true;

            // find first visible column
            foreach (DataGridViewCell cell in dataGridView2.Rows[rowIndex].Cells)
            {
                if (cell.Visible)
                {
                    dataGridView2.CurrentCell = cell;
                    break;
                }
            }
        }

        // =========================
        // LOAD STOCK HISTORY
        // =========================
        private void LoadStockHistory(int productId)
        {
            DataTable dt = _db.GetStockHistory(productId);

            if (dt == null || dt.Rows.Count == 0)
            {
                ShowEmptyGrid(dataGridView2, "NO RECORDS FOUND");
                return;
            }

            dataGridView2.DataSource = null;

            dataGridView2.AutoGenerateColumns = true;
            dataGridView2.DataSource = dt;

            ApplyGrid2Theme();

            // =========================
            // FORCE SCROLL BEHAVIOR
            // =========================
            dataGridView2.ScrollBars = ScrollBars.Both;
            dataGridView2.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells;
            dataGridView2.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;

            // =========================
            // HIDE UNNECESSARY COLUMNS
            // =========================
            if (dataGridView2.Columns.Contains("movementid"))
                dataGridView2.Columns["movementid"].Visible = false;

            if (dataGridView2.Columns.Contains("productname"))
                dataGridView2.Columns["productname"].Visible = false;

            if (dataGridView2.Columns.Contains("createdby"))
                dataGridView2.Columns["createdby"].Visible = false;

            if (dataGridView2.Columns.Contains("remarks"))
                dataGridView2.Columns["remarks"].Visible = false;

            // =========================
            // FIX HEADER NAME
            // =========================
            if (dataGridView2.Columns.Contains("movementtype"))
                dataGridView2.Columns["movementtype"].HeaderText = "TYPE";

            MakeHeadersUpperCase(dataGridView2);

            // =========================
            // SAFE SELECTION RESET
            // =========================
            dataGridView2.ClearSelection();

            // =========================
            // FORCE ROW CLICK BEHAVIOR READY
            // =========================
            dataGridView2.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView2.MultiSelect = false;
            dataGridView2.ReadOnly = true;
        }



        // =========================
        // GRID 2 THEME
        // =========================
        private void ApplyGrid2Theme()
        {
            dataGridView2.BackgroundColor = Color.FromArgb(25, 25, 25);
            dataGridView2.BorderStyle = BorderStyle.None;
            dataGridView2.GridColor = Color.FromArgb(50, 50, 50);

            dataGridView2.EnableHeadersVisualStyles = false;

            dataGridView2.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(35, 35, 35);
            dataGridView2.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dataGridView2.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI Semibold", 10, FontStyle.Bold);

            dataGridView2.ColumnHeadersHeight = 40;

            dataGridView2.DefaultCellStyle.BackColor = Color.FromArgb(30, 30, 30);
            dataGridView2.DefaultCellStyle.ForeColor = Color.Gainsboro;
            dataGridView2.DefaultCellStyle.SelectionBackColor = Color.Gainsboro;
            dataGridView2.DefaultCellStyle.SelectionForeColor = Color.Black;

            dataGridView2.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(40, 40, 40);

            dataGridView2.RowHeadersVisible = false;
            dataGridView2.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView2.MultiSelect = false;
            dataGridView2.ReadOnly = true;
            dataGridView2.AllowUserToAddRows = false;
            dataGridView2.AllowUserToResizeRows = false;
        }

        // =========================
        // HEADERS TO UPPERCASE
        // =========================
        private void MakeHeadersUpperCase(DataGridView dgv)
        {
            foreach (DataGridViewColumn col in dgv.Columns)
            {
                if (col.HeaderText != null)
                    col.HeaderText = col.HeaderText.ToUpper();
            }
        }

        // =========================
        // STATUS DOT
        // =========================
        private void dataGridView1_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0) return;

            if (dataGridView1.Columns[e.ColumnIndex].Name == "status")
            {
                e.PaintBackground(e.CellBounds, true);

                string value = e.FormattedValue?.ToString()?.ToLower();

                Color dotColor = Color.Gray;

                if (value == "active")
                    dotColor = Color.LimeGreen;
                else if (value == "inactive")
                    dotColor = Color.Red;

                int size = 12;

                int x = e.CellBounds.X + (e.CellBounds.Width - size) / 2;
                int y = e.CellBounds.Y + (e.CellBounds.Height - size) / 2;

                using (Brush brush = new SolidBrush(dotColor))
                {
                    e.Graphics.SmoothingMode =
                        System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

                    e.Graphics.FillEllipse(brush, x, y, size, size);
                }

                using (Pen pen = new Pen(Color.Black, 1))
                {
                    e.Graphics.DrawEllipse(pen, x, y, size, size);
                }

                e.Handled = true;
            }
        }

        // =========================
        // EMPTY GRID (ONLY ONE VERSION)
        // =========================
        private void ShowEmptyGrid(DataGridView dgv, string message)
        {
            dgv.DataSource = null;
            dgv.Rows.Clear();
            dgv.Columns.Clear();

            dgv.AutoGenerateColumns = false;

            dgv.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "empty",
                HeaderText = "",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });

            dgv.Rows.Add(message);

            dgv.Rows[0].DefaultCellStyle.ForeColor = Color.Gray;
            dgv.Rows[0].DefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Italic);
            dgv.Rows[0].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            dgv.ClearSelection();
            dgv.Enabled = false;
        }
    }
}