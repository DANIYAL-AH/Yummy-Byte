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
    public partial class StaffDashboard : Form
    {
        private int staffId;
        public StaffDashboard(int id)
        {
            InitializeComponent();
            staffId = id;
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

        private void btnAddDish_Click(object sender, EventArgs e)
        {
            UC_AddDish uc = new UC_AddDish();
            LoadUserControl(uc);
        }

        private void DelDishBtn_Click(object sender, EventArgs e)
        {
            UC_DeleteDish uc = new UC_DeleteDish();
            LoadUserControl(uc);

        }

        private void ViewOrdersbtn_Click(object sender, EventArgs e)
        {
            UC_Orders uc = new UC_Orders();
            LoadUserControl(uc);

        }

        private void AssignOrderbtn_Click(object sender, EventArgs e)
        {
            AssignOrder uc = new AssignOrder(staffId);
            LoadUserControl(uc);
        }

        private void pnlSide_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
