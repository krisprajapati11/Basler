namespace ConfigEditor
{
    partial class EmbeddingProgressForm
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
            this.lblTitle    = new System.Windows.Forms.Label();
            this.lblStatus   = new System.Windows.Forms.Label();
            this.lblStep     = new System.Windows.Forms.Label();
            this.progressBar = new System.Windows.Forms.ProgressBar();
            this.lblMessage  = new System.Windows.Forms.Label();
            this.btnClose    = new System.Windows.Forms.Button();
            this.SuspendLayout();

            // lblTitle
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font     = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(20, 18);
            this.lblTitle.Name     = "lblTitle";
            this.lblTitle.Text     = "Generating Embeddings…";

            // lblStatus
            this.lblStatus.AutoSize = true;
            this.lblStatus.Location = new System.Drawing.Point(20, 55);
            this.lblStatus.Name     = "lblStatus";
            this.lblStatus.Text     = "Status: —";

            // lblStep
            this.lblStep.AutoSize = false;
            this.lblStep.Location = new System.Drawing.Point(20, 82);
            this.lblStep.Name     = "lblStep";
            this.lblStep.Size     = new System.Drawing.Size(500, 22);
            this.lblStep.Text     = "Step 1 of 5";

            // progressBar
            this.progressBar.Location = new System.Drawing.Point(20, 110);
            this.progressBar.Name     = "progressBar";
            this.progressBar.Size     = new System.Drawing.Size(500, 22);
            this.progressBar.Style    = System.Windows.Forms.ProgressBarStyle.Continuous;

            // lblMessage
            this.lblMessage.AutoSize  = false;
            this.lblMessage.ForeColor = System.Drawing.Color.DimGray;
            this.lblMessage.Location  = new System.Drawing.Point(20, 142);
            this.lblMessage.Name      = "lblMessage";
            this.lblMessage.Size      = new System.Drawing.Size(500, 60);
            this.lblMessage.Text      = "";

            // btnClose
            this.btnClose.Location = new System.Drawing.Point(425, 215);
            this.btnClose.Name     = "btnClose";
            this.btnClose.Size     = new System.Drawing.Size(95, 32);
            this.btnClose.Text     = "Cancel";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);

            // EmbeddingProgressForm
            this.CancelButton        = this.btnClose;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode       = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize          = new System.Drawing.Size(540, 265);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.lblStep);
            this.Controls.Add(this.progressBar);
            this.Controls.Add(this.lblMessage);
            this.Controls.Add(this.btnClose);
            this.Font            = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox     = false;
            this.MinimizeBox     = false;
            this.Name            = "EmbeddingProgressForm";
            this.StartPosition   = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text            = "Embedding Progress";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
        #endregion

        private System.Windows.Forms.Label       lblTitle;
        private System.Windows.Forms.Label       lblStatus;
        private System.Windows.Forms.Label       lblStep;
        private System.Windows.Forms.ProgressBar progressBar;
        private System.Windows.Forms.Label       lblMessage;
        private System.Windows.Forms.Button      btnClose;
    }
}
