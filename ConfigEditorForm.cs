using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

using ConfigEditor.Common;
using ConfigEditor.Models;
using ConfigEditor.Repositories;
using ConfigEditor.Services;
using ConfigEditor.Services.Cameras;
using ConfigEditor.Services.ImageProcessing;

namespace ConfigEditor
{
    /// <summary>
    /// Thin UI shell. ConfigEditorForm owns no business logic of its own --
    /// it wires controls to repositories (SQLite for the live store + XML for
    /// imports), cameras, and the image processor.
    ///
    /// Storage model:
    ///   * All three tabs (Hardware / Product / Camera) now persist to the
    ///     SQLite database managed by <see cref="DatabaseService"/>.
    ///   * The legacy XML repositories (<see cref="SettingsRepository"/> and
    ///     <see cref="WeightDataRepository"/>) are kept for the "Import from
    ///     XML" buttons on the Hardware and Product tabs — they read the XML
    ///     into the in-memory model, the UI is populated from that model, and
    ///     the user's Save click upserts the values into SQLite.
    ///
    /// To add a new camera in the future, instantiate another <see cref="ICamera"/>
    /// implementation and add it to <see cref="_cameras"/>. To swap the image-processing
    /// backend, construct a different <see cref="IImageProcessor"/> (e.g. a web-port API
    /// client) and pass it to <see cref="WireCamera"/>.
    /// </summary>
    public partial class ConfigEditorForm : Form
    {
        // ---- Configuration constants ----
        private const string DefaultSettingsPath   = "Settings.xml";
        private const string DefaultWeightDataPath = "WeightDatas.xml";

        // ---- Services ----
        private readonly DatabaseService             _database;
        private readonly HardwareConfigDbRepository  _hardwareDb;
        private readonly ProductConfigDbRepository   _productDb;
        private readonly CameraConfigDbRepository    _cameraDb;
        private readonly CapturedImageRepository     _capturedImagesDb;

        /// <summary>
        /// Set to true when the operator clicks the title-bar Log Out button.
        /// Program.Main inspects this flag after Application.Run returns to
        /// decide whether to re-show the login dialog or exit the app entirely.
        /// </summary>
        public bool LogoutRequested { get; private set; }

        // Step 2 selection state. Maps the CapturedImage.Id we cached on each
        // thumbnail's Tag to a "selected" flag. The Delete Selected button
        // operates on this set; toggling Select All clears or fills it.
        private readonly System.Collections.Generic.HashSet<long> _selectedEmbedIds
            = new System.Collections.Generic.HashSet<long>();
        // Cached list of CapturedImage rows currently displayed in flpEmbedImages.
        // Lets the Delete handler look up RawImagePath / CroppedImagePath without
        // re-querying the DB row-by-row.
        private System.Collections.Generic.List<Models.CapturedImage> _currentEmbedRows
            = new System.Collections.Generic.List<Models.CapturedImage>();
        // Tile selection colours, declared once so single-click toggle and
        // Select All keep visuals consistent.
        private static readonly System.Drawing.Color TileSelectedBg
            = System.Drawing.Color.FromArgb(15, 110, 86);   // brand teal
        private static readonly System.Drawing.Color TileUnselectedBg
            = System.Drawing.Color.FromArgb(40, 60, 60);    // slightly lighter than the page bg

        // XML repositories — kept for the "Import from XML" flow.
        private readonly SettingsRepository    _xmlSettingsRepo;
        private readonly WeightDataRepository  _xmlWeightsRepo;

        private readonly List<ICamera> _cameras = new List<ICamera>();
        private IImageProcessor _imageProcessor;
        private ImageStore      _imageStore;          // raw frames straight off the camera
        private ImageStore      _croppedImageStore;   // post-processing bitmap returned by the scan API

