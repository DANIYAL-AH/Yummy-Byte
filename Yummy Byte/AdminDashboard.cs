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
    public partial class AdminDashboard : Form
    {
        public AdminDashboard()
        {
            InitializeComponent();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            Login login = new Login();
            login.Show();
            this.Close();
        }
        private void LoadUserControl(UserControl uc)
        {
            pnlMainContent.Controls.Clear();
            uc.Dock = DockStyle.Fill;
            pnlMainContent.Controls.Add(uc);
        }


        private void btnViewDishes_Click(object sender, EventArgs e)
        {
            LoadUserControl(new UC_ViewDishes());
        }

        private void btnDeliveryPartners_Click(object sender, EventArgs e)
        {
            LoadUserControl(new UC_DeliveryPartners());
        }

        private void btnFeedback_Click(object sender, EventArgs e)
        {
            LoadUserControl(new UC_Feedback());
        }
        private void btnOrders_Click(object sender, EventArgs e)
        {
            LoadUserControl(new UC_Orders());
        }

    

        private void btnStaff_Click(object sender, EventArgs e)
        {
            LoadUserControl(new UC_Staff());
        }

        private void button1_Click(object sender, EventArgs e)
        {
            LoadUserControl(new UC_AddStaff());
        }

        private void button2_Click(object sender, EventArgs e)
        {
            LoadUserControl(new UC_AddDeliveryPartner());
        }

        private void btnDeliveryPartners_Click_1(object sender, EventArgs e)
        {
            LoadUserControl(new UC_DeliveryPartners());
        }

        private void AdminDashboard_Load(object sender, EventArgs e)
        {

        }

        private void btnOrders_Click_1(object sender, EventArgs e)
        {
            LoadUserControl(new UC_Orders());

        }

        private void btnFeedback_Click_1(object sender, EventArgs e)
        {
            LoadUserControl(new UC_Feedback());

        }

        private void pnlSide_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnMinimize_Click(object sender, EventArgs e)
        {

        }

        private void btnClose_Click(object sender, EventArgs e)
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
