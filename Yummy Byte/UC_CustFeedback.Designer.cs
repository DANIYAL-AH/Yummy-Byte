namespace Yummy_byte
{
    partial class UC_CustFeedback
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
            this.label2 = new System.Windows.Forms.Label();
            this.txtComment = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.yummyByteDataSet = new Yummy_byte.YummyByteDataSet();
            this.yummyByteDataSetBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.Orderbtn = new System.Windows.Forms.Button();
            this.QuantityPad = new System.Windows.Forms.NumericUpDown();
            this.dgvDishes = new System.Windows.Forms.DataGridView();
            this.label3 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.yummyByteDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.yummyByteDataSetBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.QuantityPad)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDishes)).BeginInit();
            this.SuspendLayout();
            // 
            // lblMessage
            // 
            this.lblMessage.AutoSize = true;
            this.lblMessage.Location = new System.Drawing.Point(382, 84);
            this.lblMessage.Name = "lblMessage";
            this.lblMessage.Size = new System.Drawing.Size(10, 13);
            this.lblMessage.TabIndex = 11;
            this.lblMessage.Text = ".";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.MediumBlue;
            this.label2.Font = new System.Drawing.Font("Nirmala UI", 9.25F);
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(96, 50);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(64, 17);
            this.label2.TabIndex = 10;
            this.label2.Text = "Comment";
            // 
            // txtComment
            // 
            this.txtComment.Location = new System.Drawing.Point(200, 46);
            this.txtComment.Name = "txtComment";
            this.txtComment.Size = new System.Drawing.Size(199, 20);
            this.txtComment.TabIndex = 9;
            this.txtComment.TextChanged += new System.EventHandler(this.txtComment_TextChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.MediumBlue;
            this.label1.Font = new System.Drawing.Font("Nirmala UI", 10.25F);
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(216, 11);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(150, 19);
            this.label1.TabIndex = 8;
            this.label1.Text = "Your Feedback Matters";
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
            // Orderbtn
            // 
            this.Orderbtn.BackColor = System.Drawing.Color.MidnightBlue;
            this.Orderbtn.Font = new System.Drawing.Font("Nirmala UI", 12.25F);
            this.Orderbtn.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.Orderbtn.Location = new System.Drawing.Point(414, 64);
            this.Orderbtn.Name = "Orderbtn";
            this.Orderbtn.Size = new System.Drawing.Size(93, 33);
            this.Orderbtn.TabIndex = 14;
            this.Orderbtn.Text = "Submit";
            this.Orderbtn.UseVisualStyleBackColor = false;
            this.Orderbtn.Click += new System.EventHandler(this.Orderbtn_Click);
            // 
            // QuantityPad
            // 
            this.QuantityPad.Location = new System.Drawing.Point(200, 99);
            this.QuantityPad.Maximum = new decimal(new int[] {
            5,
            0,
            0,
            0});
            this.QuantityPad.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.QuantityPad.Name = "QuantityPad";
            this.QuantityPad.Size = new System.Drawing.Size(199, 20);
            this.QuantityPad.TabIndex = 13;
            this.QuantityPad.Value = new decimal(new int[] {
            5,
            0,
            0,
            0});
            this.QuantityPad.ValueChanged += new System.EventHandler(this.QuantityPad_ValueChanged);
            // 
            // dgvDishes
            // 
            this.dgvDishes.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDishes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDishes.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.dgvDishes.GridColor = System.Drawing.Color.LightCoral;
            this.dgvDishes.Location = new System.Drawing.Point(0, 194);
            this.dgvDishes.Name = "dgvDishes";
            this.dgvDishes.ReadOnly = true;
            this.dgvDishes.Size = new System.Drawing.Size(589, 154);
            this.dgvDishes.TabIndex = 12;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.MediumBlue;
            this.label3.Font = new System.Drawing.Font("Nirmala UI", 9.25F);
            this.label3.ForeColor = System.Drawing.Color.White;
            this.label3.Location = new System.Drawing.Point(96, 99);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(45, 17);
            this.label3.TabIndex = 15;
            this.label3.Text = "Rating";
            // 
            // UC_CustFeedback
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.MediumBlue;
            this.Controls.Add(this.label3);
            this.Controls.Add(this.lblMessage);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txtComment);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.Orderbtn);
            this.Controls.Add(this.QuantityPad);
            this.Controls.Add(this.dgvDishes);
            this.Name = "UC_CustFeedback";
            this.Size = new System.Drawing.Size(589, 348);
            this.Load += new System.EventHandler(this.UC_CustFeedback_Load);
            ((System.ComponentModel.ISupportInitialize)(this.yummyByteDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.yummyByteDataSetBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.QuantityPad)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDishes)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblMessage;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtComment;
        private System.Windows.Forms.Label label1;
        private YummyByteDataSet yummyByteDataSet;
        private System.Windows.Forms.BindingSource yummyByteDataSetBindingSource;
        private System.Windows.Forms.Button Orderbtn;
        private System.Windows.Forms.NumericUpDown QuantityPad;
        private System.Windows.Forms.DataGridView dgvDishes;
        private System.Windows.Forms.Label label3;
    }
}