        public ConfigEditorForm()
        {
            InitializeComponent();

            // SQLite-backed live storage for all three tabs.
            _database         = new DatabaseService();
            _hardwareDb       = new HardwareConfigDbRepository(_database);
            _productDb        = new ProductConfigDbRepository(_database);
            _cameraDb         = new CameraConfigDbRepository(_database);
            _capturedImagesDb = new CapturedImageRepository(_database);

            // XML repositories are only used for the "Import from XML" buttons.
            _xmlSettingsRepo = new SettingsRepository(DefaultSettingsPath);
            _xmlWeightsRepo  = new WeightDataRepository(DefaultWeightDataPath);

            // Camera pipeline reads its settings from the DB.
            _imageStore        = new ImageStore(_cameraDb.GetRawImagePath());
            _croppedImageStore = new ImageStore(_cameraDb.GetCroppedImagePath());
            _imageProcessor    = new ScanApiClient(_cameraDb.GetScanApiUrl());

            LoadHardwareFromDb();
            LoadProductFromDb();
            LoadCameraProducts();
            LoadEmbedProducts();
            // LoadCameraProducts → SelectedValueChanged → RefreshCapturedImagesGrid
            // is the normal trigger, but call it explicitly here too in case
            // the dropdown ends up with no items (or no selection change fires).
            RefreshCapturedImagesGrid();
            RefreshEmbedThumbnails();

            // Apply the brand palette across the whole form: dark backdrop on
            // every container, white text on every label/checkbox, and the
            // matching button + tab styling. Done as the last step in the
            // ctor so Designer-set palettes get overwritten consistently.
            Theme.ApplyDarkBackgroundRecursive(this);
            Theme.ApplyToAllButtons(this);

            // Make the custom title bar act like a real one -- drag the form by
            // clicking anywhere on the strip or the title label. The two buttons
            // (Logout / Close) are intentionally NOT included so a button click
            // doesn't accidentally start a drag.
            pnlTitleBar.MouseDown += TitleBar_MouseDown;
            lblAppTitle.MouseDown += TitleBar_MouseDown;

            // The Close button gets the danger-red treatment so it visually
            // separates from the brand-teal Logout. ApplyToAllButtons would
            // otherwise leave both at the same primary colour.
            StyleDangerButton(btnTitleClose);

            // Hook the FormClosing event so cleanup runs no matter HOW the form
            // is dismissed (Alt+F4, taskbar context menu close, system shutdown).
            this.FormClosing += (_, __) => CleanupHardware();
            Theme.StyleTabControl(tabControl1);
            // Sub-tabs inside Camera Config — Step 1 (capture) and Step 2
            // (generate embedding). Same brand owner-draw treatment, but
            // each step header takes 50 % of the tab strip width and uses
            // a larger bold font.
            Theme.StyleStepTabControl(tabCameraSteps);

            // UI cleanup — the textual headers and the always-on sensor
            // trigger checkbox were noise. Keep the controls around so the
            // backing logic doesn't have to change, but hide them visually
            // for a minimal Step 1 layout. lblCameraProduct stays visible —
            // it sits to the left of the centred dropdown as a label.
            lblCameraDetails.Visible        = false;
            chkHardwareTrigger.Visible      = false;

            // Image preview labels and the captured-images header are now visible
            // again -- the operator asked to see "Raw Image" / "Cropped Image"
            // captions above the preview boxes and a header above the grid.
            lblRawCamera.Visible            = true;
            lblRawCamera.Font               = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblCroppedCamera.Visible        = true;
            lblCroppedCamera.Font           = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblCapturedImagesHeader.Visible = true;
            lblCapturedImagesHeader.Font    = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblCapturedImagesHeader.Text    = "📋  Captured Images";

            // Step 1 layout — everything sits as if on a centred column:
            //   row 1 — product dropdown (top-centre, with the gear icon
            //           pinned to the top-right corner of the page)
            //   row 2 — raw + cropped previews, centred as a pair
            //   row 3 — Start / Stop buttons, centred
            //   row 4 — captured-images grid, filling the remaining bottom
            // The function runs on every parent resize so the maximised
            // form lays out correctly even when WinForms jumps straight to
            // FormWindowState.Maximized at launch.
            void LayoutStep1()
            {
                int W = tabStepCapture.ClientSize.Width;
                int H = tabStepCapture.ClientSize.Height;
                const int margin = 15;

                // Gear icon — always glued to the top-right corner.
                btnCameraSettings.Location = new Point(
                    Math.Max(0, W - btnCameraSettings.Width - margin),
                    margin);

                // "Select Product:" label + dropdown — centred as a pair at
                // the top of Step 1. The label sits to the left of the
                // dropdown and the whole group is horizontally centred.
                const int labelGap = 10;
                int pairWidth = lblCameraProduct.PreferredWidth + labelGap + cmbCameraProduct.Width;
                int pairX     = Math.Max(0, (W - pairWidth) / 2);
                cmbCameraProduct.Location = new Point(pairX + lblCameraProduct.PreferredWidth + labelGap, margin);
                // Vertically align the label baseline with the dropdown — the
                // label is ~22 px tall, dropdown is ~40 px, so we offset by
                // half the height difference.
                int labelY = margin + (cmbCameraProduct.Height - lblCameraProduct.Height) / 2;
                lblCameraProduct.Location = new Point(pairX, Math.Max(margin, labelY));

                // "Raw Image" / "Cropped Image" headers sit just above the
                // preview boxes, horizontally centred above each picturebox.
                const int imgGap = 24;
                int twoImagesWidth = picCamera.Width + imgGap + picCroppedCamera.Width;
                int imgX = Math.Max(0, (W - twoImagesWidth) / 2);
                int labelRowY = cmbCameraProduct.Bottom + 14;
                lblRawCamera.Location = new Point(
                    imgX + (picCamera.Width - lblRawCamera.PreferredWidth) / 2,
                    labelRowY);
                lblCroppedCamera.Location = new Point(
                    imgX + picCamera.Width + imgGap + (picCroppedCamera.Width - lblCroppedCamera.PreferredWidth) / 2,
                    labelRowY);

                // Raw + Cropped previews, side-by-side, centred below their labels.
                int imgY = labelRowY + lblRawCamera.PreferredHeight + 6;
                picCamera.Location        = new Point(imgX, imgY);
                picCroppedCamera.Location = new Point(imgX + picCamera.Width + imgGap, imgY);

                // Single Start/Stop toggle button, centred below the previews.
                int btnX = Math.Max(0, (W - btnStartCamera.Width) / 2);
                int btnY = picCamera.Bottom + 18;
                btnStartCamera.Location = new Point(btnX, btnY);

                // "Captured Images" header on the left, Select All checkbox +
                // Delete Selected button on the right, all above the grid.
                int headerY = btnStartCamera.Bottom + 14;
                lblCapturedImagesHeader.Location = new Point(margin, headerY);
                int deleteX = Math.Max(margin, W - btnDeleteCapturedSelected.Width - margin);
                btnDeleteCapturedSelected.Location = new Point(deleteX, headerY - 4);
                // Select All checkbox sits just to the LEFT of the Delete button.
                int chkX = Math.Max(margin, deleteX - chkCapturedSelectAll.Width - 20);
                chkCapturedSelectAll.Location = new Point(
                    chkX,
                    headerY + (btnDeleteCapturedSelected.Height - chkCapturedSelectAll.Height) / 2 - 4);

                // Captured-images grid — full width below the header row.
                int gridTop = headerY + Math.Max(lblCapturedImagesHeader.Height,
                                                 btnDeleteCapturedSelected.Height) + 6;
                int gridHeight = Math.Max(80, H - gridTop - margin);
                dgvCapturedImages.Location = new Point(margin, gridTop);
                dgvCapturedImages.Size     = new Size(Math.Max(200, W - margin * 2), gridHeight);
            }

            tabStepCapture.SizeChanged += (_, __) => LayoutStep1();
            this.Shown += (_, __) => LayoutStep1();
            LayoutStep1();

            // Step 2 layout — the Top / Fill / Bottom panels do most of the work,
            // we just keep the Generate Embedding button glued to the right edge
            // of the bottom strip on every resize.
            void LayoutStep2Bottom()
            {
                int stripW = pnlEmbedBottom.ClientSize.Width;
                int stripH = pnlEmbedBottom.ClientSize.Height;
                int pad    = 20;
                btnGenerateEmbedding.Location = new Point(
                    Math.Max(pad, stripW - btnGenerateEmbedding.Width - pad),
                    Math.Max(pad / 2, (stripH - btnGenerateEmbedding.Height) / 2));
            }
            pnlEmbedBottom.Resize += (_, __) => LayoutStep2Bottom();
            this.Shown            += (_, __) => LayoutStep2Bottom();
            LayoutStep2Bottom();

            // Step 2 top strip — the Select All checkbox and Delete Selected button
            // sit on the RIGHT side, but Anchor=Right alone is unreliable here
            // because tabStepEmbed is in an inactive TabPage at construction
            // time. Recompute their X positions explicitly on every Resize.
            void LayoutStep2Top()
            {
                int stripW = pnlEmbedTop.ClientSize.Width;
                int stripH = pnlEmbedTop.ClientSize.Height;
                int pad    = 20;

                // Delete button hugs the right edge.
                int btnX = Math.Max(pad, stripW - btnEmbedDeleteSelected.Width - pad);
                btnEmbedDeleteSelected.Location = new Point(
                    btnX,
                    Math.Max(pad / 2, (stripH - btnEmbedDeleteSelected.Height) / 2));

                // Select All checkbox sits immediately to the LEFT of the button.
                int chkX = Math.Max(pad, btnX - chkEmbedSelectAll.Width - 20);
                chkEmbedSelectAll.Location = new Point(
                    chkX,
                    Math.Max(pad / 2, (stripH - chkEmbedSelectAll.Height) / 2));
            }
            pnlEmbedTop.Resize += (_, __) => LayoutStep2Top();
            this.Shown         += (_, __) => LayoutStep2Top();
            LayoutStep2Top();

            // When the user first switches into Step 2 the TabPage finally gets
            // its real client size -- recompute layout for both strips so the
            // checkbox / Delete / Generate buttons land in the right place even
            // when the page wasn't visible at form construction time.
            tabCameraSteps.SelectedIndexChanged += (_, __) =>
            {
                if (tabCameraSteps.SelectedTab == tabStepEmbed)
                {
                    LayoutStep2Top();
                    LayoutStep2Bottom();
                }
            };

            // Style the two Delete-Selected buttons (Step 1 grid + Step 2 gallery)
            // with the brand danger tone so destructive actions stand apart from
            // the dark-teal primary buttons.
            StyleDangerButton(btnEmbedDeleteSelected);
            StyleDangerButton(btnDeleteCapturedSelected);

            // Wire Step-1 grid interactions: checkbox toggle keeps the Delete
            // button enabled state in sync, and clicking the checkbox header
            // toggles every row at once (master Select All).
            dgvCapturedImages.CellContentClick   += DgvCapturedImages_CellContentClick;
            dgvCapturedImages.CellValueChanged   += DgvCapturedImages_CellValueChanged;
            dgvCapturedImages.CurrentCellDirtyStateChanged += (_, __) =>
            {
                // Commit the checkbox edit immediately so CellValueChanged fires
                // on a single click rather than only when the cell loses focus.
                if (dgvCapturedImages.IsCurrentCellDirty)
                    dgvCapturedImages.CommitEdit(DataGridViewDataErrorContexts.Commit);
            };
            dgvCapturedImages.ColumnHeaderMouseClick += DgvCapturedImages_ColumnHeaderMouseClick;

            // Belt-and-suspenders: force the step-tabs strip to recompute
            // its 50/50 widths after the form has finished laying out.
            // The SizeChanged event normally handles this, but on a form
            // that opens Maximized the event sometimes fires with stale
            // dimensions, leaving the strip at design-time tab widths.
            this.Shown += (_, __) => Theme.UpdateStepTabsWidth(tabCameraSteps);
            tabCameraSteps.Resize += (_, __) => Theme.UpdateStepTabsWidth(tabCameraSteps);
        }

        // =====================================================================
        //  Hardware tab — SQLite + Import from XML
        // =====================================================================

        /// <summary>Load hardware config from SQLite into the UI on startup.</summary>
        private void LoadHardwareFromDb()
        {
            try
            {
                AppSettings s = _hardwareDb.Load();
                ApplySettingsToUi(s);
            }
            catch (Exception ex)
            {
                ShowError("Error loading Hardware config from database:\n" + ex.Message, "Load Error");
            }
        }

        /// <summary>
        /// Save click on the Hardware tab. Reads current UI state, performs an UPSERT
        /// against the HardwareConfig table — inserts when no row exists, updates when
        /// it does. This is identical regardless of whether the values came from the
        /// DB on startup or from an XML import.
        /// </summary>
        private void btnSaveHardware_Click(object sender, EventArgs e)
        {
            try
            {
                AppSettings s = ReadSettingsFromUi();
                _hardwareDb.Save(s);
                ShowInfo("Hardware configuration saved to database.", "Saved");
            }
            catch (Exception ex)
            {
                ShowError("Error saving Hardware config:\n" + ex.Message, "Save Error");
            }
        }

        /// <summary>
        /// "Import from XML" button on the Hardware tab. Picks a Settings.xml,
        /// reads it through the legacy XML repository, and fills the UI with the
        /// values. Nothing is persisted to the DB at this point — the user has to
        /// review and click Save, which then upserts into SQLite.
        /// </summary>
        private void btnBrowseSettings_Click(object sender, EventArgs e)
        {
            using OpenFileDialog ofd = new OpenFileDialog
            {
                Filter = "XML Files|*.xml",
                Title  = "Import Hardware Config from Settings.xml",
            };
            if (ofd.ShowDialog() != DialogResult.OK) return;

            try
            {
                _xmlSettingsRepo.Path = ofd.FileName;
                AppSettings s = _xmlSettingsRepo.Load();
                ApplySettingsToUi(s);
                ShowInfo(
                    "Imported values into the form.\n\nReview the fields, then click \"Save to Database\" to persist them.",
                    "Imported from XML");
            }
            catch (Exception ex)
            {
                ShowError("Error importing Settings.xml:\n" + ex.Message, "Import Error");
            }
        }

