namespace ConfigEditor
{
    partial class ProductWeightDialog
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code
        private void InitializeComponent()
        {
            this.lblProduct = new System.Windows.Forms.Label();
            this.txtProduct = new System.Windows.Forms.TextBox();
            this.lblClass   = new System.Windows.Forms.Label();
            this.txtClass   = new System.Windows.Forms.TextBox();
            this.lblClassHint = new System.Windows.Forms.Label();
            this.lblMin     = new System.Windows.Forms.Label();
            this.txtMin     = new System.Windows.Forms.TextBox();
            this.lblMax     = new System.Windows.Forms.Label();
            this.txtMax     = new System.Windows.Forms.TextBox();
            this.btnOk      = new System.Windows.Forms.Button();
            this.btnCancel  = new System.Windows.Forms.Button();
            this.SuspendLayout();

            // lblProduct
            this.lblProduct.AutoSize = true;
            this.lblProduct.Location = new System.Drawing.Point(20, 18);
            this.lblProduct.Name     = "lblProduct";
            this.lblProduct.Text     = "Product Name";

            // txtProduct
            this.txtProduct.Location = new System.Drawing.Point(20, 42);
            this.txtProduct.Name     = "txtProduct";
            this.txtProduct.Size     = new System.Drawing.Size(360, 23);
            this.txtProduct.TabIndex = 0;

            // lblClass
            this.lblClass.AutoSize = true;
            this.lblClass.Location = new System.Drawing.Point(20, 78);
            this.lblClass.Name     = "lblClass";
            this.lblClass.Text     = "Product Class";

            // txtClass — auto-derived from Product Name as the user types, but
            // also directly editable so unusual names can be overridden.
            this.txtClass.Location = new System.Drawing.Point(20, 102);
            this.txtClass.Name     = "txtClass";
            this.txtClass.Size     = new System.Drawing.Size(360, 23);
            this.txtClass.TabIndex = 1;

            // lblClassHint
            this.lblClassHint.AutoSize  = true;
            this.lblClassHint.Location  = new System.Drawing.Point(20, 128);
            this.lblClassHint.Name      = "lblClassHint";
            this.lblClassHint.ForeColor = System.Drawing.Color.Gray;
            this.lblClassHint.Font      = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Italic);
            this.lblClassHint.Text      = "Auto-derived from Product Name (UPPERCASE, spaces → underscores). Edit to override.";

            // lblMin
            this.lblMin.AutoSize = true;
            this.lblMin.Location = new System.Drawing.Point(20, 158);
            this.lblMin.Name     = "lblMin";
            this.lblMin.Text     = "Min Weight (g)";

            // txtMin
            this.txtMin.Location = new System.Drawing.Point(20, 182);
            this.txtMin.Name     = "txtMin";
            this.txtMin.Size     = new System.Drawing.Size(150, 23);
            this.txtMin.TabIndex = 2;

            // lblMax
            this.lblMax.AutoSize = true;
            this.lblMax.Location = new System.Drawing.Point(230, 158);
            this.lblMax.Name     = "lblMax";
            this.lblMax.Text     = "Max Weight (g)";

            // txtMax
            this.txtMax.Location = new System.Drawing.Point(230, 182);
            this.txtMax.Name     = "txtMax";
            this.txtMax.Size     = new System.Drawing.Size(150, 23);
            this.txtMax.TabIndex = 3;

            // btnOk
            this.btnOk.BackColor                  = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(110)))), ((int)(((byte)(86)))));
            this.btnOk.FlatStyle                  = System.Windows.Forms.FlatStyle.Flat;
            this.btnOk.ForeColor                  = System.Drawing.Color.White;
            this.btnOk.Location                   = new System.Drawing.Point(200, 230);
            this.btnOk.Name                       = "btnOk";
            this.btnOk.Size                       = new System.Drawing.Size(90, 30);
            this.btnOk.Text                       = "OK";
            this.btnOk.UseVisualStyleBackColor    = false;
            this.btnOk.TabIndex                   = 4;
            this.btnOk.Click += new System.EventHandler(this.btnOk_Click);

            // btnCancel
            this.btnCancel.Location               = new System.Drawing.Point(300, 230);
            this.btnCancel.Name                   = "btnCancel";
            this.btnCancel.Size                   = new System.Drawing.Size(90, 30);
            this.btnCancel.Text                   = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.TabIndex               = 5;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);

            // ProductWeightDialog
            this.AcceptButton        = this.btnOk;
            this.CancelButton        = this.btnCancel;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode       = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize          = new System.Drawing.Size(410, 280);
            this.Controls.Add(this.lblProduct);
            this.Controls.Add(this.txtProduct);
            this.Controls.Add(this.lblClass);
            this.Controls.Add(this.txtClass);
            this.Controls.Add(this.lblClassHint);
            this.Controls.Add(this.lblMin);
            this.Controls.Add(this.txtMin);
            this.Controls.Add(this.lblMax);
            this.Controls.Add(this.txtMax);
            this.Controls.Add(this.btnOk);
            this.Controls.Add(this.btnCancel);
            this.FormBorderStyle     = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox         = false;
            this.MinimizeBox         = false;
            this.Name                = "ProductWeightDialog";
            this.StartPosition       = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text                = "Add Product Weight";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
        #endregion

        private System.Windows.Forms.Label   lblProduct;
        private System.Windows.Forms.TextBox txtProduct;
        private System.Windows.Forms.Label   lblClass;
        private System.Windows.Forms.TextBox txtClass;
        private System.Windows.Forms.Label   lblClassHint;
        private System.Windows.Forms.Label   lblMin;
        private System.Windows.Forms.TextBox txtMin;
        private System.Windows.Forms.Label   lblMax;
        private System.Windows.Forms.TextBox txtMax;
        private System.Windows.Forms.Button  btnOk;
        private System.Windows.Forms.Button  btnCancel;
    }
}
