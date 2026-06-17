namespace Yummy_byte
{
    partial class StaffDashboard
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
            this.pnlSide = new System.Windows.Forms.Panel();
            this.btnLogout = new System.Windows.Forms.Button();
            this.ViewOrdersbtn = new System.Windows.Forms.Button();
            this.btnAddDish = new System.Windows.Forms.Button();
            this.AssignOrderbtn = new System.Windows.Forms.Button();
            this.DelDishBtn = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.pnlMainContent = new System.Windows.Forms.Panel();
            this.pnlSide.SuspendLayout();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlSide
            // 
            this.pnlSide.BackColor = System.Drawing.Color.White;
            this.pnlSide.Controls.Add(this.btnLogout);
            this.pnlSide.Controls.Add(this.ViewOrdersbtn);
            this.pnlSide.Controls.Add(this.btnAddDish);
            this.pnlSide.Controls.Add(this.AssignOrderbtn);
            this.pnlSide.Controls.Add(this.DelDishBtn);
            this.pnlSide.Location = new System.Drawing.Point(-1, 128);
            this.pnlSide.Name = "pnlSide";
            this.pnlSide.Size = new System.Drawing.Size(222, 323);
            this.pnlSide.TabIndex = 6;
            this.pnlSide.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlSide_Paint);
            // 
            // btnLogout
            // 
            this.btnLogout.BackColor = System.Drawing.Color.MidnightBlue;
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.Font = new System.Drawing.Font("Trebuchet MS", 11.25F);
            this.btnLogout.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.btnLogout.Location = new System.Drawing.Point(24, 253);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(178, 31);
            this.btnLogout.TabIndex = 8;
            this.btnLogout.Text = "Logout";
            this.btnLogout.UseVisualStyleBackColor = false;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            // 
            // ViewOrdersbtn
            // 
            this.ViewOrdersbtn.BackColor = System.Drawing.Color.MidnightBlue;
            this.ViewOrdersbtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.ViewOrdersbtn.Font = new System.Drawing.Font("Trebuchet MS", 11.25F);
            this.ViewOrdersbtn.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.ViewOrdersbtn.Location = new System.Drawing.Point(24, 144);
            this.ViewOrdersbtn.Name = "ViewOrdersbtn";
            this.ViewOrdersbtn.Size = new System.Drawing.Size(178, 31);
            this.ViewOrdersbtn.TabIndex = 10;
            this.ViewOrdersbtn.Text = "View All Orders";
            this.ViewOrdersbtn.UseVisualStyleBackColor = false;
            this.ViewOrdersbtn.Click += new System.EventHandler(this.ViewOrdersbtn_Click);
            // 
            // btnAddDish
            // 
            this.btnAddDish.BackColor = System.Drawing.Color.MidnightBlue;
            this.btnAddDish.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddDish.Font = new System.Drawing.Font("Trebuchet MS", 11.25F);
            this.btnAddDish.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.btnAddDish.Location = new System.Drawing.Point(24, 38);
            this.btnAddDish.Name = "btnAddDish";
            this.btnAddDish.Size = new System.Drawing.Size(178, 31);
            this.btnAddDish.TabIndex = 9;
            this.btnAddDish.Text = "Add Dishes";
            this.btnAddDish.UseVisualStyleBackColor = false;
            this.btnAddDish.Click += new System.EventHandler(this.btnAddDish_Click);
            // 
            // AssignOrderbtn
            // 
            this.AssignOrderbtn.BackColor = System.Drawing.Color.MidnightBlue;
            this.AssignOrderbtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.AssignOrderbtn.Font = new System.Drawing.Font("Trebuchet MS", 11.25F);
            this.AssignOrderbtn.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.AssignOrderbtn.Location = new System.Drawing.Point(24, 198);
            this.AssignOrderbtn.Name = "AssignOrderbtn";
            this.AssignOrderbtn.Size = new System.Drawing.Size(178, 31);
            this.AssignOrderbtn.TabIndex = 5;
            this.AssignOrderbtn.Text = "Assign Order";
            this.AssignOrderbtn.UseVisualStyleBackColor = false;
            this.AssignOrderbtn.Click += new System.EventHandler(this.AssignOrderbtn_Click);
            // 
            // DelDishBtn
            // 
            this.DelDishBtn.BackColor = System.Drawing.Color.MidnightBlue;
            this.DelDishBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.DelDishBtn.Font = new System.Drawing.Font("Trebuchet MS", 11.25F);
            this.DelDishBtn.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.DelDishBtn.Location = new System.Drawing.Point(24, 92);
            this.DelDishBtn.Name = "DelDishBtn";
            this.DelDishBtn.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.DelDishBtn.Size = new System.Drawing.Size(178, 31);
            this.DelDishBtn.TabIndex = 0;
            this.DelDishBtn.Text = "Delete Dish";
            this.DelDishBtn.UseVisualStyleBackColor = false;
            this.DelDishBtn.Click += new System.EventHandler(this.DelDishBtn_Click);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.DodgerBlue;
            this.panel1.Controls.Add(this.label1);
            this.panel1.Location = new System.Drawing.Point(-1, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(802, 128);
            this.panel1.TabIndex = 7;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.DodgerBlue;
            this.label1.CausesValidation = false;
            this.label1.Font = new System.Drawing.Font("Nirmala UI", 24F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.MidnightBlue;
            this.label1.Location = new System.Drawing.Point(193, 39);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(454, 45);
            this.label1.TabIndex = 0;
            this.label1.Text = "WELCOME TO YUMMY BYTE!";
            // 
            // pnlMainContent
            // 
            this.pnlMainContent.BackColor = System.Drawing.Color.MediumBlue;
            this.pnlMainContent.Location = new System.Drawing.Point(221, 128);
            this.pnlMainContent.Name = "pnlMainContent";
            this.pnlMainContent.Size = new System.Drawing.Size(580, 323);
            this.pnlMainContent.TabIndex = 8;
            // 
            // StaffDashboard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.pnlSide);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.pnlMainContent);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "StaffDashboard";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "StaffDashboard";
            this.pnlSide.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlSide;
        private System.Windows.Forms.Button ViewOrdersbtn;
        private System.Windows.Forms.Button btnAddDish;
        private System.Windows.Forms.Button AssignOrderbtn;
        private System.Windows.Forms.Button DelDishBtn;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel pnlMainContent;
    }
}