        /// <summary>Push an <see cref="AppSettings"/> instance into every bound control.</summary>
        private void ApplySettingsToUi(AppSettings s)
        {
            // Company
            txtCompanyName.Text       = s.Company.CompanyName;
            txtCompanyId.Text         = s.Company.CompanyId;
            txtState.Text             = s.Company.State;
            txtDistrict.Text          = s.Company.District;
            txtAddress.Text           = s.Company.Address;
            txtLat.Text               = s.Company.Lat;
            txtLon.Text               = s.Company.Lon;
            txtTcpIpAddress.Text      = s.Company.TcpIpAddress;
            txtTcpIpPort.Text         = s.Company.TcpIpPort;
            chkUseTcp.Checked         = s.Company.UseTcp;
            chkIsResetNegated.Checked = s.Company.IsResetNegated;
            txtCrateResetHour.Text    = s.Company.CrateResetHour;
            txtCrateResetMinute.Text  = s.Company.CrateResetMinute;

            // Camera
            txtCameraName.Text     = s.Camera.CameraName;
            txtCameraSerial.Text   = s.Camera.CameraSerial;
            txtCameraIP.Text       = s.Camera.CameraIP;
            txtCameraExposure.Text = s.Camera.Exposure;
            txtCameraGain.Text     = s.Camera.Gain;

            // Weight reader
            txtComPort.Text             = s.WeightReader.ComPort;
            txtBaudRate.Text            = s.WeightReader.BaudRate;
            cmbParity.Text              = s.WeightReader.Parity;
            txtDataBits.Text            = s.WeightReader.DataBits;
            cmbStopBits.Text            = s.WeightReader.StopBits;
            txtTriggerDelay.Text        = s.WeightReader.TriggerDelay;
            txtOnTime.Text              = s.WeightReader.OnTime;
            txtProcessTimeBuffer.Text   = s.WeightReader.ProcessTimeBuffer;
            txtPreWaitTime.Text         = s.WeightReader.PreWaitTime;
            txtPostWaitTime.Text        = s.WeightReader.PostWaitTime;
            txtIPAddress.Text           = s.WeightReader.IPAddress;
            txtHost.Text                = s.WeightReader.Host;
            txtPort.Text                = s.WeightReader.Port;
            chkUseSerialPort.Checked    = s.WeightReader.UseSerialPort;
            chkUseReject.Checked        = s.WeightReader.UseReject;
            chkUseModBus.Checked        = s.WeightReader.UseModBus;
            chkModBusTCP.Checked        = s.WeightReader.ModBusTCP;
            chkModBusRejection.Checked  = s.WeightReader.ModBusRejection;
            txtModBusIP.Text            = s.WeightReader.ModBusIP;
            txtModBusPort.Text          = s.WeightReader.ModBusPort;
            txtModBusDeviceId.Text      = s.WeightReader.ModBusDeviceId;
            txtModBusDelay.Text         = s.WeightReader.ModBusDelay;
            txtModBusTimeout.Text       = s.WeightReader.ModBusTimeout;

            // Shifts grid
            dgvShifts.Rows.Clear();
            foreach (ShiftInfo si in s.Shifts)
                dgvShifts.Rows.Add(si.ShiftName, si.Start, si.End);

            // S3
            txtBucketName.Text   = s.S3.BucketName;
            txtAWSRegion.Text    = s.S3.AWSRegion;
            txtAccessKey.Text    = s.S3.AccessKey;
            txtAccessSecret.Text = s.S3.AccessSecret;
            chkUseS3.Checked     = s.S3.UseS3;
        }

        /// <summary>Build an <see cref="AppSettings"/> from the current UI state. Inverse of <see cref="ApplySettingsToUi"/>.</summary>
        private AppSettings ReadSettingsFromUi()
        {
            var s = new AppSettings();

            // Company
            s.Company.CompanyName      = txtCompanyName.Text;
            s.Company.CompanyId        = txtCompanyId.Text;
            s.Company.State            = txtState.Text;
            s.Company.District         = txtDistrict.Text;
            s.Company.Address          = txtAddress.Text;
            s.Company.Lat              = txtLat.Text;
            s.Company.Lon              = txtLon.Text;
            s.Company.TcpIpAddress     = txtTcpIpAddress.Text;
            s.Company.TcpIpPort        = txtTcpIpPort.Text;
            s.Company.UseTcp           = chkUseTcp.Checked;
            s.Company.IsResetNegated   = chkIsResetNegated.Checked;
            s.Company.CrateResetHour   = txtCrateResetHour.Text;
            s.Company.CrateResetMinute = txtCrateResetMinute.Text;

            // Camera
            s.Camera.CameraName   = txtCameraName.Text;
            s.Camera.CameraSerial = txtCameraSerial.Text;
            s.Camera.CameraIP     = txtCameraIP.Text;
            s.Camera.Exposure     = txtCameraExposure.Text;
            s.Camera.Gain         = txtCameraGain.Text;

            // Weight reader
            s.WeightReader.ComPort           = txtComPort.Text;
            s.WeightReader.BaudRate          = txtBaudRate.Text;
            s.WeightReader.Parity            = cmbParity.Text;
            s.WeightReader.DataBits          = txtDataBits.Text;
            s.WeightReader.StopBits          = cmbStopBits.Text;
            s.WeightReader.TriggerDelay      = txtTriggerDelay.Text;
            s.WeightReader.OnTime            = txtOnTime.Text;
            s.WeightReader.ProcessTimeBuffer = txtProcessTimeBuffer.Text;
            s.WeightReader.PreWaitTime       = txtPreWaitTime.Text;
            s.WeightReader.PostWaitTime      = txtPostWaitTime.Text;
            s.WeightReader.IPAddress         = txtIPAddress.Text;
            s.WeightReader.Host              = txtHost.Text;
            s.WeightReader.Port              = txtPort.Text;
            s.WeightReader.UseSerialPort     = chkUseSerialPort.Checked;
            s.WeightReader.UseReject         = chkUseReject.Checked;
            s.WeightReader.UseModBus         = chkUseModBus.Checked;
            s.WeightReader.ModBusTCP         = chkModBusTCP.Checked;
            s.WeightReader.ModBusRejection   = chkModBusRejection.Checked;
            s.WeightReader.ModBusIP          = txtModBusIP.Text;
            s.WeightReader.ModBusPort        = txtModBusPort.Text;
            s.WeightReader.ModBusDeviceId    = txtModBusDeviceId.Text;
            s.WeightReader.ModBusDelay       = txtModBusDelay.Text;
            s.WeightReader.ModBusTimeout     = txtModBusTimeout.Text;

            // Shifts grid -> model
            foreach (DataGridViewRow row in dgvShifts.Rows)
            {
                if (row.IsNewRow) continue;
                s.Shifts.Add(new ShiftInfo
                {
                    ShiftName = row.Cells[0].Value?.ToString() ?? "",
                    Start     = row.Cells[1].Value?.ToString() ?? "",
                    End       = row.Cells[2].Value?.ToString() ?? "",
                });
            }

            // S3
            s.S3.UseS3        = chkUseS3.Checked;
            s.S3.BucketName   = txtBucketName.Text;
            s.S3.AWSRegion    = txtAWSRegion.Text;
            s.S3.AccessKey    = txtAccessKey.Text;
            s.S3.AccessSecret = txtAccessSecret.Text;

            return s;
        }

        // =====================================================================
        //  Product tab — SQLite + Import from XML
        // =====================================================================

        private void LoadProductFromDb()
        {
            try
            {
                WeightDataFile data = _productDb.Load();
                ApplyWeightDataToUi(data);
            }
            catch (Exception ex)
            {
                ShowError("Error loading Product config from database:\n" + ex.Message, "Load Error");
            }
        }

        /// <summary>
        /// Save click on the Product tab. Reads the grid + Default fields, performs
        /// an UPSERT on the ProductDefault row and a replace-all on ProductWeights.
        /// </summary>
        private void btnSaveProduct_Click(object sender, EventArgs e)
        {
            try
            {
                WeightDataFile data = ReadWeightDataFromUi();
                _productDb.Save(data);
                // The camera-tab dropdown is bound to ProductWeights — refresh
                // it so any add/edit/delete from this tab is visible immediately.
                LoadCameraProducts();
                LoadEmbedProducts();
                ShowInfo("Product configuration saved to database.", "Saved");
            }
            catch (Exception ex)
            {
                ShowError("Error saving Product config:\n" + ex.Message, "Save Error");
            }
        }

