namespace Yummy_byte
{
    partial class AssignOrder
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.Assignbtn = new System.Windows.Forms.Button();
            this.dgvOrders = new System.Windows.Forms.DataGridView();
            this.dgvDeliveryPartners = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOrders)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDeliveryPartners)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Nirmala UI", 10.25F);
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(38, 21);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(110, 19);
            this.label1.TabIndex = 2;
            this.label1.Text = "DeliveryPartners";
            // 
            // Assignbtn
            // 
            this.Assignbtn.BackColor = System.Drawing.Color.MidnightBlue;
            this.Assignbtn.Font = new System.Drawing.Font("Nirmala UI", 10.25F);
            this.Assignbtn.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.Assignbtn.Location = new System.Drawing.Point(42, 49);
            this.Assignbtn.Name = "Assignbtn";
            this.Assignbtn.Size = new System.Drawing.Size(85, 45);
            this.Assignbtn.TabIndex = 3;
            this.Assignbtn.Text = "Assign";
            this.Assignbtn.UseVisualStyleBackColor = false;
            this.Assignbtn.Click += new System.EventHandler(this.Assignbtn_Click);
            // 
            // dgvOrders
            // 
            this.dgvOrders.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvOrders.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvOrders.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.dgvOrders.GridColor = System.Drawing.Color.LightCoral;
            this.dgvOrders.Location = new System.Drawing.Point(0, 204);
            this.dgvOrders.Name = "dgvOrders";
            this.dgvOrders.ReadOnly = true;
            this.dgvOrders.Size = new System.Drawing.Size(593, 142);
            this.dgvOrders.TabIndex = 6;
            this.dgvOrders.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvOrders_CellContentClick);
            // 
            // dgvDeliveryPartners
            // 
            this.dgvDeliveryPartners.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDeliveryPartners.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDeliveryPartners.GridColor = System.Drawing.Color.LightCoral;
            this.dgvDeliveryPartners.Location = new System.Drawing.Point(240, -1);
            this.dgvDeliveryPartners.Name = "dgvDeliveryPartners";
            this.dgvDeliveryPartners.ReadOnly = true;
            this.dgvDeliveryPartners.Size = new System.Drawing.Size(353, 155);
            this.dgvDeliveryPartners.TabIndex = 7;
            // 
            // AssignOrder
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.MediumBlue;
            this.Controls.Add(this.dgvDeliveryPartners);
            this.Controls.Add(this.dgvOrders);
            this.Controls.Add(this.Assignbtn);
            this.Controls.Add(this.label1);
            this.Name = "AssignOrder";
            this.Size = new System.Drawing.Size(593, 346);
            this.Load += new System.EventHandler(this.AssignOrder_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvOrders)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDeliveryPartners)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button Assignbtn;
        private System.Windows.Forms.DataGridView dgvOrders;
        private System.Windows.Forms.DataGridView dgvDeliveryPartners;
    }
}
