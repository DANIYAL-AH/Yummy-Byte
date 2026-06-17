using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Yummy_byte
{
    public partial class DeliveryPartnerDashboard : Form
    {
        //private int ID;
        public DeliveryPartnerDashboard(int ID)
        {
            InitializeComponent();
            Deliverypartner uc = new Deliverypartner(ID);
            LoadUserControl(uc);

        }

        private void DeliveryPartnerDashboard_Load(object sender, EventArgs e)
        {

        }
        private void LoadUserControl(UserControl uc)
        {
            pnlMainContent.Controls.Clear();
            uc.Dock = DockStyle.Fill;
            pnlMainContent.Controls.Add(uc);
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            Login login = new Login();
            login.Show();
            this.Close();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void btnViewDishes_Click(object sender, EventArgs e)
        {

        }

        private void btnFeedback_Click(object sender, EventArgs e)
        {

        }

        private void btnOrders_Click(object sender, EventArgs e)
        {

        }

        private void btnStaff_Click(object sender, EventArgs e)
        {

        }

        private void btnDeliveryPartners_Click(object sender, EventArgs e)
        {

        }

        private void Profilebtn_Click(object sender, EventArgs e)
        {

        }

        private void pnlSide_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void pnlMainContent_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
