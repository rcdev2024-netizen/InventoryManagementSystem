using Microsoft.Extensions.Configuration;
using static System.Windows.Forms.DataFormats;
using Microsoft.Data.SqlClient;
namespace InventoryManagementSystem
{

    public partial class frmMain : Form
    {
        private readonly IConfiguration _config;

        private void TestConnection()
        {
            string connStr = _config.GetConnectionString("InventoryDB");

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                try
                {
                    conn.Open();
                    MessageBox.Show("Connection successful!");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Connection failed: " + ex.Message);
                }
            }
        }
        public frmMain(IConfiguration config)
        {
            InitializeComponent();
            _config = config;
        }

    
        private void OpenForm(Form form)
        {
            foreach (Form f in this.MdiChildren)
            {
                if (f.GetType() == form.GetType())
                {
                    f.Activate();
                    return;
                }
            }

            form.MdiParent = this;
            form.Show();
        }
    
        

        private void FormMain_Load(object sender, EventArgs e)
        {
            //string conn = _config.GetConnectionString("InventoryDB");
            //MessageBox.Show(conn);
            TestConnection();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click_1(object sender, EventArgs e)
        {

        }

        private void dashboardToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenForm(new frmDashboard());
        }
    }
}
