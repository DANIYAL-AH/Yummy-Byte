namespace Yummy_byte
{
    partial class UC_Dishes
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
            this.QuantityPad = new System.Windows.Forms.NumericUpDown();
            this.Orderbtn = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.yummyByteDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.yummyByteDataSetBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDishes)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.QuantityPad)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Nirmala UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(165, 19);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(204, 21);
            this.label1.TabIndex = 0;
            this.label1.Text = "Welcome to Dishes Menu";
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
            this.dgvDishes.Location = new System.Drawing.Point(0, 123);
            this.dgvDishes.Name = "dgvDishes";
            this.dgvDishes.ReadOnly = true;
            this.dgvDishes.Size = new System.Drawing.Size(548, 177);
            this.dgvDishes.TabIndex = 5;
            this.dgvDishes.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvDishes_CellContentClick_1);
            // 
            // QuantityPad
            // 
            this.QuantityPad.Location = new System.Drawing.Point(169, 73);
            this.QuantityPad.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.QuantityPad.Name = "QuantityPad";
            this.QuantityPad.Size = new System.Drawing.Size(120, 20);
            this.QuantityPad.TabIndex = 6;
            this.QuantityPad.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.QuantityPad.ValueChanged += new System.EventHandler(this.QuantityPad_ValueChanged);
            // 
            // Orderbtn
            // 
            this.Orderbtn.BackColor = System.Drawing.Color.MidnightBlue;
            this.Orderbtn.Font = new System.Drawing.Font("Nirmala UI", 10.25F);
            this.Orderbtn.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.Orderbtn.Location = new System.Drawing.Point(433, 69);
            this.Orderbtn.Name = "Orderbtn";
            this.Orderbtn.Size = new System.Drawing.Size(78, 32);
            this.Orderbtn.TabIndex = 7;
            this.Orderbtn.Text = "Order";
            this.Orderbtn.UseVisualStyleBackColor = false;
            this.Orderbtn.Click += new System.EventHandler(this.Orderbtn_Click);
            // 
            // UC_Dishes
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.MediumBlue;
            this.Controls.Add(this.Orderbtn);
            this.Controls.Add(this.QuantityPad);
            this.Controls.Add(this.dgvDishes);
            this.Controls.Add(this.label1);
            this.ForeColor = System.Drawing.Color.White;
            this.Name = "UC_Dishes";
            this.Size = new System.Drawing.Size(548, 300);
            this.Load += new System.EventHandler(this.UC_Dishes_Load);
            ((System.ComponentModel.ISupportInitialize)(this.yummyByteDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.yummyByteDataSetBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDishes)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.QuantityPad)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.BindingSource yummyByteDataSetBindingSource;
        private YummyByteDataSet yummyByteDataSet;
        private System.Windows.Forms.DataGridView dgvDishes;
        private System.Windows.Forms.NumericUpDown QuantityPad;
        private System.Windows.Forms.Button Orderbtn;
    }
}
