using System;
using System.IO;
using System.Windows.Forms;
using ConfigEditor.Common;
using ConfigEditor.Repositories;
using ConfigEditor.Services;

namespace ConfigEditor
{
    /// <summary>
    /// Modal dialog that lets the user change every camera-tab pipeline knob:
    ///   * Raw image folder
    ///   * Cropped image folder (where API-processed frames land)
    ///   * Scan API endpoint
    ///   * Docker Capturing bat   — executed when the Start button is clicked
    ///   * Generate Embedding bat — executed when the Generate Embedding button is clicked
    ///   * Run bat                — executed after Generate Embedding completes
    ///
    /// All values are persisted via <see cref="CameraConfigDbRepository"/>
    /// (CameraPipeline table). Returns <see cref="DialogResult.OK"/> when the
    /// user clicked Save and the values were successfully written; the caller
    /// then re-reads them and refreshes the live services.
    /// </summary>
    public partial class CameraSettingsForm : Form
    {
        private readonly CameraConfigDbRepository _repo;

        public string RawImagePath            => txtRawImagePath.Text.Trim();
        public string CroppedImagePath        => txtCroppedImagePath.Text.Trim();
        public string ScanApiUrl              => txtScanApiUrl.Text.Trim();
        public string DockerCapturingPath     => txtDockerCapturingPath.Text.Trim();
        public string GenerateEmbeddingPath   => txtGenerateEmbeddingPath.Text.Trim();
        public string RunPath                 => txtRunPath.Text.Trim();
        public string EmbeddingStatusFilePath => txtStatusFilePath.Text.Trim();
        public string MindVisionConfigPath    => txtMindVisionConfigPath.Text.Trim();
        public string TracksureRunBatPath     => txtTracksureRunBatPath.Text.Trim();

        // Parameterless ctor exists only so Visual Studio's Designer can instantiate the form.
        public CameraSettingsForm() : this(new CameraConfigDbRepository(new DatabaseService())) { }

        public CameraSettingsForm(CameraConfigDbRepository repo)
        {
            InitializeComponent();
            _repo = repo ?? throw new ArgumentNullException(nameof(repo));

            // Seed the inputs with the persisted (or default) values.
            txtRawImagePath.Text          = _repo.GetRawImagePath();
            txtCroppedImagePath.Text      = _repo.GetCroppedImagePath();
            txtScanApiUrl.Text            = _repo.GetScanApiUrl();
            txtDockerCapturingPath.Text   = _repo.GetDockerCapturingPath();
            txtGenerateEmbeddingPath.Text = _repo.GetGenerateEmbeddingPath();
            txtRunPath.Text               = _repo.GetRunPath();
            txtStatusFilePath.Text        = _repo.GetEmbeddingStatusFilePath();
            txtMindVisionConfigPath.Text  = _repo.GetMindVisionConfigPath();
            txtTracksureRunBatPath.Text   = _repo.GetTracksureRunBatPath();

            // Brand palette: dark dialog backdrop + white labels, then
            // primary-button styling for every Browse / Save / Cancel.
            Theme.ApplyDarkBackgroundRecursive(this);
            Theme.ApplyToAllButtons(this);
        }

        // ---- Folder pickers (for image directories) ----

        private void btnBrowseRawPath_Click(object sender, EventArgs e)
            => BrowseFolderInto(txtRawImagePath, "Select folder where raw captured images will be saved");

        private void btnBrowseCroppedPath_Click(object sender, EventArgs e)
            => BrowseFolderInto(txtCroppedImagePath, "Select folder where processed (cropped) images will be saved");

        private void BrowseFolderInto(TextBox target, string description)
        {
            using FolderBrowserDialog fbd = new FolderBrowserDialog
            {
                Description         = description,
                ShowNewFolderButton = true,
            };
            if (!string.IsNullOrWhiteSpace(target.Text))
            {
                try { fbd.SelectedPath = target.Text; }
                catch { /* invalid path -- ignore and start at default */ }
            }
            if (fbd.ShowDialog(this) == DialogResult.OK)
                target.Text = fbd.SelectedPath;
        }

        // ---- File pickers (for .bat files) ----

        private void btnBrowseDockerPath_Click(object sender, EventArgs e)
            => BrowseBatFileInto(txtDockerCapturingPath, "Select Docker Capturing .bat file");

        private void btnBrowseEmbedPath_Click(object sender, EventArgs e)
            => BrowseBatFileInto(txtGenerateEmbeddingPath, "Select Generate Embedding .bat file");

        private void btnBrowseRunPath_Click(object sender, EventArgs e)
            => BrowseBatFileInto(txtRunPath, "Select Run .bat file");