        /// <summary>
        /// "Import from XML" button on the Product tab. Same flow as Hardware: read
        /// XML -> populate UI -> user clicks Save to UPSERT into SQLite.
        /// </summary>
        private void btnBrowseWeights_Click(object sender, EventArgs e)
        {
            using OpenFileDialog ofd = new OpenFileDialog
            {
                Filter = "XML Files|*.xml",
                Title  = "Import Product Config from WeightDatas.xml",
            };
            if (ofd.ShowDialog() != DialogResult.OK) return;

            try
            {
                _xmlWeightsRepo.Path = ofd.FileName;
                WeightDataFile data = _xmlWeightsRepo.Load();
                ApplyWeightDataToUi(data);
                ShowInfo(
                    "Imported values into the form.\n\nReview the fields, then click \"Save to Database\" to persist them.",
                    "Imported from XML");
            }
            catch (Exception ex)
            {
                ShowError("Error importing WeightDatas.xml:\n" + ex.Message, "Import Error");
            }
        }

        private void ApplyWeightDataToUi(WeightDataFile data)
        {
            txtDefaultProduct.Text = data.Default.Product;
            txtDefaultMin.Text     = data.Default.MinWeight;
            txtDefaultMax.Text     = data.Default.MaxWeight;

            dgvWeights.Rows.Clear();
            foreach (WeightConfig w in data.Weights)
            {
                // Cell order must match the column order in the Designer:
                // Product Name, Product Class, Min Weight, Max Weight.
                dgvWeights.Rows.Add(w.Product, w.ProductClass, w.MinWeight, w.MaxWeight);
            }
        }

        // ---- Add / Edit / Delete row handlers ----
        //
        // The grid itself is read-only (see Designer). All mutations go through
        // the ProductWeightDialog. Nothing is committed to SQLite here — that
        // happens when the user clicks "Save to Database". This mirrors the
        // Default / Hardware tabs: dialogs and grid edits are in-memory only
        // until Save fires the UPSERT.

        private void btnAddProduct_Click(object sender, EventArgs e)
        {
            using var dlg = new ProductWeightDialog();
            if (dlg.ShowDialog(this) != DialogResult.OK) return;

            WeightConfig w = dlg.Value;
            int rowIndex = dgvWeights.Rows.Add(w.Product, w.ProductClass, w.MinWeight, w.MaxWeight);
            if (rowIndex >= 0)
            {
                dgvWeights.ClearSelection();
                dgvWeights.Rows[rowIndex].Selected = true;
                dgvWeights.FirstDisplayedScrollingRowIndex = rowIndex;
            }
        }

        private void btnEditProduct_Click(object sender, EventArgs e)
        {
            DataGridViewRow? row = GetSelectedWeightRow();
            if (row == null)
            {
                ShowInfo("Select a row in the grid to edit.", "No selection");
                return;
            }

            var existing = new WeightConfig
            {
                Product      = row.Cells[0].Value?.ToString() ?? "",
                ProductClass = row.Cells[1].Value?.ToString() ?? "",
                MinWeight    = row.Cells[2].Value?.ToString() ?? "",
                MaxWeight    = row.Cells[3].Value?.ToString() ?? "",
            };

            using var dlg = new ProductWeightDialog(existing);
            if (dlg.ShowDialog(this) != DialogResult.OK) return;

            WeightConfig updated = dlg.Value;
            row.Cells[0].Value = updated.Product;
            row.Cells[1].Value = updated.ProductClass;
            row.Cells[2].Value = updated.MinWeight;
            row.Cells[3].Value = updated.MaxWeight;
        }

        private void btnDeleteProduct_Click(object sender, EventArgs e)
        {
            DataGridViewRow? row = GetSelectedWeightRow();
            if (row == null)
            {
                ShowInfo("Select a row in the grid to delete.", "No selection");
                return;
            }

            string productName = row.Cells[0].Value?.ToString() ?? "(blank)";
            DialogResult choice = MessageBox.Show(
                this,
                $"Delete product weight row \"{productName}\"?\n\nThe change is not written to the database until you click \"Save to Database\".",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);
            if (choice != DialogResult.Yes) return;

            dgvWeights.Rows.Remove(row);
        }

        /// <summary>Double-clicking a row is a shortcut for Edit.</summary>
        private void dgvWeights_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return; // header click
            dgvWeights.ClearSelection();
            dgvWeights.Rows[e.RowIndex].Selected = true;
            btnEditProduct_Click(sender, EventArgs.Empty);
        }

        /// <summary>Returns the currently selected weight row, or null when nothing is selected.</summary>
        private DataGridViewRow? GetSelectedWeightRow()
        {
            if (dgvWeights.SelectedRows.Count > 0)
                return dgvWeights.SelectedRows[0];

            if (dgvWeights.CurrentRow != null && !dgvWeights.CurrentRow.IsNewRow)
                return dgvWeights.CurrentRow;

            return null;
        }

        private WeightDataFile ReadWeightDataFromUi()
        {
            var data = new WeightDataFile();
            data.Default.Product   = txtDefaultProduct.Text;
            data.Default.MinWeight = txtDefaultMin.Text;
            data.Default.MaxWeight = txtDefaultMax.Text;
            // The Default Weight Range group has no Class textbox by design
            // (it's a fallback row). Auto-derive so the persisted column is
            // never blank.
            data.Default.ProductClass = WeightConfig.DeriveClassFromName(txtDefaultProduct.Text);

            // Cell indices follow the column order in the Designer:
            //   0 = Product Name, 1 = Product Class, 2 = Min Weight, 3 = Max Weight.
            foreach (DataGridViewRow row in dgvWeights.Rows)
            {
                if (row.IsNewRow) continue;
                data.Weights.Add(new WeightConfig
                {
                    Product      = row.Cells[0].Value?.ToString() ?? "",
                    ProductClass = row.Cells[1].Value?.ToString() ?? "",
                    MinWeight    = row.Cells[2].Value?.ToString() ?? "",
                    MaxWeight    = row.Cells[3].Value?.ToString() ?? "",
                });
            }
            return data;
        }

        // =====================================================================
        //  Camera control  (Camera tab)
        // =====================================================================

        /// <summary>
        /// Repopulate the camera-tab product dropdown from the SQLite
        /// ProductWeights table. The dropdown shows the human-readable
        /// Product Name (DisplayMember), while <see cref="ComboBox.SelectedValue"/>
        /// exposes the machine-friendly Product Class — that's the value the
        /// scan API expects.
        ///
        /// Called on form construction and again when the user activates the
        /// Camera tab (so newly added/edited products show up without an app
        /// restart). The user's current selection is preserved when possible
        /// across reloads via the captured ProductClass.
        /// </summary>
        private void LoadCameraProducts()
        {
            // Remember the currently selected ProductClass so we can restore
            // selection after the rebind.
            string? previousClass = cmbCameraProduct.SelectedValue as string;

            List<WeightConfig> products;
            try
            {
                products = _productDb.Load().Weights;
            }
            catch (Exception ex)
            {
                Console.WriteLine("LoadCameraProducts: failed to read ProductWeights — " + ex.Message);
                products = new List<WeightConfig>();
            }

            // Drop blank rows defensively — a product with no class can't be
            // sent to the API anyway.
            products = products
                .Where(p => !string.IsNullOrWhiteSpace(p.Product) || !string.IsNullOrWhiteSpace(p.ProductClass))
                .ToList();

            // If the table is empty for some reason (user wiped it), fall back
            // to a single "Other" entry so the dropdown is never empty.
            if (products.Count == 0)
                products.Add(new WeightConfig { Product = "Other", ProductClass = "Other" });

            cmbCameraProduct.DataSource    = null; // clears any prior binding first
            cmbCameraProduct.DisplayMember = nameof(WeightConfig.Product);
            cmbCameraProduct.ValueMember   = nameof(WeightConfig.ProductClass);
            cmbCameraProduct.DataSource    = products;

            // Restore the prior selection by ProductClass when present.
            if (!string.IsNullOrEmpty(previousClass))
            {
                int idx = products.FindIndex(p =>
                    string.Equals(p.ProductClass, previousClass, StringComparison.OrdinalIgnoreCase));
                if (idx >= 0) cmbCameraProduct.SelectedIndex = idx;
            }
        }

