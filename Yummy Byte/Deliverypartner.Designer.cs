namespace Yummy_byte
{
    partial class Deliverypartner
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
            this.components = new System.ComponentModel.Container();
            this.lblMessage = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.yummyByteDataSet = new Yummy_byte.YummyByteDataSet();
            this.yummyByteDataSetBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.MarkDonebtn = new System.Windows.Forms.Button();
            this.dgvDishes = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.yummyByteDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.yummyByteDataSetBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDishes)).BeginInit();
            this.SuspendLayout();
            // 
            // lblMessage
            // 
            this.lblMessage.AutoSize = true;
            this.lblMessage.Location = new System.Drawing.Point(384, 48);
            this.lblMessage.Name = "lblMessage";
            this.lblMessage.Size = new System.Drawing.Size(10, 13);
            this.lblMessage.TabIndex = 24;
            this.lblMessage.Text = ".";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.MediumBlue;
            this.label1.Font = new System.Drawing.Font("Nirmala UI", 10.25F);
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(155, 23);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(96, 19);
            this.label1.TabIndex = 21;
            this.label1.Text = "Update Status";
            // 
            // yummyByteDataSet
            // 
            this.yummyByteDataSet.DataSetName = "YummyByteDataSet";
            this.yummyByteDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // yummyByteDataSetBindingSource
            // 
            this.yummyByteDataSetBindingSource.DataSource = this.yummyByteDataSet;
            this.yummyByteDataSetBindingSource.Position = 0;
            // 
            // MarkDonebtn
            // 
            this.MarkDonebtn.BackColor = System.Drawing.Color.MidnightBlue;
            this.MarkDonebtn.Font = new System.Drawing.Font("Nirmala UI", 10.25F);
            this.MarkDonebtn.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.MarkDonebtn.Location = new System.Drawing.Point(284, 18);
            this.MarkDonebtn.Name = "MarkDonebtn";
            this.MarkDonebtn.Size = new System.Drawing.Size(94, 30);
            this.MarkDonebtn.TabIndex = 26;
            this.MarkDonebtn.Text = "Mark Done";
            this.MarkDonebtn.UseVisualStyleBackColor = false;
            this.MarkDonebtn.Click += new System.EventHandler(this.MarkDonebtn_Click);
            // 
            // dgvDishes
            // 
            this.dgvDishes.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDishes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDishes.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.dgvDishes.GridColor = System.Drawing.Color.LightCoral;
            this.dgvDishes.Location = new System.Drawing.Point(0, 127);
            this.dgvDishes.Name = "dgvDishes";
            this.dgvDishes.ReadOnly = true;
            this.dgvDishes.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgvDishes.Size = new System.Drawing.Size(601, 234);
            this.dgvDishes.TabIndex = 25;
            // 
            // Deliverypartner
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.MediumBlue;
            this.Controls.Add(this.lblMessage);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.MarkDonebtn);
            this.Controls.Add(this.dgvDishes);
            this.Name = "Deliverypartner";
            this.Size = new System.Drawing.Size(601, 361);
            this.Load += new System.EventHandler(this.Deliverypartner_Load);
            ((System.ComponentModel.ISupportInitialize)(this.yummyByteDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.yummyByteDataSetBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDishes)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblMessage;
        private System.Windows.Forms.Label label1;
        private YummyByteDataSet yummyByteDataSet;
        private System.Windows.Forms.BindingSource yummyByteDataSetBindingSource;
        private System.Windows.Forms.Button MarkDonebtn;
        private System.Windows.Forms.DataGridView dgvDishes;
    }
}
