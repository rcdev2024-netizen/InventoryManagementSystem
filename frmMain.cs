using Microsoft.Extensions.Configuration;
using static System.Windows.Forms.DataFormats;

namespace InventoryManagementSystem
{

    public partial class frmMain : Form
    {
        private readonly IConfiguration _config;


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

            this.IsMdiContainer = true;


        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click_1(object sender, EventArgs e)
        {

        }

        private void dashboardToolStripMenuItem_Click(object sender, EventArgs e)
        {


        }

        private void productsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenForm(new frmProductStock(_config));
        }
    }
}
