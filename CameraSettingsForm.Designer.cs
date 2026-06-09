namespace ConfigEditor
{
    partial class CameraSettingsForm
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
            this.lblRawImagePath          = new System.Windows.Forms.Label();
            this.txtRawImagePath          = new System.Windows.Forms.TextBox();
            this.btnBrowseRawPath         = new System.Windows.Forms.Button();
            this.lblCroppedImagePath      = new System.Windows.Forms.Label();
            this.txtCroppedImagePath      = new System.Windows.Forms.TextBox();
            this.btnBrowseCroppedPath     = new System.Windows.Forms.Button();
            this.lblScanApiUrl            = new System.Windows.Forms.Label();
            this.txtScanApiUrl            = new System.Windows.Forms.TextBox();
            this.lblMindVisionConfigPath  = new System.Windows.Forms.Label();
            this.txtMindVisionConfigPath  = new System.Windows.Forms.TextBox();
            this.btnBrowseMindVisionCfg   = new System.Windows.Forms.Button();
            this.grpEmbedding             = new System.Windows.Forms.GroupBox();
            this.lblDockerCapturingPath   = new System.Windows.Forms.Label();
            this.txtDockerCapturingPath   = new System.Windows.Forms.TextBox();
            this.btnBrowseDockerPath      = new System.Windows.Forms.Button();
            this.lblGenerateEmbeddingPath = new System.Windows.Forms.Label();
            this.txtGenerateEmbeddingPath = new System.Windows.Forms.TextBox();
            this.btnBrowseEmbedPath       = new System.Windows.Forms.Button();
            this.lblRunPath               = new System.Windows.Forms.Label();
            this.txtRunPath               = new System.Windows.Forms.TextBox();
            this.btnBrowseRunPath         = new System.Windows.Forms.Button();
            this.lblStatusFilePath        = new System.Windows.Forms.Label();
            this.txtStatusFilePath        = new System.Windows.Forms.TextBox();
            this.btnBrowseStatusFile      = new System.Windows.Forms.Button();
            this.lblTracksureRunBatPath   = new System.Windows.Forms.Label();
            this.txtTracksureRunBatPath   = new System.Windows.Forms.TextBox();
            this.btnBrowseTracksureRunBat = new System.Windows.Forms.Button();
            this.lblHint                  = new System.Windows.Forms.Label();
            this.btnSave                  = new System.Windows.Forms.Button();
            this.btnCancel                = new System.Windows.Forms.Button();
            this.grpEmbedding.SuspendLayout();
            this.SuspendLayout();

            // lblRawImagePath
            this.lblRawImagePath.AutoSize = true;
            this.lblRawImagePath.Location = new System.Drawing.Point(20, 22);
            this.lblRawImagePath.Name     = "lblRawImagePath";
            this.lblRawImagePath.Text     = "Raw Image Path";

            // txtRawImagePath
            this.txtRawImagePath.Location = new System.Drawing.Point(20, 47);
            this.txtRawImagePath.Name     = "txtRawImagePath";
            this.txtRawImagePath.Size     = new System.Drawing.Size(420, 23);
            this.txtRawImagePath.TabIndex = 0;

            // btnBrowseRawPath
            this.btnBrowseRawPath.Location              = new System.Drawing.Point(450, 46);
            this.btnBrowseRawPath.Name                  = "btnBrowseRawPath";
            this.btnBrowseRawPath.Size                  = new System.Drawing.Size(90, 26);
            this.btnBrowseRawPath.Text                  = "Browse…";
            this.btnBrowseRawPath.UseVisualStyleBackColor = true;
            this.btnBrowseRawPath.TabIndex              = 1;
            this.btnBrowseRawPath.Click += new System.EventHandler(this.btnBrowseRawPath_Click);

            // lblCroppedImagePath
            this.lblCroppedImagePath.AutoSize = true;
            this.lblCroppedImagePath.Location = new System.Drawing.Point(20, 92);
            this.lblCroppedImagePath.Name     = "lblCroppedImagePath";
            this.lblCroppedImagePath.Text     = "Cropped Image Path";

            // txtCroppedImagePath
            this.txtCroppedImagePath.Location = new System.Drawing.Point(20, 117);
            this.txtCroppedImagePath.Name     = "txtCroppedImagePath";
            this.txtCroppedImagePath.Size     = new System.Drawing.Size(420, 23);
            this.txtCroppedImagePath.TabIndex = 2;

            // btnBrowseCroppedPath
            this.btnBrowseCroppedPath.Location              = new System.Drawing.Point(450, 116);
            this.btnBrowseCroppedPath.Name                  = "btnBrowseCroppedPath";
            this.btnBrowseCroppedPath.Size                  = new System.Drawing.Size(90, 26);
            this.btnBrowseCroppedPath.Text                  = "Browse…";
            this.btnBrowseCroppedPath.UseVisualStyleBackColor = true;
            this.btnBrowseCroppedPath.TabIndex              = 3;
            this.btnBrowseCroppedPath.Click += new System.EventHandler(this.btnBrowseCroppedPath_Click);

            // lblScanApiUrl
            this.lblScanApiUrl.AutoSize = true;
            this.lblScanApiUrl.Location = new System.Drawing.Point(20, 162);
            this.lblScanApiUrl.Name     = "lblScanApiUrl";
            this.lblScanApiUrl.Text     = "Scan API Endpoint";

            // txtScanApiUrl
            this.txtScanApiUrl.Location = new System.Drawing.Point(20, 187);
            this.txtScanApiUrl.Name     = "txtScanApiUrl";
            this.txtScanApiUrl.Size     = new System.Drawing.Size(520, 23);
            this.txtScanApiUrl.TabIndex = 4;

            // ---- MindVision Camera Config file (.config saved by MindVision Viewer) ----
            // Placed between Scan API URL and the Embedding group because it's a
            // camera-side setting, not a workflow path. Leaving this blank tells
            // MindVisionCamera to fall back to the SDK's BY_SN auto-load -- safe default.
            this.lblMindVisionConfigPath.AutoSize = true;
            this.lblMindVisionConfigPath.Location = new System.Drawing.Point(20, 222);
            this.lblMindVisionConfigPath.Name     = "lblMindVisionConfigPath";
            this.lblMindVisionConfigPath.Text     = "MindVision Camera Config Path (.config from MindVision Viewer)";

            this.txtMindVisionConfigPath.Location = new System.Drawing.Point(20, 247);
            this.txtMindVisionConfigPath.Name     = "txtMindVisionConfigPath";
            this.txtMindVisionConfigPath.Size     = new System.Drawing.Size(420, 23);
            this.txtMindVisionConfigPath.TabIndex = 5;

            this.btnBrowseMindVisionCfg.Location              = new System.Drawing.Point(450, 246);
            this.btnBrowseMindVisionCfg.Name                  = "btnBrowseMindVisionCfg";
            this.btnBrowseMindVisionCfg.Size                  = new System.Drawing.Size(90, 26);
            this.btnBrowseMindVisionCfg.Text                  = "Browse…";
            this.btnBrowseMindVisionCfg.UseVisualStyleBackColor = true;
            this.btnBrowseMindVisionCfg.TabIndex              = 6;
            this.btnBrowseMindVisionCfg.Click += new System.EventHandler(this.btnBrowseMindVisionCfg_Click);

            // grpEmbedding — visually groups the three .bat-file paths plus
            // the status-file path that drive the Start / Generate Embedding
            // workflow. Status file is polled by the progress dialog.
            this.grpEmbedding.Location = new System.Drawing.Point(20, 285);
            this.grpEmbedding.Name     = "grpEmbedding";
            this.grpEmbedding.Size     = new System.Drawing.Size(520, 360);
            this.grpEmbedding.TabStop  = false;
            this.grpEmbedding.Text     = "Embedding Paths";
            this.grpEmbedding.Controls.Add(this.lblDockerCapturingPath);
            this.grpEmbedding.Controls.Add(this.txtDockerCapturingPath);
            this.grpEmbedding.Controls.Add(this.btnBrowseDockerPath);
            this.grpEmbedding.Controls.Add(this.lblGenerateEmbeddingPath);
            this.grpEmbedding.Controls.Add(this.txtGenerateEmbeddingPath);
            this.grpEmbedding.Controls.Add(this.btnBrowseEmbedPath);
            this.grpEmbedding.Controls.Add(this.lblRunPath);
            this.grpEmbedding.Controls.Add(this.txtRunPath);
            this.grpEmbedding.Controls.Add(this.btnBrowseRunPath);
            this.grpEmbedding.Controls.Add(this.lblStatusFilePath);
            this.grpEmbedding.Controls.Add(this.txtStatusFilePath);
            this.grpEmbedding.Controls.Add(this.btnBrowseStatusFile);
            this.grpEmbedding.Controls.Add(this.lblTracksureRunBatPath);
            this.grpEmbedding.Controls.Add(this.txtTracksureRunBatPath);
            this.grpEmbedding.Controls.Add(this.btnBrowseTracksureRunBat);

            // ---- Docker Capturing Path (Start button → capture.bat) ----
            this.lblDockerCapturingPath.AutoSize = true;
            this.lblDockerCapturingPath.Location = new System.Drawing.Point(10, 25);
            this.lblDockerCapturingPath.Name     = "lblDockerCapturingPath";
            this.lblDockerCapturingPath.Text     = "Docker Capturing Path (Start button)";

            this.txtDockerCapturingPath.Location = new System.Drawing.Point(10, 50);
            this.txtDockerCapturingPath.Name     = "txtDockerCapturingPath";
            this.txtDockerCapturingPath.Size     = new System.Drawing.Size(400, 23);
            this.txtDockerCapturingPath.TabIndex = 5;

            this.btnBrowseDockerPath.Location              = new System.Drawing.Point(420, 49);
            this.btnBrowseDockerPath.Name                  = "btnBrowseDockerPath";
            this.btnBrowseDockerPath.Size                  = new System.Drawing.Size(90, 26);
            this.btnBrowseDockerPath.Text                  = "Browse…";
            this.btnBrowseDockerPath.UseVisualStyleBackColor = true;
            this.btnBrowseDockerPath.TabIndex              = 6;
            this.btnBrowseDockerPath.Click += new System.EventHandler(this.btnBrowseDockerPath_Click);

            // ---- Generate Embedding Path (Generate Embedding button → make_embedding.bat) ----
            this.lblGenerateEmbeddingPath.AutoSize = true;
            this.lblGenerateEmbeddingPath.Location = new System.Drawing.Point(10, 90);
            this.lblGenerateEmbeddingPath.Name     = "lblGenerateEmbeddingPath";
            this.lblGenerateEmbeddingPath.Text     = "Generate Embedding Path (Generate Embedding button)";

            this.txtGenerateEmbeddingPath.Location = new System.Drawing.Point(10, 115);
            this.txtGenerateEmbeddingPath.Name     = "txtGenerateEmbeddingPath";
            this.txtGenerateEmbeddingPath.Size     = new System.Drawing.Size(400, 23);
            this.txtGenerateEmbeddingPath.TabIndex = 7;

            this.btnBrowseEmbedPath.Location              = new System.Drawing.Point(420, 114);
            this.btnBrowseEmbedPath.Name                  = "btnBrowseEmbedPath";
            this.btnBrowseEmbedPath.Size                  = new System.Drawing.Size(90, 26);
            this.btnBrowseEmbedPath.Text                  = "Browse…";
            this.btnBrowseEmbedPath.UseVisualStyleBackColor = true;
            this.btnBrowseEmbedPath.TabIndex              = 8;
            this.btnBrowseEmbedPath.Click += new System.EventHandler(this.btnBrowseEmbedPath_Click);

            // ---- Run Path (Generate Embedding button → run.bat after embedding) ----
            this.lblRunPath.AutoSize = true;
            this.lblRunPath.Location = new System.Drawing.Point(10, 155);
            this.lblRunPath.Name     = "lblRunPath";
            this.lblRunPath.Text     = "Run Path (executed after Generate Embedding completes)";

            this.txtRunPath.Location = new System.Drawing.Point(10, 180);
            this.txtRunPath.Name     = "txtRunPath";
            this.txtRunPath.Size     = new System.Drawing.Size(400, 23);
            this.txtRunPath.TabIndex = 9;

            this.btnBrowseRunPath.Location              = new System.Drawing.Point(420, 179);
            this.btnBrowseRunPath.Name                  = "btnBrowseRunPath";
            this.btnBrowseRunPath.Size                  = new System.Drawing.Size(90, 26);
            this.btnBrowseRunPath.Text                  = "Browse…";
            this.btnBrowseRunPath.UseVisualStyleBackColor = true;
            this.btnBrowseRunPath.TabIndex              = 10;
            this.btnBrowseRunPath.Click += new System.EventHandler(this.btnBrowseRunPath_Click);

            // ---- Embedding Status File Path (polled by the progress dialog) ----
            this.lblStatusFilePath.AutoSize = true;
            this.lblStatusFilePath.Location = new System.Drawing.Point(10, 220);
            this.lblStatusFilePath.Name     = "lblStatusFilePath";
            this.lblStatusFilePath.Text     = "Embedding Status File Path (polled for progress)";

            this.txtStatusFilePath.Location = new System.Drawing.Point(10, 245);
            this.txtStatusFilePath.Name     = "txtStatusFilePath";
            this.txtStatusFilePath.Size     = new System.Drawing.Size(400, 23);
            this.txtStatusFilePath.TabIndex = 11;

            this.btnBrowseStatusFile.Location              = new System.Drawing.Point(420, 244);
            this.btnBrowseStatusFile.Name                  = "btnBrowseStatusFile";
            this.btnBrowseStatusFile.Size                  = new System.Drawing.Size(90, 26);
            this.btnBrowseStatusFile.Text                  = "Browse…";
            this.btnBrowseStatusFile.UseVisualStyleBackColor = true;
            this.btnBrowseStatusFile.TabIndex              = 12;
            this.btnBrowseStatusFile.Click += new System.EventHandler(this.btnBrowseStatusFile_Click);

            // ---- Tracksure folder (production deployment destination) ----
            // This is a FOLDER path, not a file path. After a successful
            // Generate Embedding, the run.bat from the Run Path above is copied
            // into this folder (creating it if missing, replacing any existing
            // run.bat). Typical value: D:\Project\Tracksure\Binaries\Debug\
            this.lblTracksureRunBatPath.AutoSize = true;
            this.lblTracksureRunBatPath.Location = new System.Drawing.Point(10, 285);
            this.lblTracksureRunBatPath.Name     = "lblTracksureRunBatPath";
            this.lblTracksureRunBatPath.Text     = "Tracksure Folder (run.bat is deployed here after embedding succeeds)";

            this.txtTracksureRunBatPath.Location = new System.Drawing.Point(10, 310);
            this.txtTracksureRunBatPath.Name     = "txtTracksureRunBatPath";
            this.txtTracksureRunBatPath.Size     = new System.Drawing.Size(400, 23);
            this.txtTracksureRunBatPath.TabIndex = 13;

            this.btnBrowseTracksureRunBat.Location              = new System.Drawing.Point(420, 309);
            this.btnBrowseTracksureRunBat.Name                  = "btnBrowseTracksureRunBat";
            this.btnBrowseTracksureRunBat.Size                  = new System.Drawing.Size(90, 26);
            this.btnBrowseTracksureRunBat.Text                  = "Browse…";
            this.btnBrowseTracksureRunBat.UseVisualStyleBackColor = true;
            this.btnBrowseTracksureRunBat.TabIndex              = 14;
            this.btnBrowseTracksureRunBat.Click += new System.EventHandler(this.btnBrowseTracksureRunBat_Click);

            // lblHint
            this.lblHint.AutoSize  = false;
            this.lblHint.ForeColor = System.Drawing.Color.Gray;
            this.lblHint.Location  = new System.Drawing.Point(20, 655);
            this.lblHint.Name      = "lblHint";
            this.lblHint.Size      = new System.Drawing.Size(520, 30);
            this.lblHint.Text      = "Changes are saved to the SQLite database. Restart the camera to apply the MindVision config path.";

            // btnSave
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(110)))), ((int)(((byte)(86)))));
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.Location  = new System.Drawing.Point(340, 695);
            this.btnSave.Name      = "btnSave";
            this.btnSave.Size      = new System.Drawing.Size(95, 32);
            this.btnSave.Text      = "💾  Save";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.TabIndex  = 13;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);

            // btnCancel
            this.btnCancel.Location = new System.Drawing.Point(445, 695);
            this.btnCancel.Name     = "btnCancel";
            this.btnCancel.Size     = new System.Drawing.Size(95, 32);
            this.btnCancel.Text     = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.TabIndex = 14;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);

            // CameraSettingsForm
            this.AcceptButton        = this.btnSave;
            this.CancelButton        = this.btnCancel;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode       = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize          = new System.Drawing.Size(560, 750);
            this.Controls.Add(this.lblRawImagePath);
            this.Controls.Add(this.txtRawImagePath);
            this.Controls.Add(this.btnBrowseRawPath);
            this.Controls.Add(this.lblCroppedImagePath);
            this.Controls.Add(this.txtCroppedImagePath);
            this.Controls.Add(this.btnBrowseCroppedPath);
            this.Controls.Add(this.lblScanApiUrl);
            this.Controls.Add(this.txtScanApiUrl);
            this.Controls.Add(this.lblMindVisionConfigPath);
            this.Controls.Add(this.txtMindVisionConfigPath);
            this.Controls.Add(this.btnBrowseMindVisionCfg);
            this.Controls.Add(this.grpEmbedding);
            this.Controls.Add(this.lblHint);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnCancel);
            this.Font            = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox     = false;
            this.MinimizeBox     = false;
            this.Name            = "CameraSettingsForm";
            this.StartPosition   = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text            = "⚙  Camera Settings";
            this.grpEmbedding.ResumeLayout(false);
            this.grpEmbedding.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
        #endregion

        // ---- Field declarations ----
        private System.Windows.Forms.Label    lblRawImagePath;
        private System.Windows.Forms.TextBox  txtRawImagePath;
        private System.Windows.Forms.Button   btnBrowseRawPath;
        private System.Windows.Forms.Label    lblCroppedImagePath;
        private System.Windows.Forms.TextBox  txtCroppedImagePath;
        private System.Windows.Forms.Button   btnBrowseCroppedPath;
        private System.Windows.Forms.Label    lblScanApiUrl;
        private System.Windows.Forms.TextBox  txtScanApiUrl;
        private System.Windows.Forms.Label    lblMindVisionConfigPath;
        private System.Windows.Forms.TextBox  txtMindVisionConfigPath;
        private System.Windows.Forms.Button   btnBrowseMindVisionCfg;
        private System.Windows.Forms.GroupBox grpEmbedding;
        private System.Windows.Forms.Label    lblDockerCapturingPath;
        private System.Windows.Forms.TextBox  txtDockerCapturingPath;
        private System.Windows.Forms.Button   btnBrowseDockerPath;
        private System.Windows.Forms.Label    lblGenerateEmbeddingPath;
        private System.Windows.Forms.TextBox  txtGenerateEmbeddingPath;
        private System.Windows.Forms.Button   btnBrowseEmbedPath;
        private System.Windows.Forms.Label    lblRunPath;
        private System.Windows.Forms.TextBox  txtRunPath;
        private System.Windows.Forms.Button   btnBrowseRunPath;
        private System.Windows.Forms.Label    lblStatusFilePath;
        private System.Windows.Forms.TextBox  txtStatusFilePath;
        private System.Windows.Forms.Button   btnBrowseStatusFile;
        private System.Windows.Forms.Label    lblTracksureRunBatPath;
        private System.Windows.Forms.TextBox  txtTracksureRunBatPath;
        private System.Windows.Forms.Button   btnBrowseTracksureRunBat;
        private System.Windows.Forms.Label    lblHint;
        private System.Windows.Forms.Button   btnSave;
        private System.Windows.Forms.Button   btnCancel;
    }
}
