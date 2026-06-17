namespace Yummy_byte
{
    partial class CustomerDashboard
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CustomerDashboard));
            this.pnlSide = new System.Windows.Forms.Panel();
            this.btnViewDishes = new System.Windows.Forms.Button();
            this.btnLogout = new System.Windows.Forms.Button();
            this.btnStaff = new System.Windows.Forms.Button();
            this.btnDeliveryPartners = new System.Windows.Forms.Button();
            this.pnlMainContent = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.pnlSide.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlSide
            // 
            resources.ApplyResources(this.pnlSide, "pnlSide");
            this.pnlSide.BackColor = System.Drawing.Color.MediumBlue;
            this.pnlSide.Controls.Add(this.btnViewDishes);
            this.pnlSide.Controls.Add(this.btnLogout);
            this.pnlSide.Controls.Add(this.btnStaff);
            this.pnlSide.Controls.Add(this.btnDeliveryPartners);
            this.pnlSide.Name = "pnlSide";
            this.pnlSide.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlSide_Paint);
            // 
            // btnViewDishes
            // 
            resources.ApplyResources(this.btnViewDishes, "btnViewDishes");
            this.btnViewDishes.BackColor = System.Drawing.Color.Linen;
            this.btnViewDishes.ForeColor = System.Drawing.SystemColors.MenuText;
            this.btnViewDishes.Name = "btnViewDishes";
            this.btnViewDishes.UseVisualStyleBackColor = false;
            this.btnViewDishes.Click += new System.EventHandler(this.btnViewDishes_Click);
            // 
            // btnLogout
            // 
            resources.ApplyResources(this.btnLogout, "btnLogout");
            this.btnLogout.BackColor = System.Drawing.Color.Linen;
            this.btnLogout.ForeColor = System.Drawing.SystemColors.MenuText;
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.UseVisualStyleBackColor = false;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            // 
            // btnStaff
            // 
            resources.ApplyResources(this.btnStaff, "btnStaff");
            this.btnStaff.BackColor = System.Drawing.Color.Linen;
            this.btnStaff.ForeColor = System.Drawing.SystemColors.MenuText;
            this.btnStaff.Name = "btnStaff";
            this.btnStaff.UseVisualStyleBackColor = false;
            this.btnStaff.Click += new System.EventHandler(this.btnStaff_Click);
            // 
            // btnDeliveryPartners
            // 
            resources.ApplyResources(this.btnDeliveryPartners, "btnDeliveryPartners");
            this.btnDeliveryPartners.BackColor = System.Drawing.Color.Linen;
            this.btnDeliveryPartners.ForeColor = System.Drawing.SystemColors.MenuText;
            this.btnDeliveryPartners.Name = "btnDeliveryPartners";
            this.btnDeliveryPartners.UseVisualStyleBackColor = false;
            this.btnDeliveryPartners.Click += new System.EventHandler(this.btnDeliveryPartners_Click);
            // 
            // pnlMainContent
            // 
            resources.ApplyResources(this.pnlMainContent, "pnlMainContent");
            this.pnlMainContent.BackColor = System.Drawing.Color.MediumBlue;
            this.pnlMainContent.Name = "pnlMainContent";
            this.pnlMainContent.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlMainContent_Paint);
            // 
            // label1
            // 
            resources.ApplyResources(this.label1, "label1");
            this.label1.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label1.Name = "label1";
            // 
            // CustomerDashboard
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.MediumBlue;
            this.Controls.Add(this.label1);
            this.Controls.Add(this.pnlSide);
            this.Controls.Add(this.pnlMainContent);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "CustomerDashboard";
            this.Load += new System.EventHandler(this.CustomerDashboard_Load);
            this.pnlSide.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlSide;
        private System.Windows.Forms.Button btnViewDishes;
        private System.Windows.Forms.Button btnStaff;
        private System.Windows.Forms.Button btnDeliveryPartners;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Panel pnlMainContent;
        private System.Windows.Forms.Label label1;
    }
}