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
    public partial class CustomerDashboard : Form
    {
        private int customerID; // To store the CustomerID
        public CustomerDashboard(int custID)
        {
            InitializeComponent();
            customerID = custID;   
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

        private void CustomerDashboard_Load(object sender, EventArgs e)
        {

        }

        private void btnViewDishes_Click(object sender, EventArgs e)
        {
            UC_Dishes uc = new UC_Dishes(customerID);
            LoadUserControl(uc);

        }

        private void btnDeliveryPartners_Click(object sender, EventArgs e)
        {
            UC_Cart uc = new UC_Cart(customerID);
            LoadUserControl(uc);
        }

        private void button1_Click(object sender, EventArgs e)
        {

            UC_Cart uc = new UC_Cart(customerID);
            LoadUserControl(uc);
            //UC_TrackOrder uc = new UC_TrackOrder();
            //LoadUserControl(uc);
        }

        private void btnStaff_Click(object sender, EventArgs e)
        {
            UC_CustFeedback uc = new UC_CustFeedback(customerID);
            LoadUserControl(uc);

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void btnFeedback_Click(object sender, EventArgs e)
        {

        }

        private void btnOrders_Click(object sender, EventArgs e)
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

        private void pnlMainContent_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
