namespace Yummy_byte
{
    partial class UC_Cart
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
            this.label1 = new System.Windows.Forms.Label();
            this.yummyByteDataSet = new Yummy_byte.YummyByteDataSet();
            this.yummyByteDataSetBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.dgvCart = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.yummyByteDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.yummyByteDataSetBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCart)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Nirmala UI", 12.25F);
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(229, 21);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(139, 23);
            this.label1.TabIndex = 8;
            this.label1.Text = "Welcome to Cart";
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
            // dgvCart
            // 
            this.dgvCart.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvCart.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCart.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.dgvCart.GridColor = System.Drawing.Color.LightCoral;
            this.dgvCart.Location = new System.Drawing.Point(0, 156);
            this.dgvCart.Name = "dgvCart";
            this.dgvCart.ReadOnly = true;
            this.dgvCart.Size = new System.Drawing.Size(605, 230);
            this.dgvCart.TabIndex = 12;
            // 
            // UC_Cart
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.MediumBlue;
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dgvCart);
            this.Name = "UC_Cart";
            this.Size = new System.Drawing.Size(605, 386);
            this.Load += new System.EventHandler(this.UC_Cart_Load);
            ((System.ComponentModel.ISupportInitialize)(this.yummyByteDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.yummyByteDataSetBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCart)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label label1;
        private YummyByteDataSet yummyByteDataSet;
        private System.Windows.Forms.BindingSource yummyByteDataSetBindingSource;
        private System.Windows.Forms.DataGridView dgvCart;
    }
}
