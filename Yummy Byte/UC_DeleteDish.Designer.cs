namespace Yummy_byte
{
    partial class UC_DeleteDish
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
            this.dgvDishes = new System.Windows.Forms.DataGridView();
            this.Deletebtn = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.yummyByteDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.yummyByteDataSetBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDishes)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Nirmala UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(97, 40);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(202, 20);
            this.label1.TabIndex = 15;
            this.label1.Text = "you can Delete any of these";
            this.label1.Click += new System.EventHandler(this.label1_Click);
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
            // dgvDishes
            // 
            this.dgvDishes.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDishes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDishes.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.dgvDishes.GridColor = System.Drawing.Color.LightCoral;
            this.dgvDishes.Location = new System.Drawing.Point(0, 102);
            this.dgvDishes.Name = "dgvDishes";
            this.dgvDishes.ReadOnly = true;
            this.dgvDishes.Size = new System.Drawing.Size(601, 182);
            this.dgvDishes.TabIndex = 19;
            // 
            // Deletebtn
            // 
            this.Deletebtn.BackColor = System.Drawing.Color.MidnightBlue;
            this.Deletebtn.Font = new System.Drawing.Font("Nirmala UI", 10.25F);
            this.Deletebtn.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.Deletebtn.Location = new System.Drawing.Point(457, 30);
            this.Deletebtn.Name = "Deletebtn";
            this.Deletebtn.Size = new System.Drawing.Size(75, 40);
            this.Deletebtn.TabIndex = 20;
            this.Deletebtn.Text = "Delete";
            this.Deletebtn.UseVisualStyleBackColor = false;
            this.Deletebtn.Click += new System.EventHandler(this.Deletebtn_Click);
            // 
            // UC_DeleteDish
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.MediumBlue;
            this.Controls.Add(this.label1);
            this.Controls.Add(this.Deletebtn);
            this.Controls.Add(this.dgvDishes);
            this.Name = "UC_DeleteDish";
            this.Size = new System.Drawing.Size(601, 284);
            this.Load += new System.EventHandler(this.UC_DeleteDish_Load);
            ((System.ComponentModel.ISupportInitialize)(this.yummyByteDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.yummyByteDataSetBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDishes)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label label1;
        private YummyByteDataSet yummyByteDataSet;
        private System.Windows.Forms.BindingSource yummyByteDataSetBindingSource;
        private System.Windows.Forms.DataGridView dgvDishes;
        private System.Windows.Forms.Button Deletebtn;
    }
}