        /// <summary>
        /// Pick the Tracksure deployment FOLDER where the run.bat will be
        /// copied after a successful Generate Embedding. The actual file
        /// name on disk is always "run.bat" -- only the parent folder is
        /// configurable here. A folder picker (not file picker) reflects
        /// that constraint to the operator.
        /// </summary>
        private void btnBrowseTracksureRunBat_Click(object sender, EventArgs e)
        {
            using FolderBrowserDialog fbd = new FolderBrowserDialog
            {
                Description         = "Select the Tracksure folder where run.bat will be deployed",
                ShowNewFolderButton = true,
            };

            // Pre-seed with the current value when it looks like a usable folder.
            string current = txtTracksureRunBatPath.Text.Trim();
            if (!string.IsNullOrWhiteSpace(current))
            {
                try
                {
                    // Accept either a folder ("D:\Tracksure\Binaries\Debug") or
                    // an old file value ("…\run.bat") -- in the latter case
                    // we open the picker on the file's parent directory.
                    string candidate = current;
                    if (System.IO.File.Exists(candidate))
                        candidate = Path.GetDirectoryName(candidate) ?? candidate;
                    if (Directory.Exists(candidate))
                        fbd.SelectedPath = candidate;
                }
                catch { /* invalid path -- ignore */ }
            }

            if (fbd.ShowDialog(this) == DialogResult.OK)
                txtTracksureRunBatPath.Text = fbd.SelectedPath;
        }

        private void btnBrowseStatusFile_Click(object sender, EventArgs e)
            => BrowseFileInto(txtStatusFilePath, "Select Embedding Status file",
                              "Text files|*.txt;*.log|All files|*.*");

        /// <summary>
        /// Pre-seeds the picker with the MindVision Viewer's default config folder
        /// (C:\Program Files (x86)\MindVision\Camera\Configs) so the operator can
        /// pick a "&lt;SerialNumber&gt;-Group0.config" file in two clicks.
        /// </summary>
        private void btnBrowseMindVisionCfg_Click(object sender, EventArgs e)
        {
            using OpenFileDialog ofd = new OpenFileDialog
            {
                Title  = "Select MindVision Camera Config (.config)",
                Filter = "MindVision config|*.config|All files|*.*",
            };

            const string viewerDefaultDir = @"C:\Program Files (x86)\MindVision\Camera\Configs";
            string current = txtMindVisionConfigPath.Text.Trim();

            if (!string.IsNullOrWhiteSpace(current))
            {
                try
                {
                    string? dir = Path.GetDirectoryName(current);
                    if (!string.IsNullOrEmpty(dir) && Directory.Exists(dir))
                        ofd.InitialDirectory = dir;
                    ofd.FileName = Path.GetFileName(current);
                }
                catch { /* invalid path — fall through to default */ }
            }

            if (string.IsNullOrWhiteSpace(ofd.InitialDirectory) &&
                Directory.Exists(viewerDefaultDir))
            {
                ofd.InitialDirectory = viewerDefaultDir;
            }

            if (ofd.ShowDialog(this) == DialogResult.OK)
                txtMindVisionConfigPath.Text = ofd.FileName;
        }

        private void BrowseBatFileInto(TextBox target, string title)
            => BrowseFileInto(target, title, "Batch files|*.bat;*.cmd|All files|*.*");

        /// <summary>
        /// Shared OpenFileDialog helper for the .bat / .txt path inputs. Pre-seeds
        /// the picker with the current field value when the directory still exists.
        /// </summary>
        private void BrowseFileInto(TextBox target, string title, string filter)
        {
            using OpenFileDialog ofd = new OpenFileDialog
            {
                Title  = title,
                Filter = filter,
            };
            if (!string.IsNullOrWhiteSpace(target.Text))
            {
                try
                {
                    string? dir = Path.GetDirectoryName(target.Text);
                    if (!string.IsNullOrEmpty(dir) && Directory.Exists(dir))
                        ofd.InitialDirectory = dir;
                    ofd.FileName = Path.GetFileName(target.Text);
                }
                catch { /* invalid path — ignore */ }
            }
            if (ofd.ShowDialog(this) == DialogResult.OK)
                target.Text = ofd.FileName;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(RawImagePath))
                {
                    Validate(txtRawImagePath, "Raw Image Path cannot be empty.");
                    return;
                }
                if (string.IsNullOrWhiteSpace(CroppedImagePath))
                {
                    Validate(txtCroppedImagePath, "Cropped Image Path cannot be empty.");
                    return;
                }
                if (string.IsNullOrWhiteSpace(ScanApiUrl))
                {
                    Validate(txtScanApiUrl, "Scan API Endpoint cannot be empty.");
                    return;
                }

                // The three .bat paths are *not* required at save time. The
                // operator might fill them in later. They're validated at the
                // point of execution (Start / Generate Embedding clicks).

                _repo.Save(
                    RawImagePath,
                    CroppedImagePath,
                    ScanApiUrl,
                    DockerCapturingPath,
                    GenerateEmbeddingPath,
                    RunPath,
                    EmbeddingStatusFilePath,
                    MindVisionConfigPath,
                    TracksureRunBatPath);

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Could not save settings:\n" + ex.Message,
                    "Save Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Validate(Control focus, string message)
        {
            MessageBox.Show(this, message, "Validation",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            focus.Focus();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