        /// <summary>
        /// Reload the camera-tab product list whenever the user switches into
        /// the Camera tab. Cheaper than a global watcher and ensures changes
        /// made on the Product tab (via Add/Edit/Delete) are reflected even if
        /// the user forgot to click Save on the Product tab first — though in
        /// that case only the persisted rows show up, which is the right
        /// behaviour for a DB-backed dropdown.
        /// </summary>
        private void tabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (tabControl1.SelectedTab == tabCamera)
            {
                LoadCameraProducts();
                LoadEmbedProducts();
                RefreshCapturedImagesGrid();
                RefreshEmbedThumbnails();
            }
        }

        /// <summary>Fires when the user picks a different product in the dropdown.</summary>
        private void cmbCameraProduct_SelectedValueChanged(object sender, EventArgs e)
        {
            RefreshCapturedImagesGrid();
        }

        /// <summary>Fires when the user picks a different product in the Step 2 dropdown.</summary>
        private void cmbEmbedProduct_SelectedValueChanged(object sender, EventArgs e)
        {
            RefreshEmbedThumbnails();
        }

        /// <summary>
        /// Mirror of <see cref="LoadCameraProducts"/> but for the Step 2 dropdown.
        /// Kept as a separate method so the two dropdowns can hold independent
        /// selections -- the operator may be capturing one SKU while reviewing
        /// embeddings for a different one.
        /// </summary>
        private void LoadEmbedProducts()
        {
            if (cmbEmbedProduct == null) return;

            string? previousClass = cmbEmbedProduct.SelectedValue as string;

            List<WeightConfig> products;
            try
            {
                products = _productDb.Load().Weights;
            }
            catch (Exception ex)
            {
                Console.WriteLine("LoadEmbedProducts: failed to read ProductWeights — " + ex.Message);
                products = new List<WeightConfig>();
            }

            products = products
                .Where(p => !string.IsNullOrWhiteSpace(p.Product) || !string.IsNullOrWhiteSpace(p.ProductClass))
                .ToList();

            if (products.Count == 0)
                products.Add(new WeightConfig { Product = "Other", ProductClass = "Other" });

            cmbEmbedProduct.DataSource    = null;
            cmbEmbedProduct.DisplayMember = nameof(WeightConfig.Product);
            cmbEmbedProduct.ValueMember   = nameof(WeightConfig.ProductClass);
            cmbEmbedProduct.DataSource    = products;

            if (!string.IsNullOrEmpty(previousClass))
            {
                int idx = products.FindIndex(p =>
                    string.Equals(p.ProductClass, previousClass, StringComparison.OrdinalIgnoreCase));
                if (idx >= 0) cmbEmbedProduct.SelectedIndex = idx;
            }
        }

        /// <summary>
        /// Populate <see cref="flpEmbedImages"/> with thumbnail tiles of every
        /// cropped image stored against the currently-selected ProductClass.
        /// Each tile is a Panel (selection chrome) wrapping a PictureBox; clicking
        /// the tile toggles selection, double-clicking opens the full image.
        /// Existing tiles are disposed first so the panel never leaks GDI
        /// handles or holds stale picture refs across refreshes.
        /// </summary>
        private void RefreshEmbedThumbnails()
        {
            if (flpEmbedImages == null || _capturedImagesDb == null) return;

            // Drop any previously-tracked selection -- the IDs may not exist
            // after a refresh (e.g., new captures arrived or rows were deleted).
            _selectedEmbedIds.Clear();
            if (chkEmbedSelectAll != null)
            {
                chkEmbedSelectAll.CheckedChanged -= chkEmbedSelectAll_CheckedChanged;
                chkEmbedSelectAll.Checked = false;
                chkEmbedSelectAll.CheckedChanged += chkEmbedSelectAll_CheckedChanged;
            }
            UpdateEmbedDeleteButtonState();

            // Dispose the previous batch of tiles. Each tile owns a PictureBox
            // whose Image was loaded from disk -- it must be disposed explicitly
            // or the GDI handle leaks even after the Panel is dropped.
            flpEmbedImages.SuspendLayout();
            foreach (Control c in flpEmbedImages.Controls)
            {
                DisposeTileRecursive(c);
            }
            flpEmbedImages.Controls.Clear();

            string productClass = cmbEmbedProduct.SelectedValue as string ?? string.Empty;
            if (string.IsNullOrEmpty(productClass))
            {
                _currentEmbedRows = new List<CapturedImage>();
                flpEmbedImages.ResumeLayout();
                return;
            }

            try
            {
                _currentEmbedRows = _capturedImagesDb.ListByProductClass(productClass);
            }
            catch (Exception ex)
            {
                Console.WriteLine("RefreshEmbedThumbnails: " + ex.Message);
                _currentEmbedRows = new List<CapturedImage>();
                flpEmbedImages.ResumeLayout();
                return;
            }

            const int thumbW = 200;
            const int thumbH = 160;
            foreach (CapturedImage row in _currentEmbedRows)
            {
                if (string.IsNullOrWhiteSpace(row.CroppedImagePath) ||
                    !System.IO.File.Exists(row.CroppedImagePath))
                {
                    continue;
                }

                // Outer Panel acts as the selection-highlight frame around the
                // PictureBox. Tile.Tag holds the row Id so the delete handler
                // can re-resolve the file paths from _currentEmbedRows.
                Panel tile = new Panel
                {
                    Width     = thumbW + 8,
                    Height    = thumbH + 8,
                    Margin    = new Padding(6),
                    Padding   = new Padding(4),
                    BackColor = TileUnselectedBg,
                    Tag       = row.Id,
                    Cursor    = Cursors.Hand,
                };

                PictureBox pb = new PictureBox
                {
                    Dock        = DockStyle.Fill,
                    SizeMode    = PictureBoxSizeMode.Zoom,
                    BorderStyle = BorderStyle.None,
                    BackColor   = System.Drawing.Color.Black,
                    Cursor      = Cursors.Hand,
                };

                try
                {
                    // Load via a FileStream copy so the on-disk file is NOT held
                    // open by GDI -- Image.FromFile keeps a lock for the bitmap's
                    // lifetime, which prevents the capture pipeline from
                    // overwriting / rotating the file later.
                    using var fs  = new System.IO.FileStream(row.CroppedImagePath, System.IO.FileMode.Open, System.IO.FileAccess.Read);
                    using var src = Image.FromStream(fs);
                    pb.Image = new Bitmap(src);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Thumbnail load failed for {row.CroppedImagePath}: {ex.Message}");
                    pb.Image = null;
                }

                long rowId         = row.Id;
                string fullPath    = row.CroppedImagePath;

                // Single click anywhere on the tile (frame OR picture) toggles
                // selection. Double-click opens the full-size image -- WinForms
                // suppresses the second Click in a DoubleClick sequence on the
                // same control, so the toggle-then-open ordering is well-defined.
                EventHandler clickToggle = (_, __) => ToggleEmbedTileSelection(tile, rowId);
                EventHandler dblOpen     = (_, __) =>
                {
                    try
                    {
                        System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                        {
                            FileName        = fullPath,
                            UseShellExecute = true,
                        });
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("Could not open thumbnail: " + ex.Message);
                    }
                };

                tile.Click       += clickToggle;
                pb.Click         += clickToggle;
                tile.DoubleClick += dblOpen;
                pb.DoubleClick   += dblOpen;

                tile.Controls.Add(pb);
                flpEmbedImages.Controls.Add(tile);
            }

            flpEmbedImages.ResumeLayout();
        }

        /// <summary>
        /// Toggle the selection state of a single tile and update the bottom-bar
        /// Delete button's Enabled state. Also keeps Select All in sync when the
        /// user manually toggles every (or no) tile.
        /// </summary>
        private void ToggleEmbedTileSelection(Panel tile, long rowId)
        {
            bool nowSelected;
            if (_selectedEmbedIds.Contains(rowId))
            {
                _selectedEmbedIds.Remove(rowId);
                nowSelected = false;
            }
            else
            {
                _selectedEmbedIds.Add(rowId);
                nowSelected = true;
            }
            tile.BackColor = nowSelected ? TileSelectedBg : TileUnselectedBg;
            UpdateEmbedDeleteButtonState();
            SyncSelectAllCheckboxWithTiles();
        }

        /// <summary>Walks the tile control tree disposing every Image we loaded.</summary>
        private static void DisposeTileRecursive(Control c)
        {
            if (c is PictureBox pb && pb.Image != null)
            {
                pb.Image.Dispose();
                pb.Image = null;
            }
            foreach (Control child in c.Controls)
                DisposeTileRecursive(child);
            c.Dispose();
        }

        /// <summary>Enable the Delete button only when at least one tile is selected.</summary>
        private void UpdateEmbedDeleteButtonState()
        {
            if (btnEmbedDeleteSelected != null)
                btnEmbedDeleteSelected.Enabled = _selectedEmbedIds.Count > 0;
        }

        /// <summary>
        /// After a per-tile toggle, the Select All checkbox should reflect the
        /// aggregate state: checked if every visible tile is selected, unchecked
        /// otherwise. Done without firing the CheckedChanged handler -- otherwise
        /// the auto-update would loop back and toggle every tile a second time.
        /// </summary>
        private void SyncSelectAllCheckboxWithTiles()
        {
            if (chkEmbedSelectAll == null) return;
            int total = flpEmbedImages.Controls.Count;
            bool allSelected = total > 0 && _selectedEmbedIds.Count == total;
            if (chkEmbedSelectAll.Checked == allSelected) return;

            chkEmbedSelectAll.CheckedChanged -= chkEmbedSelectAll_CheckedChanged;
            chkEmbedSelectAll.Checked = allSelected;
            chkEmbedSelectAll.CheckedChanged += chkEmbedSelectAll_CheckedChanged;
        }

        /// <summary>User toggled Select All -- mark every visible tile accordingly.</summary>
        private void chkEmbedSelectAll_CheckedChanged(object sender, EventArgs e)
        {
            bool select = chkEmbedSelectAll.Checked;
            flpEmbedImages.SuspendLayout();
            foreach (Control c in flpEmbedImages.Controls)
            {
                if (c is Panel tile && tile.Tag is long rowId)
                {
                    if (select) _selectedEmbedIds.Add(rowId);
                    else        _selectedEmbedIds.Remove(rowId);
                    tile.BackColor = select ? TileSelectedBg : TileUnselectedBg;
                }
            }
            flpEmbedImages.ResumeLayout();
            UpdateEmbedDeleteButtonState();
        }

        /// <summary>
        /// Delete every selected capture: the DB row, the raw image file, and
        /// the cropped image file. Confirms first; refreshes the gallery after.
        /// </summary>
        private void btnEmbedDeleteSelected_Click(object sender, EventArgs e)
        {
            if (_selectedEmbedIds.Count == 0) return;

            // Snapshot the rows we're about to wipe so the disk-side deletes
            // can run even if the DB call fails. Lookup by Id in the cached list.
            var idIndex = new Dictionary<long, CapturedImage>();
            foreach (var r in _currentEmbedRows) idIndex[r.Id] = r;

            var toDelete = new List<CapturedImage>();
            foreach (long id in _selectedEmbedIds)
                if (idIndex.TryGetValue(id, out var row)) toDelete.Add(row);

            if (toDelete.Count == 0) return;

            string product = cmbEmbedProduct.Text ?? "this product";
            DialogResult ok = MessageBox.Show(this,
                $"Delete {toDelete.Count} captured image(s) for '{product}'?" + Environment.NewLine +
                "Database rows AND the raw + cropped JPEG files will be permanently removed.",
                "Confirm delete",
                MessageBoxButtons.OKCancel, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2);
            if (ok != DialogResult.OK) return;

            int dbAffected   = 0;
            int filesDeleted = 0;
            int fileFailures = 0;

            try
            {
                dbAffected = _capturedImagesDb.DeleteByIds(toDelete.Select(r => r.Id));
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Failed to delete from database:" + Environment.NewLine + ex.Message,
                    "Delete Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return; // Don't touch the files if the DB delete failed -- we'd
                        // orphan rows that still point at deleted images.
            }

            foreach (CapturedImage row in toDelete)
            {
                foreach (string path in new[] { row.RawImagePath, row.CroppedImagePath })
                {
                    if (string.IsNullOrWhiteSpace(path)) continue;
                    try
                    {
                        if (System.IO.File.Exists(path))
                        {
                            System.IO.File.Delete(path);
                            filesDeleted++;
                        }
                    }
                    catch (Exception ex)
                    {
                        fileFailures++;
                        Console.WriteLine($"Could not delete '{path}': {ex.Message}");
                    }
                }
            }

            // Keep the Step 1 grid in sync if it was viewing the same product.
            RefreshCapturedImagesGrid();
            RefreshEmbedThumbnails();

            string msg = $"Deleted {dbAffected} row(s) from database; {filesDeleted} image file(s) removed.";
            if (fileFailures > 0)
                msg += Environment.NewLine + $"{fileFailures} file(s) could not be removed (see Output log).";
            MessageBox.Show(this, msg, "Delete complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        /// <summary>
        /// Repopulate <see cref="dgvCapturedImages"/> with rows from the
        /// CapturedImages table filtered by the currently selected
        /// ProductClass. Called on dropdown change, on tab switch, after a
        /// successful capture, and on form load.
        ///
        /// Defensive: if the repository hasn't been initialised yet
        /// (SelectedValueChanged can fire during InitializeComponent before
        /// the constructor body assigns _capturedImagesDb), bail out quietly.
        /// </summary>
        private void RefreshCapturedImagesGrid()
        {
            if (_capturedImagesDb == null || dgvCapturedImages == null) return;

            string productClass = cmbCameraProduct.SelectedValue as string ?? string.Empty;

            List<CapturedImage> rows;
            try
            {
                rows = string.IsNullOrEmpty(productClass)
                    ? new List<CapturedImage>()
                    : _capturedImagesDb.ListByProductClass(productClass);
            }
            catch (Exception ex)
            {
                Console.WriteLine("RefreshCapturedImagesGrid: " + ex.Message);
                rows = new List<CapturedImage>();
            }

            // AutoGenerateColumns is off; columns are bound via DataPropertyName.
            dgvCapturedImages.DataSource = rows;

            // Populate the Sr. No column (1-based) and reset the checkbox
            // column. Both columns are unbound, so we set their values directly
            // after the DataSource swap has materialised every row.
            for (int i = 0; i < dgvCapturedImages.Rows.Count; i++)
            {
                DataGridViewRow gridRow = dgvCapturedImages.Rows[i];
                gridRow.Cells[colCapSrNo.Index].Value   = (i + 1).ToString();
                gridRow.Cells[colCapSelect.Index].Value = false;
            }

            UpdateCapturedDeleteButtonState();
        }

        /// <summary>
        /// Single-click on a checkbox cell -- only react to the Select column.
        /// </summary>
        private void DgvCapturedImages_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (e.ColumnIndex != colCapSelect.Index) return;
            // CurrentCellDirtyStateChanged already commits the edit; the actual
            // state refresh runs in CellValueChanged below.
        }

        /// <summary>
        /// Checkbox value changed (commit happened) -- keep the Delete button's
        /// enabled state in sync with whether at least one row is now selected.
        /// </summary>
        private void DgvCapturedImages_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (e.ColumnIndex != colCapSelect.Index) return;
            UpdateCapturedDeleteButtonState();
        }

        /// <summary>
        /// Click on the Select column header acts as a master "toggle all": if
        /// every visible row is currently selected, deselect all; otherwise select
        /// all. Matches the affordance of Step 2's Select All checkbox.
        /// </summary>
        private void DgvCapturedImages_ColumnHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.ColumnIndex != colCapSelect.Index) return;
            if (dgvCapturedImages.Rows.Count == 0) return;

            // Determine target state: if everything is already selected, deselect
            // all; otherwise select all (matches the "next state" behaviour
            // operators expect from a tristate header click).
            bool allSelected = true;
            foreach (DataGridViewRow r in dgvCapturedImages.Rows)
            {
                if (!IsRowSelected(r)) { allSelected = false; break; }
            }
            bool target = !allSelected;
            foreach (DataGridViewRow r in dgvCapturedImages.Rows)
            {
                r.Cells[colCapSelect.Index].Value = target;
            }
            UpdateCapturedDeleteButtonState();
        }

        private static bool IsRowSelected(DataGridViewRow row)
        {
            object? v = row.Cells["colCapSelect"].Value;
            return v is bool b && b;
        }

        private void UpdateCapturedDeleteButtonState()
        {
            if (btnDeleteCapturedSelected == null) return;
            int selectedCount = 0;
            int total = dgvCapturedImages.Rows.Count;
            foreach (DataGridViewRow r in dgvCapturedImages.Rows)
                if (IsRowSelected(r)) selectedCount++;
            btnDeleteCapturedSelected.Enabled = selectedCount > 0;

            // Keep the master "Select All" checkbox state in sync with the row
            // checkboxes -- checked when every row is selected, unchecked
            // otherwise. The handler is detached / re-attached so this internal
            // update doesn't bounce back and re-toggle every row.
            if (chkCapturedSelectAll != null)
            {
                bool allSelected = total > 0 && selectedCount == total;
                if (chkCapturedSelectAll.Checked != allSelected)
                {
                    chkCapturedSelectAll.CheckedChanged -= chkCapturedSelectAll_CheckedChanged;
                    chkCapturedSelectAll.Checked = allSelected;
                    chkCapturedSelectAll.CheckedChanged += chkCapturedSelectAll_CheckedChanged;
                }
            }
        }

        /// <summary>
        /// User toggled the Step 1 master "Select All" checkbox — push the new
        /// state into every row's Select cell. UpdateCapturedDeleteButtonState
        /// fires off the CellValueChanged path and refreshes Delete button state.
        /// </summary>
        private void chkCapturedSelectAll_CheckedChanged(object sender, EventArgs e)
        {
            bool target = chkCapturedSelectAll.Checked;
            // Detach the per-cell change handler while we bulk-update -- otherwise
            // CellValueChanged would fire N times in a row, each one running
            // UpdateCapturedDeleteButtonState (which itself touches this checkbox).
            dgvCapturedImages.CellValueChanged -= DgvCapturedImages_CellValueChanged;
            foreach (DataGridViewRow r in dgvCapturedImages.Rows)
            {
                r.Cells[colCapSelect.Index].Value = target;
            }
            dgvCapturedImages.CellValueChanged += DgvCapturedImages_CellValueChanged;

            UpdateCapturedDeleteButtonState();
        }

        /// <summary>
        /// Delete every checked row from the Step 1 grid: DB row + raw JPEG +
        /// cropped JPEG. Shares the deletion logic with Step 2's gallery delete.
        /// </summary>
        private void btnDeleteCapturedSelected_Click(object sender, EventArgs e)
        {
            var toDelete = new List<CapturedImage>();
            foreach (DataGridViewRow r in dgvCapturedImages.Rows)
            {
                if (IsRowSelected(r) && r.DataBoundItem is CapturedImage row)
                    toDelete.Add(row);
            }
            if (toDelete.Count == 0) return;

            string product = cmbCameraProduct.Text ?? "this product";
            DialogResult ok = MessageBox.Show(this,
                $"Delete {toDelete.Count} captured image(s) for '{product}'?" + Environment.NewLine +
                "Database rows AND the raw + cropped JPEG files will be permanently removed.",
                "Confirm delete",
                MessageBoxButtons.OKCancel, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2);
            if (ok != DialogResult.OK) return;

            int dbAffected = 0;
            try
            {
                dbAffected = _capturedImagesDb.DeleteByIds(toDelete.Select(r => r.Id));
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Failed to delete from database:" + Environment.NewLine + ex.Message,
                    "Delete Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int filesDeleted = 0;
            int fileFailures = 0;
            foreach (CapturedImage row in toDelete)
            {
                foreach (string path in new[] { row.RawImagePath, row.CroppedImagePath })
                {
                    if (string.IsNullOrWhiteSpace(path)) continue;
                    try
                    {
                        if (System.IO.File.Exists(path))
                        {
                            System.IO.File.Delete(path);
                            filesDeleted++;
                        }
                    }
                    catch (Exception ex)
                    {
                        fileFailures++;
                        Console.WriteLine($"Could not delete '{path}': {ex.Message}");
                    }
                }
            }

            // Keep both views in sync after the wipe.
            RefreshCapturedImagesGrid();
            RefreshEmbedThumbnails();

            string msg = $"Deleted {dbAffected} row(s) from database; {filesDeleted} image file(s) removed.";
            if (fileFailures > 0)
                msg += Environment.NewLine + $"{fileFailures} file(s) could not be removed (see Output log).";
            MessageBox.Show(this, msg, "Delete complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // =====================================================================
        //  Custom title-bar plumbing
        // =====================================================================

        // Native Win32 calls used to make the borderless form draggable from
        // pnlTitleBar. Sending WM_NCLBUTTONDOWN+HT_CAPTION tells Windows the
        // form is being "captioned-clicked" -- the OS then runs its standard
        // drag loop, so we get system-native snap / Aero behaviour for free.
        [System.Runtime.InteropServices.DllImport("user32.dll")]
        private static extern bool ReleaseCapture();

        [System.Runtime.InteropServices.DllImport("user32.dll")]
        private static extern int SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);

        private const int WM_NCLBUTTONDOWN = 0xA1;
        private const int HT_CAPTION       = 0x2;

        private void TitleBar_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left) return;
            ReleaseCapture();
            SendMessage(this.Handle, WM_NCLBUTTONDOWN, HT_CAPTION, 0);
        }

        /// <summary>
        /// Title-bar Close button -- stop and dispose every camera, clear the
        /// preview boxes, then quit the application. CleanupHardware also runs
        /// via FormClosing, but calling it here too gives a tight feedback loop
        /// (camera light goes off before the form animates closed).
        /// </summary>
        private void btnTitleClose_Click(object sender, EventArgs e)
        {
            CleanupHardware();
            LogoutRequested = false;
            Application.Exit();
        }

        /// <summary>
        /// Title-bar Logout button -- same cleanup as Close, but sets
        /// <see cref="LogoutRequested"/> so Program.Main re-shows the login
        /// dialog instead of exiting the process.
        /// </summary>
        private void btnTitleLogout_Click(object sender, EventArgs e)
        {
            CleanupHardware();
            LogoutRequested = true;
            this.Close();
        }

        /// <summary>
        /// Stop every live camera, dispose hardware-backed resources, and clear
        /// the preview boxes. Idempotent: safe to call multiple times (Stop on
        /// an already-stopped camera is a no-op; Image.Dispose checks for null).
        ///
        /// Called from: Close button, Logout button, and FormClosing.
        /// </summary>
        private void CleanupHardware()
        {
            // Cameras own native SDK handles + a grabber thread -- stop and
            // dispose explicitly so MVCAMSDK_X64.dll releases the device.
            try
            {
                foreach (ICamera cam in _cameras)
                {
                    try { cam.Stop();    } catch { /* swallow per-camera errors */ }
                    try { cam.Dispose(); } catch { /* swallow per-camera errors */ }
                }
                _cameras.Clear();
            }
            catch (Exception ex)
            {
                Console.WriteLine("CleanupHardware (cameras) failed: " + ex.Message);
            }

            // Free the cached preview bitmaps -- they hold GDI handles that the
            // process would otherwise leak across logout/login cycles.
            try
            {
                if (picCamera != null && picCamera.Image != null)
                {
                    picCamera.Image.Dispose();
                    picCamera.Image = null;
                }
                if (picCroppedCamera != null && picCroppedCamera.Image != null)
                {
                    picCroppedCamera.Image.Dispose();
                    picCroppedCamera.Image = null;
                }
                // Step 2 thumbnail tiles each own a Bitmap loaded from disk.
                if (flpEmbedImages != null)
                {
                    foreach (Control c in flpEmbedImages.Controls)
                        DisposeTileRecursive(c);
                    flpEmbedImages.Controls.Clear();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("CleanupHardware (images) failed: " + ex.Message);
            }
        }

        /// <summary>
        /// Centralised danger-red styling for destructive buttons. Replaces the
        /// brand teal that <see cref="Theme.ApplyToAllButtons"/> would otherwise
        /// apply, while keeping the flat / white-border look consistent.
        /// </summary>
        private static void StyleDangerButton(Button btn)
        {
            if (btn == null) return;
            btn.BackColor = Theme.Danger;
            btn.ForeColor = Color.White;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize  = 1;
            btn.FlatAppearance.BorderColor = Color.White;
            btn.FlatAppearance.MouseOverBackColor =
                Color.FromArgb(Math.Min(255, Theme.Danger.R + 25),
                               Math.Min(255, Theme.Danger.G + 25),
                               Math.Min(255, Theme.Danger.B + 25));
            btn.UseVisualStyleBackColor = false;
        }

        /// <summary>
        /// Single toggle handler that drives both Start and Stop. Decides which
        /// branch to run based on whether any camera in <see cref="_cameras"/> is
        /// currently running, then flips the button's Text/Icon and disables /
        /// enables the product dropdown via <see cref="UpdateCameraToggleUi"/>.
        /// </summary>
        private void btnStartCamera_Click(object sender, EventArgs e)
        {
            bool isRunning = _cameras.Any(c => c.IsRunning);
            if (isRunning)
            {
                StopAllCameras();
            }
            else
            {
                StartAllCameras();
            }
        }

        /// <summary>
        /// Start branch of the toggle: lazily build the MindVision camera, wire it,
        /// kick off acquisition, then update UI state and launch the docker bat.
        /// </summary>
        private void StartAllCameras()
        {
            // Single-camera workflow today. To add more cameras in the future, instantiate
            // additional ICamera implementations and add them to _cameras the same way.
            if (_cameras.Count == 0)
            {
                ICamera cam = new BaslerCamera();

                // Camera hardware config (Name / Serial / IP / Exposure / Gain) lives on
                // the Hardware tab. Load the configuration and configure the camera.
                AppSettings settings = _hardwareDb.Load();
                cam.Configure(settings.Camera);
                WireCamera(cam);
                _cameras.Add(cam);
            }

            bool anyStarted = false;
            foreach (ICamera cam in _cameras)
            {
                if (cam.IsRunning) { anyStarted = true; continue; }
                if (cam.Start(out string message))
                {
                    anyStarted = true;
                    MessageBox.Show(message);
                }
                else
                {
                    MessageBox.Show(message);
                }
            }

            // Only flip the UI into "running" state when at least one camera actually
            // started. Otherwise keep the button as Start so the operator can retry.
            if (anyStarted)
            {
                UpdateCameraToggleUi(running: true);
                // Kick off the Docker capture workflow alongside the live camera —
                // the user wired this .bat to the Start click on the Camera tab.
                TryStartBat(_cameraDb.GetDockerCapturingPath(), "Docker Capturing");
            }
        }

        /// <summary>
        /// Stop branch of the toggle: stops every live camera, clears the preview
        /// boxes, then flips the button back to its Start state.
        /// </summary>
        private void StopAllCameras()
        {
            foreach (ICamera cam in _cameras)
                cam.Stop();

            // Clear both preview boxes so the screen doesn't keep showing the
            // last captured frame when the operator has stopped acquisition.
            if (picCamera.Image != null)
            {
                picCamera.Image.Dispose();
                picCamera.Image = null;
            }
            if (picCroppedCamera.Image != null)
            {
                picCroppedCamera.Image.Dispose();
                picCroppedCamera.Image = null;
            }

            UpdateCameraToggleUi(running: false);
            MessageBox.Show("Camera Stopped");
        }

        /// <summary>
        /// Flips the Start/Stop button's Text + icon and toggles the product
        /// dropdown's Enabled state. Centralised so any code path that changes
        /// the camera's running state can keep the UI in sync with one call.
        /// </summary>
        private void UpdateCameraToggleUi(bool running)
        {
            if (running)
            {
                btnStartCamera.Text = "■  Stop";
            }
            else
            {
                btnStartCamera.Text = "▶  Start";
            }
            // Disable product selection while acquisition is live -- the chosen
            // ProductClass is captured per-frame and changing it mid-capture would
            // produce a confusing mix of class labels in the same session.
            cmbCameraProduct.Enabled = !running;
        }

        /// <summary>
        /// Generate Embedding click — opens a modal progress dialog that
        /// runs make_embedding.bat, polls its status file, then chains the
        /// configured Run .bat once it finishes successfully.
        /// </summary>
        private void btnGenerateEmbedding_Click(object sender, EventArgs e)
        {
            string embedBat        = _cameraDb.GetGenerateEmbeddingPath();
            string runBat          = _cameraDb.GetRunPath();
            string statusFile      = _cameraDb.GetEmbeddingStatusFilePath();
            string tracksureRunBat = _cameraDb.GetTracksureRunBatPath();

            if (string.IsNullOrWhiteSpace(embedBat) || !File.Exists(embedBat))
            {
                MessageBox.Show(this,
                    "Generate Embedding bat file not found:\n" + embedBat +
                    "\n\nUpdate the path via the ⚙ Settings dialog.",
                    "File not found", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using var dlg = new EmbeddingProgressForm(embedBat, runBat, statusFile, tracksureRunBat);
            dlg.ShowDialog(this);
        }

        /// <summary>
        /// Fire-and-forget launch of a .bat file. Pops a friendly error if the
        /// file doesn't exist instead of letting Process.Start throw. We don't
        /// wait for the process — the camera and the capture bat run in parallel.
        /// </summary>
        private void TryStartBat(string batPath, string label)
        {
            if (string.IsNullOrWhiteSpace(batPath))
            {
                Console.WriteLine($"{label} bat path is empty — skipping.");
                return;
            }
            if (!File.Exists(batPath))
            {
                MessageBox.Show(this,
                    $"{label} bat file not found:\n{batPath}\n\n" +
                    "Update the path via the ⚙ Settings dialog.",
                    "File not found", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var psi = new System.Diagnostics.ProcessStartInfo
                {
                    FileName         = batPath,
                    WorkingDirectory = Path.GetDirectoryName(batPath) ?? string.Empty,
                    UseShellExecute  = true,
                };
                System.Diagnostics.Process.Start(psi);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this,
                    $"Could not start {label} bat:\n{ex.Message}",
                    "Launch error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        /// <summary>
        /// Opens the Camera Settings dialog. When the user saves new values,
        /// re-apply them to the live services so the next captured frame uses
        /// the updated path/endpoint without needing an app restart. The dialog
        /// now persists the pair into the SQLite CameraPipeline table.
        /// </summary>
        private void btnCameraSettings_Click(object sender, EventArgs e)
        {
            using (var dlg = new CameraSettingsForm(_cameraDb))
            {
                if (dlg.ShowDialog(this) != DialogResult.OK)
                    return;

                // Push fresh values into the live services so the next frame
                // uses the updated paths/endpoint without an app restart.
                _imageStore.Root        = _cameraDb.GetRawImagePath();
                _croppedImageStore.Root = _cameraDb.GetCroppedImagePath();
                if (_imageProcessor is ScanApiClient apiClient)
                    apiClient.ApiUrl = _cameraDb.GetScanApiUrl();
            }
        }

        /// <summary>Subscribe a camera's FrameCaptured event to the save+process pipeline.</summary>
        private void WireCamera(ICamera cam)
        {
            cam.FrameCaptured += async bmp => await OnFrameCaptured(bmp);
            // Camera errors used to vanish into Console.WriteLine, which is invisible in a
            // packaged build. Tee them to System.Diagnostics.Debug as well so DebugView
            // and the VS Output window pick them up alongside mindvision.log.
            cam.Error += msg =>
            {
                Console.WriteLine(msg);
                System.Diagnostics.Debug.WriteLine("[Camera] " + msg);
            };
        }

        /// <summary>Pipeline run on every triggered frame: save to disk, ship to the image processor, display the result, log to DB.</summary>
        private async System.Threading.Tasks.Task OnFrameCaptured(Bitmap frame)
        {
            // Capture the wall-clock time once at the top so all the artefacts
            // for this frame (raw file, cropped file, DB row) share the same
            // logical timestamp even if disk + API take a moment.
            DateTime capturedAt = DateTime.Now;

            try
            {
                // 1. Persist raw frame — capture the full path for the DB row.
                string rawPath = string.Empty;
                try
                {
                    rawPath = _imageStore.SaveTriggeredFrame(frame) ?? string.Empty;
                }
                catch (Exception saveEx)
                {
                    Console.WriteLine("Raw image save failed: " + saveEx.Message);
                }

                // 1b. Show the raw frame on the left preview box. We hand a
                //     fresh copy to the UI so it survives our `frame.Dispose()`
                //     in the finally block.
                try
                {
                    Bitmap rawDisplay = new Bitmap(frame);
                    this.Invoke((MethodInvoker)delegate
                    {
                        if (picCamera.Image != null) picCamera.Image.Dispose();
                        picCamera.Image = rawDisplay;
                    });
                }
                catch (Exception uiEx)
                {
                    Console.WriteLine("Raw preview update failed: " + uiEx.Message);
                }

                // 2. Snapshot UI state on the UI thread. We send the machine-
                //    friendly ProductClass (the dropdown's ValueMember) to the
                //    scan API, not the human-readable Product Name.
                string className = "Unknown";
                if (cmbCameraProduct.InvokeRequired)
                {
                    this.Invoke((MethodInvoker)delegate
                    {
                        className = cmbCameraProduct.SelectedValue?.ToString() ?? "Unknown";
                    });
                }
                else
                {
                    className = cmbCameraProduct.SelectedValue?.ToString() ?? "Unknown";
                }

                // 3. Send a *copy* to the processor; the original frame is still ours to dispose
                Bitmap apiCopy = new Bitmap(frame);
                Bitmap processed = await _imageProcessor.ProcessAsync(apiCopy, className);
                apiCopy.Dispose();

                // 4. Persist the processed (cropped) bitmap and render it.
                string croppedPath = string.Empty;
                if (processed != null)
                {
                    try
                    {
                        using (Bitmap saveCopy = new Bitmap(processed))
                            croppedPath = _croppedImageStore.SaveTriggeredFrame(saveCopy) ?? string.Empty;
                    }
                    catch (Exception saveEx)
                    {
                        // Don't tear down the pipeline just because the disk write failed.
                        Console.WriteLine("Cropped image save failed: " + saveEx.Message);
                    }

                    this.Invoke((MethodInvoker)delegate
                    {
                        // Cropped bitmap belongs on the right-hand preview;
                        // the left-hand preview (picCamera) keeps the raw
                        // frame we showed in step 1b above.
                        if (picCroppedCamera.Image != null) picCroppedCamera.Image.Dispose();
                        picCroppedCamera.Image = processed;
                    });
                }

                // 5. Log the capture in SQLite + refresh the grid (UI thread).
                //    We only insert when there's at least a raw path — otherwise
                //    the disk write failed and there's nothing meaningful to log.
                if (!string.IsNullOrEmpty(rawPath))
                {
                    var row = new CapturedImage
                    {
                        ProductClass     = className,
                        ImageName        = Path.GetFileName(rawPath) ?? string.Empty,
                        RawImagePath     = rawPath,
                        CroppedImagePath = croppedPath,
                        CapturedDate     = capturedAt.ToString("yyyy-MM-dd"),
                        CapturedTime     = capturedAt.ToString("HH:mm:ss"),
                    };

                    try
                    {
                        _capturedImagesDb.Insert(row);
                    }
                    catch (Exception dbEx)
                    {
                        Console.WriteLine("CapturedImages insert failed: " + dbEx.Message);
                    }

                    // Refresh on the UI thread but only when the new row belongs
                    // to the product currently being viewed — saves a needless
                    // round-trip when the operator is reviewing a different SKU.
                    this.Invoke((MethodInvoker)delegate
                    {
                        string current = cmbCameraProduct.SelectedValue as string ?? string.Empty;
                        if (string.Equals(current, className, StringComparison.OrdinalIgnoreCase))
                            RefreshCapturedImagesGrid();

                        // Mirror the refresh into Step 2 if the new capture belongs
                        // to the product the operator is currently reviewing there.
                        string embedCurrent = cmbEmbedProduct.SelectedValue as string ?? string.Empty;
                        if (string.Equals(embedCurrent, className, StringComparison.OrdinalIgnoreCase))
                            RefreshEmbedThumbnails();
                    });
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Frame pipeline error: " + ex.Message);
            }
            finally
            {
                frame.Dispose();
            }
        }

        // =====================================================================
        //  UI helpers
        // =====================================================================

        private static void ShowInfo(string message, string caption)
            => MessageBox.Show(message, caption, MessageBoxButtons.OK, MessageBoxIcon.Information);

        private static void ShowError(string message, string caption)
            => MessageBox.Show(message, caption, MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
}

