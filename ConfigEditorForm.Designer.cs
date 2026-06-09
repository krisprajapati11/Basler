using System.Windows.Forms;
using ConfigEditor.Common;

namespace ConfigEditor
{
    partial class ConfigEditorForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            tabControl1 = new TabControl();
            tabHardware = new TabPage();
            pnlHardwareScroll = new Panel();
            lblSettingsPath = new Label();
            btnBrowseSettings = new Button();
            grpCompany = new GroupBox();
            lblCompanyName = new Label();
            txtCompanyName = new TextBox();
            lblCompanyId = new Label();
            txtCompanyId = new TextBox();
            lblState = new Label();
            txtState = new TextBox();
            lblDistrict = new Label();
            txtDistrict = new TextBox();
            lblAddress = new Label();
            txtAddress = new TextBox();
            lblLat = new Label();
            txtLat = new TextBox();
            lblLon = new Label();
            txtLon = new TextBox();
            grpNetwork = new GroupBox();
            lblTcpIpAddress = new Label();
            txtTcpIpAddress = new TextBox();
            lblTcpIpPort = new Label();
            txtTcpIpPort = new TextBox();
            lblCrateResetHour = new Label();
            txtCrateResetHour = new TextBox();
            lblCrateResetMinute = new Label();
            txtCrateResetMinute = new TextBox();
            chkUseTcp = new CheckBox();
            chkIsResetNegated = new CheckBox();
            grpMachine = new GroupBox();
            lblComPort = new Label();
            txtComPort = new TextBox();
            lblBaudRate = new Label();
            txtBaudRate = new TextBox();
            lblParity = new Label();
            cmbParity = new ComboBox();
            lblDataBits = new Label();
            txtDataBits = new TextBox();
            lblStopBits = new Label();
            cmbStopBits = new ComboBox();
            lblTriggerDelay = new Label();
            txtTriggerDelay = new TextBox();
            lblOnTime = new Label();
            txtOnTime = new TextBox();
            lblProcessTimeBuffer = new Label();
            txtProcessTimeBuffer = new TextBox();
            lblPreWaitTime = new Label();
            txtPreWaitTime = new TextBox();
            lblPostWaitTime = new Label();
            txtPostWaitTime = new TextBox();
            lblIPAddress = new Label();
            txtIPAddress = new TextBox();
            lblHost = new Label();
            txtHost = new TextBox();
            lblPort = new Label();
            txtPort = new TextBox();
            chkUseSerialPort = new CheckBox();
            chkUseReject = new CheckBox();
            chkUseModBus = new CheckBox();
            grpModBus = new GroupBox();
            lblModBusIP = new Label();
            txtModBusIP = new TextBox();
            lblModBusPort = new Label();
            txtModBusPort = new TextBox();
            lblModBusDeviceId = new Label();
            txtModBusDeviceId = new TextBox();
            lblModBusDelay = new Label();
            txtModBusDelay = new TextBox();
            lblModBusTimeout = new Label();
            txtModBusTimeout = new TextBox();
            chkModBusTCP = new CheckBox();
            chkModBusRejection = new CheckBox();
            grpCameraInfo = new GroupBox();
            lblCameraName = new Label();
            txtCameraName = new TextBox();
            lblCameraSerial = new Label();
            txtCameraSerial = new TextBox();
            lblCameraIP = new Label();
            txtCameraIP = new TextBox();
            lblCameraExposure = new Label();
            txtCameraExposure = new TextBox();
            lblCameraGain = new Label();
            txtCameraGain = new TextBox();
            grpShifts = new GroupBox();
            dgvShifts = new DataGridView();
            colShiftName = new DataGridViewTextBoxColumn();
            colShiftStart = new DataGridViewTextBoxColumn();
            colShiftEnd = new DataGridViewTextBoxColumn();
            grpS3 = new GroupBox();
            lblBucketName = new Label();
            txtBucketName = new TextBox();
            lblAWSRegion = new Label();
            txtAWSRegion = new TextBox();
            lblAccessKey = new Label();
            txtAccessKey = new TextBox();
            chkUseS3 = new CheckBox();
            lblAccessSecret = new Label();
            txtAccessSecret = new TextBox();
            btnSaveHardware = new Button();
            tabProduct = new TabPage();
            lblWeightsPath = new Label();
            btnBrowseWeights = new Button();
            grpDefault = new GroupBox();
            lblDefaultProduct = new Label();
            txtDefaultProduct = new TextBox();
            lblDefaultMin = new Label();
            txtDefaultMin = new TextBox();
            lblDefaultMax = new Label();
            txtDefaultMax = new TextBox();
            grpWeightList = new GroupBox();
            dgvWeights = new DataGridView();
            colProduct = new DataGridViewTextBoxColumn();
            colProductClass = new DataGridViewTextBoxColumn();
            colMinWeight = new DataGridViewTextBoxColumn();
            colMaxWeight = new DataGridViewTextBoxColumn();
            btnAddProduct = new Button();
            btnEditProduct = new Button();
            btnDeleteProduct = new Button();
            btnSaveProduct = new Button();
            tabCamera = new TabPage();
            grpCamera = new GroupBox();
            tabCameraSteps = new TabControl();
            tabStepCapture = new TabPage();
            lblCameraProduct = new Label();
            cmbCameraProduct = new ComboBox();
            lblRawCamera = new Label();
            picCamera = new PictureBox();
            lblCroppedCamera = new Label();
            picCroppedCamera = new PictureBox();
            btnStartCamera = new Button();
            chkHardwareTrigger = new CheckBox();
            lblCameraDetails = new Label();
            btnCameraSettings = new Button();
            lblCapturedImagesHeader = new Label();
            chkCapturedSelectAll = new CheckBox();
            btnDeleteCapturedSelected = new Button();
            dgvCapturedImages = new DataGridView();
            colCapSelect = new DataGridViewCheckBoxColumn();
            colCapSrNo = new DataGridViewTextBoxColumn();
            tabStepEmbed = new TabPage();
            flpEmbedImages = new FlowLayoutPanel();
            pnlEmbedTop = new Panel();
            cmbEmbedProduct = new ComboBox();
            lblEmbedProduct = new Label();
            chkEmbedSelectAll = new CheckBox();
            btnEmbedDeleteSelected = new Button();
            pnlEmbedBottom = new Panel();
            btnGenerateEmbedding = new Button();
            lblStep2Instructions = new Label();
            pnlTitleBar = new Panel();
            lblAppTitle = new Label();
            btnTitleLogout = new Button();
            btnTitleClose = new Button();
            tabControl1.SuspendLayout();
            tabHardware.SuspendLayout();
            pnlHardwareScroll.SuspendLayout();
            grpCompany.SuspendLayout();
            grpNetwork.SuspendLayout();
            grpMachine.SuspendLayout();
            grpModBus.SuspendLayout();
            grpCameraInfo.SuspendLayout();
            grpShifts.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvShifts).BeginInit();
            grpS3.SuspendLayout();
            tabProduct.SuspendLayout();
            grpDefault.SuspendLayout();
            grpWeightList.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvWeights).BeginInit();
            tabCamera.SuspendLayout();
            grpCamera.SuspendLayout();
            tabCameraSteps.SuspendLayout();
            tabStepCapture.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picCamera).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picCroppedCamera).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvCapturedImages).BeginInit();
            tabStepEmbed.SuspendLayout();
            pnlEmbedTop.SuspendLayout();
            pnlEmbedBottom.SuspendLayout();
            pnlTitleBar.SuspendLayout();
            SuspendLayout();
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabHardware);
            tabControl1.Controls.Add(tabProduct);
            tabControl1.Controls.Add(tabCamera);
            tabControl1.Dock = DockStyle.Fill;
            tabControl1.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            tabControl1.Location = new System.Drawing.Point(0, 44);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new System.Drawing.Size(920, 676);
            tabControl1.TabIndex = 0;
            tabControl1.SelectedIndexChanged += tabControl1_SelectedIndexChanged;
            // 
            // tabHardware
            // 
            tabHardware.Controls.Add(pnlHardwareScroll);
            tabHardware.Location = new System.Drawing.Point(4, 30);
            tabHardware.Name = "tabHardware";
            tabHardware.Padding = new Padding(4);
            tabHardware.Size = new System.Drawing.Size(912, 642);
            tabHardware.TabIndex = 0;
            tabHardware.Text = "  🔧  HardwareConfig  ";
            tabHardware.UseVisualStyleBackColor = true;
            // 
            // pnlHardwareScroll
            // 
            pnlHardwareScroll.AutoScroll = true;
            pnlHardwareScroll.Controls.Add(lblSettingsPath);
            pnlHardwareScroll.Controls.Add(btnBrowseSettings);
            pnlHardwareScroll.Controls.Add(grpCompany);
            pnlHardwareScroll.Controls.Add(grpNetwork);
            pnlHardwareScroll.Controls.Add(grpMachine);
            pnlHardwareScroll.Controls.Add(grpModBus);
            pnlHardwareScroll.Controls.Add(grpCameraInfo);
            pnlHardwareScroll.Controls.Add(grpShifts);
            pnlHardwareScroll.Controls.Add(grpS3);
            pnlHardwareScroll.Controls.Add(btnSaveHardware);
            pnlHardwareScroll.Dock = DockStyle.Fill;
            pnlHardwareScroll.Location = new System.Drawing.Point(4, 4);
            pnlHardwareScroll.Name = "pnlHardwareScroll";
            pnlHardwareScroll.Size = new System.Drawing.Size(904, 634);
            pnlHardwareScroll.TabIndex = 0;
            // 
            // lblSettingsPath
            // 
            lblSettingsPath.AutoSize = true;
            lblSettingsPath.Location = new System.Drawing.Point(10, 14);
            lblSettingsPath.Name = "lblSettingsPath";
            lblSettingsPath.Size = new System.Drawing.Size(243, 21);
            lblSettingsPath.TabIndex = 0;
            lblSettingsPath.Text = "Hardware Config (SQLite-backed)";
            // 
            // btnBrowseSettings
            // 
            btnBrowseSettings.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnBrowseSettings.Location = new System.Drawing.Point(619, 8);
            btnBrowseSettings.Name = "btnBrowseSettings";
            btnBrowseSettings.Size = new System.Drawing.Size(160, 26);
            btnBrowseSettings.TabIndex = 1;
            btnBrowseSettings.Text = "📥  Import from XML…";
            btnBrowseSettings.UseVisualStyleBackColor = false;
            btnBrowseSettings.Click += btnBrowseSettings_Click;
            // 
            // grpCompany
            // 
            grpCompany.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            grpCompany.Controls.Add(lblCompanyName);
            grpCompany.Controls.Add(txtCompanyName);
            grpCompany.Controls.Add(lblCompanyId);
            grpCompany.Controls.Add(txtCompanyId);
            grpCompany.Controls.Add(lblState);
            grpCompany.Controls.Add(txtState);
            grpCompany.Controls.Add(lblDistrict);
            grpCompany.Controls.Add(txtDistrict);
            grpCompany.Controls.Add(lblAddress);
            grpCompany.Controls.Add(txtAddress);
            grpCompany.Controls.Add(lblLat);
            grpCompany.Controls.Add(txtLat);
            grpCompany.Controls.Add(lblLon);
            grpCompany.Controls.Add(txtLon);
            grpCompany.Location = new System.Drawing.Point(8, 44);
            grpCompany.Name = "grpCompany";
            grpCompany.Size = new System.Drawing.Size(849, 130);
            grpCompany.TabIndex = 2;
            grpCompany.TabStop = false;
            grpCompany.Text = "Company Settings";
            // 
            // lblCompanyName
            // 
            lblCompanyName.AutoSize = true;
            lblCompanyName.Location = new System.Drawing.Point(6, 25);
            lblCompanyName.Name = "lblCompanyName";
            lblCompanyName.Size = new System.Drawing.Size(123, 21);
            lblCompanyName.TabIndex = 0;
            lblCompanyName.Text = "Company Name";
            // 
            // txtCompanyName
            // 
            txtCompanyName.Location = new System.Drawing.Point(140, 20);
            txtCompanyName.Name = "txtCompanyName";
            txtCompanyName.Size = new System.Drawing.Size(200, 29);
            txtCompanyName.TabIndex = 1;
            // 
            // lblCompanyId
            // 
            lblCompanyId.AutoSize = true;
            lblCompanyId.Location = new System.Drawing.Point(360, 25);
            lblCompanyId.Name = "lblCompanyId";
            lblCompanyId.Size = new System.Drawing.Size(96, 21);
            lblCompanyId.TabIndex = 2;
            lblCompanyId.Text = "Company ID";
            // 
            // txtCompanyId
            // 
            txtCompanyId.Location = new System.Drawing.Point(460, 20);
            txtCompanyId.Name = "txtCompanyId";
            txtCompanyId.Size = new System.Drawing.Size(80, 29);
            txtCompanyId.TabIndex = 3;
            // 
            // lblState
            // 
            lblState.AutoSize = true;
            lblState.Location = new System.Drawing.Point(6, 57);
            lblState.Name = "lblState";
            lblState.Size = new System.Drawing.Size(44, 21);
            lblState.TabIndex = 4;
            lblState.Text = "State";
            // 
            // txtState
            // 
            txtState.Location = new System.Drawing.Point(140, 52);
            txtState.Name = "txtState";
            txtState.Size = new System.Drawing.Size(160, 29);
            txtState.TabIndex = 5;
            // 
            // lblDistrict
            // 
            lblDistrict.AutoSize = true;
            lblDistrict.Location = new System.Drawing.Point(320, 57);
            lblDistrict.Name = "lblDistrict";
            lblDistrict.Size = new System.Drawing.Size(59, 21);
            lblDistrict.TabIndex = 6;
            lblDistrict.Text = "District";
            // 
            // txtDistrict
            // 
            txtDistrict.Location = new System.Drawing.Point(420, 52);
            txtDistrict.Name = "txtDistrict";
            txtDistrict.Size = new System.Drawing.Size(160, 29);
            txtDistrict.TabIndex = 7;
            // 
            // lblAddress
            // 
            lblAddress.AutoSize = true;
            lblAddress.Location = new System.Drawing.Point(6, 89);
            lblAddress.Name = "lblAddress";
            lblAddress.Size = new System.Drawing.Size(66, 21);
            lblAddress.TabIndex = 8;
            lblAddress.Text = "Address";
            // 
            // txtAddress
            // 
            txtAddress.Location = new System.Drawing.Point(140, 84);
            txtAddress.Name = "txtAddress";
            txtAddress.Size = new System.Drawing.Size(400, 29);
            txtAddress.TabIndex = 9;
            // 
            // lblLat
            // 
            lblLat.AutoSize = true;
            lblLat.Location = new System.Drawing.Point(600, 57);
            lblLat.Name = "lblLat";
            lblLat.Size = new System.Drawing.Size(66, 21);
            lblLat.TabIndex = 10;
            lblLat.Text = "Latitude";
            // 
            // txtLat
            // 
            txtLat.Location = new System.Drawing.Point(680, 52);
            txtLat.Name = "txtLat";
            txtLat.Size = new System.Drawing.Size(100, 29);
            txtLat.TabIndex = 11;
            // 
            // lblLon
            // 
            lblLon.AutoSize = true;
            lblLon.Location = new System.Drawing.Point(600, 89);
            lblLon.Name = "lblLon";
            lblLon.Size = new System.Drawing.Size(80, 21);
            lblLon.TabIndex = 12;
            lblLon.Text = "Longitude";
            // 
            // txtLon
            // 
            txtLon.Location = new System.Drawing.Point(680, 84);
            txtLon.Name = "txtLon";
            txtLon.Size = new System.Drawing.Size(100, 29);
            txtLon.TabIndex = 13;
            // 
            // grpNetwork
            // 
            grpNetwork.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            grpNetwork.Controls.Add(lblTcpIpAddress);
            grpNetwork.Controls.Add(txtTcpIpAddress);
            grpNetwork.Controls.Add(lblTcpIpPort);
            grpNetwork.Controls.Add(txtTcpIpPort);
            grpNetwork.Controls.Add(lblCrateResetHour);
            grpNetwork.Controls.Add(txtCrateResetHour);
            grpNetwork.Controls.Add(lblCrateResetMinute);
            grpNetwork.Controls.Add(txtCrateResetMinute);
            grpNetwork.Controls.Add(chkUseTcp);
            grpNetwork.Controls.Add(chkIsResetNegated);
            grpNetwork.Location = new System.Drawing.Point(8, 184);
            grpNetwork.Name = "grpNetwork";
            grpNetwork.Size = new System.Drawing.Size(849, 100);
            grpNetwork.TabIndex = 3;
            grpNetwork.TabStop = false;
            grpNetwork.Text = "Network / TCP";
            // 
            // lblTcpIpAddress
            // 
            lblTcpIpAddress.AutoSize = true;
            lblTcpIpAddress.Location = new System.Drawing.Point(6, 25);
            lblTcpIpAddress.Name = "lblTcpIpAddress";
            lblTcpIpAddress.Size = new System.Drawing.Size(115, 21);
            lblTcpIpAddress.TabIndex = 0;
            lblTcpIpAddress.Text = "TCP/IP Address";
            // 
            // txtTcpIpAddress
            // 
            txtTcpIpAddress.Location = new System.Drawing.Point(150, 20);
            txtTcpIpAddress.Name = "txtTcpIpAddress";
            txtTcpIpAddress.Size = new System.Drawing.Size(160, 29);
            txtTcpIpAddress.TabIndex = 1;
            // 
            // lblTcpIpPort
            // 
            lblTcpIpPort.AutoSize = true;
            lblTcpIpPort.Location = new System.Drawing.Point(330, 25);
            lblTcpIpPort.Name = "lblTcpIpPort";
            lblTcpIpPort.Size = new System.Drawing.Size(38, 21);
            lblTcpIpPort.TabIndex = 2;
            lblTcpIpPort.Text = "Port";
            // 
            // txtTcpIpPort
            // 
            txtTcpIpPort.Location = new System.Drawing.Point(380, 20);
            txtTcpIpPort.Name = "txtTcpIpPort";
            txtTcpIpPort.Size = new System.Drawing.Size(80, 29);
            txtTcpIpPort.TabIndex = 3;
            // 
            // lblCrateResetHour
            // 
            lblCrateResetHour.AutoSize = true;
            lblCrateResetHour.Location = new System.Drawing.Point(480, 25);
            lblCrateResetHour.Name = "lblCrateResetHour";
            lblCrateResetHour.Size = new System.Drawing.Size(87, 21);
            lblCrateResetHour.TabIndex = 4;
            lblCrateResetHour.Text = "Reset Hour";
            // 
            // txtCrateResetHour
            // 
            txtCrateResetHour.Location = new System.Drawing.Point(590, 20);
            txtCrateResetHour.Name = "txtCrateResetHour";
            txtCrateResetHour.Size = new System.Drawing.Size(50, 29);
            txtCrateResetHour.TabIndex = 5;
            // 
            // lblCrateResetMinute
            // 
            lblCrateResetMinute.AutoSize = true;
            lblCrateResetMinute.Location = new System.Drawing.Point(660, 25);
            lblCrateResetMinute.Name = "lblCrateResetMinute";
            lblCrateResetMinute.Size = new System.Drawing.Size(79, 21);
            lblCrateResetMinute.TabIndex = 6;
            lblCrateResetMinute.Text = "Reset Min";
            // 
            // txtCrateResetMinute
            // 
            txtCrateResetMinute.Location = new System.Drawing.Point(750, 20);
            txtCrateResetMinute.Name = "txtCrateResetMinute";
            txtCrateResetMinute.Size = new System.Drawing.Size(50, 29);
            txtCrateResetMinute.TabIndex = 7;
            // 
            // chkUseTcp
            // 
            chkUseTcp.AutoSize = true;
            chkUseTcp.Location = new System.Drawing.Point(6, 58);
            chkUseTcp.Name = "chkUseTcp";
            chkUseTcp.Size = new System.Drawing.Size(88, 25);
            chkUseTcp.TabIndex = 8;
            chkUseTcp.Text = "Use TCP";
            // 
            // chkIsResetNegated
            // 
            chkIsResetNegated.AutoSize = true;
            chkIsResetNegated.Location = new System.Drawing.Point(130, 58);
            chkIsResetNegated.Name = "chkIsResetNegated";
            chkIsResetNegated.Size = new System.Drawing.Size(148, 25);
            chkIsResetNegated.TabIndex = 9;
            chkIsResetNegated.Text = "Is Reset Negated";
            // 
            // grpMachine
            // 
            grpMachine.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            grpMachine.Controls.Add(lblComPort);
            grpMachine.Controls.Add(txtComPort);
            grpMachine.Controls.Add(lblBaudRate);
            grpMachine.Controls.Add(txtBaudRate);
            grpMachine.Controls.Add(lblParity);
            grpMachine.Controls.Add(cmbParity);
            grpMachine.Controls.Add(lblDataBits);
            grpMachine.Controls.Add(txtDataBits);
            grpMachine.Controls.Add(lblStopBits);
            grpMachine.Controls.Add(cmbStopBits);
            grpMachine.Controls.Add(lblTriggerDelay);
            grpMachine.Controls.Add(txtTriggerDelay);
            grpMachine.Controls.Add(lblOnTime);
            grpMachine.Controls.Add(txtOnTime);
            grpMachine.Controls.Add(lblProcessTimeBuffer);
            grpMachine.Controls.Add(txtProcessTimeBuffer);
            grpMachine.Controls.Add(lblPreWaitTime);
            grpMachine.Controls.Add(txtPreWaitTime);
            grpMachine.Controls.Add(lblPostWaitTime);
            grpMachine.Controls.Add(txtPostWaitTime);
            grpMachine.Controls.Add(lblIPAddress);
            grpMachine.Controls.Add(txtIPAddress);
            grpMachine.Controls.Add(lblHost);
            grpMachine.Controls.Add(txtHost);
            grpMachine.Controls.Add(lblPort);
            grpMachine.Controls.Add(txtPort);
            grpMachine.Controls.Add(chkUseSerialPort);
            grpMachine.Controls.Add(chkUseReject);
            grpMachine.Controls.Add(chkUseModBus);
            grpMachine.Location = new System.Drawing.Point(8, 294);
            grpMachine.Name = "grpMachine";
            grpMachine.Size = new System.Drawing.Size(849, 180);
            grpMachine.TabIndex = 4;
            grpMachine.TabStop = false;
            grpMachine.Text = "Machine — Line 1 (WeightReaderConfig)";
            // 
            // lblComPort
            // 
            lblComPort.AutoSize = true;
            lblComPort.Location = new System.Drawing.Point(6, 25);
            lblComPort.Name = "lblComPort";
            lblComPort.Size = new System.Drawing.Size(78, 21);
            lblComPort.TabIndex = 0;
            lblComPort.Text = "COM Port";
            // 
            // txtComPort
            // 
            txtComPort.Location = new System.Drawing.Point(110, 20);
            txtComPort.Name = "txtComPort";
            txtComPort.Size = new System.Drawing.Size(80, 29);
            txtComPort.TabIndex = 1;
            // 
            // lblBaudRate
            // 
            lblBaudRate.AutoSize = true;
            lblBaudRate.Location = new System.Drawing.Point(210, 25);
            lblBaudRate.Name = "lblBaudRate";
            lblBaudRate.Size = new System.Drawing.Size(80, 21);
            lblBaudRate.TabIndex = 2;
            lblBaudRate.Text = "Baud Rate";
            // 
            // txtBaudRate
            // 
            txtBaudRate.Location = new System.Drawing.Point(310, 20);
            txtBaudRate.Name = "txtBaudRate";
            txtBaudRate.Size = new System.Drawing.Size(80, 29);
            txtBaudRate.TabIndex = 3;
            // 
            // lblParity
            // 
            lblParity.AutoSize = true;
            lblParity.Location = new System.Drawing.Point(410, 25);
            lblParity.Name = "lblParity";
            lblParity.Size = new System.Drawing.Size(49, 21);
            lblParity.TabIndex = 4;
            lblParity.Text = "Parity";
            // 
            // cmbParity
            // 
            cmbParity.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbParity.FormattingEnabled = true;
            cmbParity.Items.AddRange(new object[] { "None", "Even", "Odd", "Mark", "Space" });
            cmbParity.Location = new System.Drawing.Point(480, 20);
            cmbParity.Name = "cmbParity";
            cmbParity.Size = new System.Drawing.Size(90, 29);
            cmbParity.TabIndex = 5;
            // 
            // lblDataBits
            // 
            lblDataBits.AutoSize = true;
            lblDataBits.Location = new System.Drawing.Point(600, 25);
            lblDataBits.Name = "lblDataBits";
            lblDataBits.Size = new System.Drawing.Size(71, 21);
            lblDataBits.TabIndex = 6;
            lblDataBits.Text = "Data Bits";
            // 
            // txtDataBits
            // 
            txtDataBits.Location = new System.Drawing.Point(690, 20);
            txtDataBits.Name = "txtDataBits";
            txtDataBits.Size = new System.Drawing.Size(60, 29);
            txtDataBits.TabIndex = 7;
            // 
            // lblStopBits
            // 
            lblStopBits.AutoSize = true;
            lblStopBits.Location = new System.Drawing.Point(6, 57);
            lblStopBits.Name = "lblStopBits";
            lblStopBits.Size = new System.Drawing.Size(70, 21);
            lblStopBits.TabIndex = 8;
            lblStopBits.Text = "Stop Bits";
            // 
            // cmbStopBits
            // 
            cmbStopBits.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStopBits.FormattingEnabled = true;
            cmbStopBits.Items.AddRange(new object[] { "None", "One", "Two", "OnePointFive" });
            cmbStopBits.Location = new System.Drawing.Point(110, 52);
            cmbStopBits.Name = "cmbStopBits";
            cmbStopBits.Size = new System.Drawing.Size(80, 29);
            cmbStopBits.TabIndex = 9;
            // 
            // lblTriggerDelay
            // 
            lblTriggerDelay.AutoSize = true;
            lblTriggerDelay.Location = new System.Drawing.Point(210, 57);
            lblTriggerDelay.Name = "lblTriggerDelay";
            lblTriggerDelay.Size = new System.Drawing.Size(127, 21);
            lblTriggerDelay.TabIndex = 10;
            lblTriggerDelay.Text = "Trigger Delay ms";
            // 
            // txtTriggerDelay
            // 
            txtTriggerDelay.Location = new System.Drawing.Point(370, 52);
            txtTriggerDelay.Name = "txtTriggerDelay";
            txtTriggerDelay.Size = new System.Drawing.Size(80, 29);
            txtTriggerDelay.TabIndex = 11;
            // 
            // lblOnTime
            // 
            lblOnTime.AutoSize = true;
            lblOnTime.Location = new System.Drawing.Point(470, 57);
            lblOnTime.Name = "lblOnTime";
            lblOnTime.Size = new System.Drawing.Size(94, 21);
            lblOnTime.TabIndex = 12;
            lblOnTime.Text = "On Time ms";
            // 
            // txtOnTime
            // 
            txtOnTime.Location = new System.Drawing.Point(580, 52);
            txtOnTime.Name = "txtOnTime";
            txtOnTime.Size = new System.Drawing.Size(80, 29);
            txtOnTime.TabIndex = 13;
            // 
            // lblProcessTimeBuffer
            // 
            lblProcessTimeBuffer.AutoSize = true;
            lblProcessTimeBuffer.Location = new System.Drawing.Point(680, 57);
            lblProcessTimeBuffer.Name = "lblProcessTimeBuffer";
            lblProcessTimeBuffer.Size = new System.Drawing.Size(115, 21);
            lblProcessTimeBuffer.TabIndex = 14;
            lblProcessTimeBuffer.Text = "Process Buf ms";
            // 
            // txtProcessTimeBuffer
            // 
            txtProcessTimeBuffer.Location = new System.Drawing.Point(790, 52);
            txtProcessTimeBuffer.Name = "txtProcessTimeBuffer";
            txtProcessTimeBuffer.Size = new System.Drawing.Size(70, 29);
            txtProcessTimeBuffer.TabIndex = 15;
            // 
            // lblPreWaitTime
            // 
            lblPreWaitTime.AutoSize = true;
            lblPreWaitTime.Location = new System.Drawing.Point(6, 89);
            lblPreWaitTime.Name = "lblPreWaitTime";
            lblPreWaitTime.Size = new System.Drawing.Size(93, 21);
            lblPreWaitTime.TabIndex = 16;
            lblPreWaitTime.Text = "Pre Wait ms";
            // 
            // txtPreWaitTime
            // 
            txtPreWaitTime.Location = new System.Drawing.Point(110, 84);
            txtPreWaitTime.Name = "txtPreWaitTime";
            txtPreWaitTime.Size = new System.Drawing.Size(80, 29);
            txtPreWaitTime.TabIndex = 17;
            // 
            // lblPostWaitTime
            // 
            lblPostWaitTime.AutoSize = true;
            lblPostWaitTime.Location = new System.Drawing.Point(210, 89);
            lblPostWaitTime.Name = "lblPostWaitTime";
            lblPostWaitTime.Size = new System.Drawing.Size(99, 21);
            lblPostWaitTime.TabIndex = 18;
            lblPostWaitTime.Text = "Post Wait ms";
            // 
            // txtPostWaitTime
            // 
            txtPostWaitTime.Location = new System.Drawing.Point(330, 84);
            txtPostWaitTime.Name = "txtPostWaitTime";
            txtPostWaitTime.Size = new System.Drawing.Size(80, 29);
            txtPostWaitTime.TabIndex = 19;
            // 
            // lblIPAddress
            // 
            lblIPAddress.AutoSize = true;
            lblIPAddress.Location = new System.Drawing.Point(430, 89);
            lblIPAddress.Name = "lblIPAddress";
            lblIPAddress.Size = new System.Drawing.Size(83, 21);
            lblIPAddress.TabIndex = 20;
            lblIPAddress.Text = "IP Address";
            // 
            // txtIPAddress
            // 
            txtIPAddress.Location = new System.Drawing.Point(530, 84);
            txtIPAddress.Name = "txtIPAddress";
            txtIPAddress.Size = new System.Drawing.Size(130, 29);
            txtIPAddress.TabIndex = 21;
            // 
            // lblHost
            // 
            lblHost.AutoSize = true;
            lblHost.Location = new System.Drawing.Point(680, 89);
            lblHost.Name = "lblHost";
            lblHost.Size = new System.Drawing.Size(42, 21);
            lblHost.TabIndex = 22;
            lblHost.Text = "Host";
            // 
            // txtHost
            // 
            txtHost.Location = new System.Drawing.Point(730, 84);
            txtHost.Name = "txtHost";
            txtHost.Size = new System.Drawing.Size(130, 29);
            txtHost.TabIndex = 23;
            // 
            // lblPort
            // 
            lblPort.AutoSize = true;
            lblPort.Location = new System.Drawing.Point(6, 121);
            lblPort.Name = "lblPort";
            lblPort.Size = new System.Drawing.Size(38, 21);
            lblPort.TabIndex = 24;
            lblPort.Text = "Port";
            // 
            // txtPort
            // 
            txtPort.Location = new System.Drawing.Point(110, 116);
            txtPort.Name = "txtPort";
            txtPort.Size = new System.Drawing.Size(80, 29);
            txtPort.TabIndex = 25;
            // 
            // chkUseSerialPort
            // 
            chkUseSerialPort.AutoSize = true;
            chkUseSerialPort.Location = new System.Drawing.Point(6, 148);
            chkUseSerialPort.Name = "chkUseSerialPort";
            chkUseSerialPort.Size = new System.Drawing.Size(133, 25);
            chkUseSerialPort.TabIndex = 26;
            chkUseSerialPort.Text = "Use Serial Port";
            // 
            // chkUseReject
            // 
            chkUseReject.AutoSize = true;
            chkUseReject.Location = new System.Drawing.Point(140, 148);
            chkUseReject.Name = "chkUseReject";
            chkUseReject.Size = new System.Drawing.Size(104, 25);
            chkUseReject.TabIndex = 27;
            chkUseReject.Text = "Use Reject";
            // 
            // chkUseModBus
            // 
            chkUseModBus.AutoSize = true;
            chkUseModBus.Location = new System.Drawing.Point(260, 148);
            chkUseModBus.Name = "chkUseModBus";
            chkUseModBus.Size = new System.Drawing.Size(119, 25);
            chkUseModBus.TabIndex = 28;
            chkUseModBus.Text = "Use ModBus";
            // 
            // grpModBus
            // 
            grpModBus.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            grpModBus.Controls.Add(lblModBusIP);
            grpModBus.Controls.Add(txtModBusIP);
            grpModBus.Controls.Add(lblModBusPort);
            grpModBus.Controls.Add(txtModBusPort);
            grpModBus.Controls.Add(lblModBusDeviceId);
            grpModBus.Controls.Add(txtModBusDeviceId);
            grpModBus.Controls.Add(lblModBusDelay);
            grpModBus.Controls.Add(txtModBusDelay);
            grpModBus.Controls.Add(lblModBusTimeout);
            grpModBus.Controls.Add(txtModBusTimeout);
            grpModBus.Controls.Add(chkModBusTCP);
            grpModBus.Controls.Add(chkModBusRejection);
            grpModBus.Location = new System.Drawing.Point(8, 484);
            grpModBus.Name = "grpModBus";
            grpModBus.Size = new System.Drawing.Size(849, 90);
            grpModBus.TabIndex = 5;
            grpModBus.TabStop = false;
            grpModBus.Text = "ModBus Settings";
            // 
            // lblModBusIP
            // 
            lblModBusIP.AutoSize = true;
            lblModBusIP.Location = new System.Drawing.Point(6, 25);
            lblModBusIP.Name = "lblModBusIP";
            lblModBusIP.Size = new System.Drawing.Size(84, 21);
            lblModBusIP.TabIndex = 0;
            lblModBusIP.Text = "ModBus IP";
            // 
            // txtModBusIP
            // 
            txtModBusIP.Location = new System.Drawing.Point(120, 20);
            txtModBusIP.Name = "txtModBusIP";
            txtModBusIP.Size = new System.Drawing.Size(140, 29);
            txtModBusIP.TabIndex = 1;
            // 
            // lblModBusPort
            // 
            lblModBusPort.AutoSize = true;
            lblModBusPort.Location = new System.Drawing.Point(280, 25);
            lblModBusPort.Name = "lblModBusPort";
            lblModBusPort.Size = new System.Drawing.Size(38, 21);
            lblModBusPort.TabIndex = 2;
            lblModBusPort.Text = "Port";
            // 
            // txtModBusPort
            // 
            txtModBusPort.Location = new System.Drawing.Point(330, 20);
            txtModBusPort.Name = "txtModBusPort";
            txtModBusPort.Size = new System.Drawing.Size(70, 29);
            txtModBusPort.TabIndex = 3;
            // 
            // lblModBusDeviceId
            // 
            lblModBusDeviceId.AutoSize = true;
            lblModBusDeviceId.Location = new System.Drawing.Point(420, 25);
            lblModBusDeviceId.Name = "lblModBusDeviceId";
            lblModBusDeviceId.Size = new System.Drawing.Size(75, 21);
            lblModBusDeviceId.TabIndex = 4;
            lblModBusDeviceId.Text = "Device ID";
            // 
            // txtModBusDeviceId
            // 
            txtModBusDeviceId.Location = new System.Drawing.Point(490, 20);
            txtModBusDeviceId.Name = "txtModBusDeviceId";
            txtModBusDeviceId.Size = new System.Drawing.Size(60, 29);
            txtModBusDeviceId.TabIndex = 5;
            // 
            // lblModBusDelay
            // 
            lblModBusDelay.AutoSize = true;
            lblModBusDelay.Location = new System.Drawing.Point(570, 25);
            lblModBusDelay.Name = "lblModBusDelay";
            lblModBusDelay.Size = new System.Drawing.Size(74, 21);
            lblModBusDelay.TabIndex = 6;
            lblModBusDelay.Text = "Delay ms";
            // 
            // txtModBusDelay
            // 
            txtModBusDelay.Location = new System.Drawing.Point(650, 20);
            txtModBusDelay.Name = "txtModBusDelay";
            txtModBusDelay.Size = new System.Drawing.Size(80, 29);
            txtModBusDelay.TabIndex = 7;
            // 
            // lblModBusTimeout
            // 
            lblModBusTimeout.AutoSize = true;
            lblModBusTimeout.Location = new System.Drawing.Point(750, 25);
            lblModBusTimeout.Name = "lblModBusTimeout";
            lblModBusTimeout.Size = new System.Drawing.Size(92, 21);
            lblModBusTimeout.TabIndex = 8;
            lblModBusTimeout.Text = "Timeout ms";
            // 
            // txtModBusTimeout
            // 
            txtModBusTimeout.Location = new System.Drawing.Point(830, 20);
            txtModBusTimeout.Name = "txtModBusTimeout";
            txtModBusTimeout.Size = new System.Drawing.Size(30, 29);
            txtModBusTimeout.TabIndex = 9;
            // 
            // chkModBusTCP
            // 
            chkModBusTCP.AutoSize = true;
            chkModBusTCP.Location = new System.Drawing.Point(6, 60);
            chkModBusTCP.Name = "chkModBusTCP";
            chkModBusTCP.Size = new System.Drawing.Size(119, 25);
            chkModBusTCP.TabIndex = 10;
            chkModBusTCP.Text = "ModBus TCP";
            // 
            // chkModBusRejection
            // 
            chkModBusRejection.AutoSize = true;
            chkModBusRejection.Location = new System.Drawing.Point(140, 60);
            chkModBusRejection.Name = "chkModBusRejection";
            chkModBusRejection.Size = new System.Drawing.Size(157, 25);
            chkModBusRejection.TabIndex = 11;
            chkModBusRejection.Text = "ModBus Rejection";
            // 
            // grpCameraInfo
            // 
            grpCameraInfo.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            grpCameraInfo.Controls.Add(lblCameraName);
            grpCameraInfo.Controls.Add(txtCameraName);
            grpCameraInfo.Controls.Add(lblCameraSerial);
            grpCameraInfo.Controls.Add(txtCameraSerial);
            grpCameraInfo.Controls.Add(lblCameraIP);
            grpCameraInfo.Controls.Add(txtCameraIP);
            grpCameraInfo.Controls.Add(lblCameraExposure);
            grpCameraInfo.Controls.Add(txtCameraExposure);
            grpCameraInfo.Controls.Add(lblCameraGain);
            grpCameraInfo.Controls.Add(txtCameraGain);
            grpCameraInfo.Location = new System.Drawing.Point(8, 584);
            grpCameraInfo.Name = "grpCameraInfo";
            grpCameraInfo.Size = new System.Drawing.Size(849, 120);
            grpCameraInfo.TabIndex = 6;
            grpCameraInfo.TabStop = false;
            grpCameraInfo.Text = "Camera Information";
            // 
            // lblCameraName
            // 
            lblCameraName.AutoSize = true;
            lblCameraName.Location = new System.Drawing.Point(10, 30);
            lblCameraName.Name = "lblCameraName";
            lblCameraName.Size = new System.Drawing.Size(110, 21);
            lblCameraName.TabIndex = 0;
            lblCameraName.Text = "Camera Name";
            // 
            // txtCameraName
            // 
            txtCameraName.Location = new System.Drawing.Point(140, 28);
            txtCameraName.Name = "txtCameraName";
            txtCameraName.Size = new System.Drawing.Size(180, 29);
            txtCameraName.TabIndex = 1;
            // 
            // lblCameraSerial
            // 
            lblCameraSerial.AutoSize = true;
            lblCameraSerial.Location = new System.Drawing.Point(350, 30);
            lblCameraSerial.Name = "lblCameraSerial";
            lblCameraSerial.Size = new System.Drawing.Size(111, 21);
            lblCameraSerial.TabIndex = 2;
            lblCameraSerial.Text = "Serial Number";
            // 
            // txtCameraSerial
            // 
            txtCameraSerial.Location = new System.Drawing.Point(470, 28);
            txtCameraSerial.Name = "txtCameraSerial";
            txtCameraSerial.Size = new System.Drawing.Size(180, 29);
            txtCameraSerial.TabIndex = 3;
            // 
            // lblCameraIP
            // 
            lblCameraIP.AutoSize = true;
            lblCameraIP.Location = new System.Drawing.Point(10, 70);
            lblCameraIP.Name = "lblCameraIP";
            lblCameraIP.Size = new System.Drawing.Size(81, 21);
            lblCameraIP.TabIndex = 4;
            lblCameraIP.Text = "Camera IP";
            // 
            // txtCameraIP
            // 
            txtCameraIP.Location = new System.Drawing.Point(140, 68);
            txtCameraIP.Name = "txtCameraIP";
            txtCameraIP.Size = new System.Drawing.Size(180, 29);
            txtCameraIP.TabIndex = 5;
            // 
            // lblCameraExposure
            // 
            lblCameraExposure.AutoSize = true;
            lblCameraExposure.Location = new System.Drawing.Point(350, 70);
            lblCameraExposure.Name = "lblCameraExposure";
            lblCameraExposure.Size = new System.Drawing.Size(73, 21);
            lblCameraExposure.TabIndex = 6;
            lblCameraExposure.Text = "Exposure";
            // 
            // txtCameraExposure
            // 
            txtCameraExposure.Location = new System.Drawing.Point(470, 68);
            txtCameraExposure.Name = "txtCameraExposure";
            txtCameraExposure.Size = new System.Drawing.Size(80, 29);
            txtCameraExposure.TabIndex = 7;
            // 
            // lblCameraGain
            // 
            lblCameraGain.AutoSize = true;
            lblCameraGain.Location = new System.Drawing.Point(580, 70);
            lblCameraGain.Name = "lblCameraGain";
            lblCameraGain.Size = new System.Drawing.Size(42, 21);
            lblCameraGain.TabIndex = 8;
            lblCameraGain.Text = "Gain";
            // 
            // txtCameraGain
            // 
            txtCameraGain.Location = new System.Drawing.Point(640, 68);
            txtCameraGain.Name = "txtCameraGain";
            txtCameraGain.Size = new System.Drawing.Size(80, 29);
            txtCameraGain.TabIndex = 9;
            // 
            // grpShifts
            // 
            grpShifts.Controls.Add(dgvShifts);
            grpShifts.Location = new System.Drawing.Point(8, 714);
            grpShifts.Name = "grpShifts";
            grpShifts.Size = new System.Drawing.Size(430, 145);
            grpShifts.TabIndex = 7;
            grpShifts.TabStop = false;
            grpShifts.Text = "Shifts";
            // 
            // dgvShifts
            // 
            dgvShifts.AllowUserToAddRows = false;
            dgvShifts.BackgroundColor = System.Drawing.SystemColors.Window;
            dgvShifts.ColumnHeadersHeight = 26;
            dgvShifts.Columns.AddRange(new DataGridViewColumn[] { colShiftName, colShiftStart, colShiftEnd });
            dgvShifts.Location = new System.Drawing.Point(8, 20);
            dgvShifts.Name = "dgvShifts";
            dgvShifts.RowHeadersWidth = 51;
            dgvShifts.RowTemplate.Height = 26;
            dgvShifts.Size = new System.Drawing.Size(410, 110);
            dgvShifts.TabIndex = 0;
            // 
            // colShiftName
            // 
            colShiftName.HeaderText = "Shift Name";
            colShiftName.MinimumWidth = 6;
            colShiftName.Name = "colShiftName";
            colShiftName.Width = 120;
            // 
            // colShiftStart
            // 
            colShiftStart.HeaderText = "Start";
            colShiftStart.MinimumWidth = 6;
            colShiftStart.Name = "colShiftStart";
            colShiftStart.Width = 120;
            // 
            // colShiftEnd
            // 
            colShiftEnd.HeaderText = "End";
            colShiftEnd.MinimumWidth = 6;
            colShiftEnd.Name = "colShiftEnd";
            colShiftEnd.Width = 120;
            // 
            // grpS3
            // 
            grpS3.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            grpS3.Controls.Add(lblBucketName);
            grpS3.Controls.Add(txtBucketName);
            grpS3.Controls.Add(lblAWSRegion);
            grpS3.Controls.Add(txtAWSRegion);
            grpS3.Controls.Add(lblAccessKey);
            grpS3.Controls.Add(txtAccessKey);
            grpS3.Controls.Add(chkUseS3);
            grpS3.Controls.Add(lblAccessSecret);
            grpS3.Controls.Add(txtAccessSecret);
            grpS3.Location = new System.Drawing.Point(427, 714);
            grpS3.Name = "grpS3";
            grpS3.Size = new System.Drawing.Size(430, 145);
            grpS3.TabIndex = 8;
            grpS3.TabStop = false;
            grpS3.Text = "S3 / Cloud Storage";
            // 
            // lblBucketName
            // 
            lblBucketName.AutoSize = true;
            lblBucketName.Location = new System.Drawing.Point(6, 25);
            lblBucketName.Name = "lblBucketName";
            lblBucketName.Size = new System.Drawing.Size(102, 21);
            lblBucketName.TabIndex = 0;
            lblBucketName.Text = "Bucket Name";
            // 
            // txtBucketName
            // 
            txtBucketName.Location = new System.Drawing.Point(120, 20);
            txtBucketName.Name = "txtBucketName";
            txtBucketName.Size = new System.Drawing.Size(160, 29);
            txtBucketName.TabIndex = 1;
            // 
            // lblAWSRegion
            // 
            lblAWSRegion.AutoSize = true;
            lblAWSRegion.Location = new System.Drawing.Point(6, 57);
            lblAWSRegion.Name = "lblAWSRegion";
            lblAWSRegion.Size = new System.Drawing.Size(96, 21);
            lblAWSRegion.TabIndex = 2;
            lblAWSRegion.Text = "AWS Region";
            // 
            // txtAWSRegion
            // 
            txtAWSRegion.Location = new System.Drawing.Point(120, 52);
            txtAWSRegion.Name = "txtAWSRegion";
            txtAWSRegion.Size = new System.Drawing.Size(120, 29);
            txtAWSRegion.TabIndex = 3;
            // 
            // lblAccessKey
            // 
            lblAccessKey.AutoSize = true;
            lblAccessKey.Location = new System.Drawing.Point(310, 25);
            lblAccessKey.Name = "lblAccessKey";
            lblAccessKey.Size = new System.Drawing.Size(85, 21);
            lblAccessKey.TabIndex = 4;
            lblAccessKey.Text = "Access Key";
            // 
            // txtAccessKey
            // 
            txtAccessKey.Location = new System.Drawing.Point(405, 20);
            txtAccessKey.Name = "txtAccessKey";
            txtAccessKey.Size = new System.Drawing.Size(120, 29);
            txtAccessKey.TabIndex = 5;
            // 
            // chkUseS3
            // 
            chkUseS3.AutoSize = true;
            chkUseS3.Location = new System.Drawing.Point(6, 86);
            chkUseS3.Name = "chkUseS3";
            chkUseS3.Size = new System.Drawing.Size(80, 25);
            chkUseS3.TabIndex = 6;
            chkUseS3.Text = "Use S3";
            // 
            // lblAccessSecret
            // 
            lblAccessSecret.AutoSize = true;
            lblAccessSecret.Location = new System.Drawing.Point(6, 119);
            lblAccessSecret.Name = "lblAccessSecret";
            lblAccessSecret.Size = new System.Drawing.Size(82, 21);
            lblAccessSecret.TabIndex = 7;
            lblAccessSecret.Text = "Secret Key";
            // 
            // txtAccessSecret
            // 
            txtAccessSecret.Location = new System.Drawing.Point(120, 114);
            txtAccessSecret.Name = "txtAccessSecret";
            txtAccessSecret.PasswordChar = '●';
            txtAccessSecret.Size = new System.Drawing.Size(290, 29);
            txtAccessSecret.TabIndex = 8;
            // 
            // btnSaveHardware
            // 
            btnSaveHardware.BackColor = System.Drawing.Color.FromArgb(83, 74, 183);
            btnSaveHardware.FlatStyle = FlatStyle.Flat;
            btnSaveHardware.ForeColor = System.Drawing.Color.White;
            btnSaveHardware.Location = new System.Drawing.Point(740, 869);
            btnSaveHardware.Name = "btnSaveHardware";
            btnSaveHardware.Size = new System.Drawing.Size(130, 30);
            btnSaveHardware.TabIndex = 9;
            btnSaveHardware.Text = "💾  Save to Database";
            btnSaveHardware.UseVisualStyleBackColor = false;
            btnSaveHardware.Click += btnSaveHardware_Click;
            // 
            // tabProduct
            // 
            tabProduct.Controls.Add(lblWeightsPath);
            tabProduct.Controls.Add(btnBrowseWeights);
            tabProduct.Controls.Add(grpDefault);
            tabProduct.Controls.Add(grpWeightList);
            tabProduct.Controls.Add(btnAddProduct);
            tabProduct.Controls.Add(btnEditProduct);
            tabProduct.Controls.Add(btnDeleteProduct);
            tabProduct.Controls.Add(btnSaveProduct);
            tabProduct.Location = new System.Drawing.Point(4, 30);
            tabProduct.Name = "tabProduct";
            tabProduct.Padding = new Padding(4);
            tabProduct.Size = new System.Drawing.Size(912, 686);
            tabProduct.TabIndex = 1;
            tabProduct.Text = "  📦  ProductConfig  ";
            tabProduct.UseVisualStyleBackColor = true;
            // 
            // lblWeightsPath
            // 
            lblWeightsPath.AutoSize = true;
            lblWeightsPath.Location = new System.Drawing.Point(10, 14);
            lblWeightsPath.Name = "lblWeightsPath";
            lblWeightsPath.Size = new System.Drawing.Size(229, 21);
            lblWeightsPath.TabIndex = 0;
            lblWeightsPath.Text = "Product Config (SQLite-backed)";
            // 
            // btnBrowseWeights
            // 
            btnBrowseWeights.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnBrowseWeights.Location = new System.Drawing.Point(640, 8);
            btnBrowseWeights.Name = "btnBrowseWeights";
            btnBrowseWeights.Size = new System.Drawing.Size(160, 26);
            btnBrowseWeights.TabIndex = 1;
            btnBrowseWeights.Text = "📥  Import from XML…";
            btnBrowseWeights.UseVisualStyleBackColor = false;
            btnBrowseWeights.Click += btnBrowseWeights_Click;
            // 
            // grpDefault
            // 
            grpDefault.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            grpDefault.Controls.Add(lblDefaultProduct);
            grpDefault.Controls.Add(txtDefaultProduct);
            grpDefault.Controls.Add(lblDefaultMin);
            grpDefault.Controls.Add(txtDefaultMin);
            grpDefault.Controls.Add(lblDefaultMax);
            grpDefault.Controls.Add(txtDefaultMax);
            grpDefault.Location = new System.Drawing.Point(8, 44);
            grpDefault.Name = "grpDefault";
            grpDefault.Size = new System.Drawing.Size(870, 70);
            grpDefault.TabIndex = 2;
            grpDefault.TabStop = false;
            grpDefault.Text = "Default Weight Range";
            // 
            // lblDefaultProduct
            // 
            lblDefaultProduct.AutoSize = true;
            lblDefaultProduct.Location = new System.Drawing.Point(6, 31);
            lblDefaultProduct.Name = "lblDefaultProduct";
            lblDefaultProduct.Size = new System.Drawing.Size(64, 21);
            lblDefaultProduct.TabIndex = 0;
            lblDefaultProduct.Text = "Product";
            // 
            // txtDefaultProduct
            // 
            txtDefaultProduct.Location = new System.Drawing.Point(100, 26);
            txtDefaultProduct.Name = "txtDefaultProduct";
            txtDefaultProduct.Size = new System.Drawing.Size(200, 29);
            txtDefaultProduct.TabIndex = 1;
            // 
            // lblDefaultMin
            // 
            lblDefaultMin.AutoSize = true;
            lblDefaultMin.Location = new System.Drawing.Point(320, 31);
            lblDefaultMin.Name = "lblDefaultMin";
            lblDefaultMin.Size = new System.Drawing.Size(113, 21);
            lblDefaultMin.TabIndex = 2;
            lblDefaultMin.Text = "Min Weight (g)";
            // 
            // txtDefaultMin
            // 
            txtDefaultMin.Location = new System.Drawing.Point(460, 26);
            txtDefaultMin.Name = "txtDefaultMin";
            txtDefaultMin.Size = new System.Drawing.Size(100, 29);
            txtDefaultMin.TabIndex = 3;
            // 
            // lblDefaultMax
            // 
            lblDefaultMax.AutoSize = true;
            lblDefaultMax.Location = new System.Drawing.Point(580, 31);
            lblDefaultMax.Name = "lblDefaultMax";
            lblDefaultMax.Size = new System.Drawing.Size(115, 21);
            lblDefaultMax.TabIndex = 4;
            lblDefaultMax.Text = "Max Weight (g)";
            // 
            // txtDefaultMax
            // 
            txtDefaultMax.Location = new System.Drawing.Point(720, 26);
            txtDefaultMax.Name = "txtDefaultMax";
            txtDefaultMax.Size = new System.Drawing.Size(100, 29);
            txtDefaultMax.TabIndex = 5;
            // 
            // grpWeightList
            // 
            grpWeightList.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            grpWeightList.Controls.Add(dgvWeights);
            grpWeightList.Location = new System.Drawing.Point(8, 124);
            grpWeightList.Name = "grpWeightList";
            grpWeightList.Size = new System.Drawing.Size(870, 430);
            grpWeightList.TabIndex = 3;
            grpWeightList.TabStop = false;
            grpWeightList.Text = "Product Weight Configs";
            // 
            // dgvWeights
            // 
            dgvWeights.AllowUserToAddRows = false;
            dgvWeights.AllowUserToDeleteRows = false;
            dgvWeights.BackgroundColor = System.Drawing.SystemColors.Window;
            dgvWeights.ColumnHeadersHeight = 28;
            dgvWeights.Columns.AddRange(new DataGridViewColumn[] { colProduct, colProductClass, colMinWeight, colMaxWeight });
            dgvWeights.Dock = DockStyle.Fill;
            dgvWeights.Location = new System.Drawing.Point(3, 25);
            dgvWeights.MultiSelect = false;
            dgvWeights.Name = "dgvWeights";
            dgvWeights.ReadOnly = true;
            dgvWeights.RowHeadersWidth = 51;
            dgvWeights.RowTemplate.Height = 26;
            dgvWeights.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvWeights.Size = new System.Drawing.Size(864, 402);
            dgvWeights.TabIndex = 0;
            dgvWeights.CellDoubleClick += dgvWeights_CellDoubleClick;
            // 
            // colProduct
            // 
            colProduct.HeaderText = "Product Name";
            colProduct.MinimumWidth = 6;
            colProduct.Name = "colProduct";
            colProduct.ReadOnly = true;
            colProduct.Width = 240;
            // 
            // colProductClass
            // 
            colProductClass.HeaderText = "Product Class";
            colProductClass.MinimumWidth = 6;
            colProductClass.Name = "colProductClass";
            colProductClass.ReadOnly = true;
            colProductClass.Width = 240;
            // 
            // colMinWeight
            // 
            colMinWeight.HeaderText = "Min Weight (g)";
            colMinWeight.MinimumWidth = 6;
            colMinWeight.Name = "colMinWeight";
            colMinWeight.ReadOnly = true;
            colMinWeight.Width = 170;
            // 
            // colMaxWeight
            // 
            colMaxWeight.HeaderText = "Max Weight (g)";
            colMaxWeight.MinimumWidth = 6;
            colMaxWeight.Name = "colMaxWeight";
            colMaxWeight.ReadOnly = true;
            colMaxWeight.Width = 170;
            // 
            // btnAddProduct
            // 
            btnAddProduct.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnAddProduct.BackColor = System.Drawing.Color.FromArgb(40, 120, 200);
            btnAddProduct.FlatStyle = FlatStyle.Flat;
            btnAddProduct.ForeColor = System.Drawing.Color.White;
            btnAddProduct.Location = new System.Drawing.Point(16, 564);
            btnAddProduct.Name = "btnAddProduct";
            btnAddProduct.Size = new System.Drawing.Size(100, 30);
            btnAddProduct.TabIndex = 4;
            btnAddProduct.Text = "➕  Add";
            btnAddProduct.UseVisualStyleBackColor = false;
            btnAddProduct.Click += btnAddProduct_Click;
            // 
            // btnEditProduct
            // 
            btnEditProduct.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnEditProduct.BackColor = System.Drawing.Color.FromArgb(83, 74, 183);
            btnEditProduct.FlatStyle = FlatStyle.Flat;
            btnEditProduct.ForeColor = System.Drawing.Color.White;
            btnEditProduct.Location = new System.Drawing.Point(124, 564);
            btnEditProduct.Name = "btnEditProduct";
            btnEditProduct.Size = new System.Drawing.Size(100, 30);
            btnEditProduct.TabIndex = 5;
            btnEditProduct.Text = "✏  Edit";
            btnEditProduct.UseVisualStyleBackColor = false;
            btnEditProduct.Click += btnEditProduct_Click;
            // 
            // btnDeleteProduct
            // 
            btnDeleteProduct.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnDeleteProduct.BackColor = System.Drawing.Color.FromArgb(180, 50, 50);
            btnDeleteProduct.FlatStyle = FlatStyle.Flat;
            btnDeleteProduct.ForeColor = System.Drawing.Color.White;
            btnDeleteProduct.Location = new System.Drawing.Point(232, 564);
            btnDeleteProduct.Name = "btnDeleteProduct";
            btnDeleteProduct.Size = new System.Drawing.Size(100, 30);
            btnDeleteProduct.TabIndex = 6;
            btnDeleteProduct.Text = "🗑  Delete";
            btnDeleteProduct.UseVisualStyleBackColor = false;
            btnDeleteProduct.Click += btnDeleteProduct_Click;
            // 
            // btnSaveProduct
            // 
            btnSaveProduct.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnSaveProduct.BackColor = System.Drawing.Color.FromArgb(15, 110, 86);
            btnSaveProduct.FlatStyle = FlatStyle.Flat;
            btnSaveProduct.ForeColor = System.Drawing.Color.White;
            btnSaveProduct.Location = new System.Drawing.Point(700, 564);
            btnSaveProduct.Name = "btnSaveProduct";
            btnSaveProduct.Size = new System.Drawing.Size(180, 30);
            btnSaveProduct.TabIndex = 7;
            btnSaveProduct.Text = "💾  Save to Database";
            btnSaveProduct.UseVisualStyleBackColor = false;
            btnSaveProduct.Click += btnSaveProduct_Click;
            // 
            // tabCamera
            // 
            tabCamera.Controls.Add(grpCamera);
            tabCamera.Location = new System.Drawing.Point(4, 30);
            tabCamera.Name = "tabCamera";
            tabCamera.Padding = new Padding(4);
            tabCamera.Size = new System.Drawing.Size(912, 642);
            tabCamera.TabIndex = 2;
            tabCamera.Text = "  📷  Camera Config  ";
            tabCamera.UseVisualStyleBackColor = true;
            // 
            // grpCamera
            // 
            grpCamera.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            grpCamera.Controls.Add(tabCameraSteps);
            grpCamera.Location = new System.Drawing.Point(8, 8);
            grpCamera.Name = "grpCamera";
            grpCamera.Size = new System.Drawing.Size(870, 636);
            grpCamera.TabIndex = 0;
            grpCamera.TabStop = false;
            grpCamera.Text = "MindVision Camera";
            // 
            // tabCameraSteps
            // 
            tabCameraSteps.Controls.Add(tabStepCapture);
            tabCameraSteps.Controls.Add(tabStepEmbed);
            tabCameraSteps.Dock = DockStyle.Fill;
            tabCameraSteps.Location = new System.Drawing.Point(3, 25);
            tabCameraSteps.Name = "tabCameraSteps";
            tabCameraSteps.SelectedIndex = 0;
            tabCameraSteps.Size = new System.Drawing.Size(864, 608);
            tabCameraSteps.TabIndex = 0;
            // 
            // tabStepCapture
            // 
            tabStepCapture.Controls.Add(lblCameraProduct);
            tabStepCapture.Controls.Add(cmbCameraProduct);
            tabStepCapture.Controls.Add(lblRawCamera);
            tabStepCapture.Controls.Add(picCamera);
            tabStepCapture.Controls.Add(lblCroppedCamera);
            tabStepCapture.Controls.Add(picCroppedCamera);
            tabStepCapture.Controls.Add(btnStartCamera);
            tabStepCapture.Controls.Add(chkHardwareTrigger);
            tabStepCapture.Controls.Add(lblCameraDetails);
            tabStepCapture.Controls.Add(btnCameraSettings);
            tabStepCapture.Controls.Add(lblCapturedImagesHeader);
            tabStepCapture.Controls.Add(chkCapturedSelectAll);
            tabStepCapture.Controls.Add(btnDeleteCapturedSelected);
            tabStepCapture.Controls.Add(dgvCapturedImages);
            tabStepCapture.Location = new System.Drawing.Point(4, 30);
            tabStepCapture.Name = "tabStepCapture";
            tabStepCapture.Padding = new Padding(4);
            tabStepCapture.Size = new System.Drawing.Size(856, 574);
            tabStepCapture.TabIndex = 0;
            tabStepCapture.Text = "📸  Step 1 — Capture Images";
            tabStepCapture.UseVisualStyleBackColor = true;
            // 
            // lblCameraProduct
            // 
            lblCameraProduct.AutoSize = true;
            lblCameraProduct.BackColor = System.Drawing.Color.Transparent;
            lblCameraProduct.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            lblCameraProduct.Location = new System.Drawing.Point(20, 22);
            lblCameraProduct.Name = "lblCameraProduct";
            lblCameraProduct.Size = new System.Drawing.Size(154, 28);
            lblCameraProduct.TabIndex = 0;
            lblCameraProduct.Text = "Select Product:";
            // 
            // cmbCameraProduct
            // 
            cmbCameraProduct.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCameraProduct.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            cmbCameraProduct.FormattingEnabled = true;
            cmbCameraProduct.Location = new System.Drawing.Point(20, 12);
            cmbCameraProduct.Name = "cmbCameraProduct";
            cmbCameraProduct.Size = new System.Drawing.Size(360, 38);
            cmbCameraProduct.TabIndex = 0;
            cmbCameraProduct.SelectedValueChanged += cmbCameraProduct_SelectedValueChanged;
            // 
            // lblRawCamera
            // 
            lblRawCamera.AutoSize = true;
            lblRawCamera.BackColor = System.Drawing.Color.Transparent;
            lblRawCamera.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            lblRawCamera.Location = new System.Drawing.Point(280, 10);
            lblRawCamera.Name = "lblRawCamera";
            lblRawCamera.Size = new System.Drawing.Size(94, 21);
            lblRawCamera.TabIndex = 1;
            lblRawCamera.Text = "Raw Image";
            // 
            // picCamera
            // 
            picCamera.BackColor = System.Drawing.Color.Black;
            picCamera.BorderStyle = BorderStyle.FixedSingle;
            picCamera.Location = new System.Drawing.Point(280, 30);
            picCamera.Name = "picCamera";
            picCamera.Size = new System.Drawing.Size(400, 320);
            picCamera.SizeMode = PictureBoxSizeMode.Zoom;
            picCamera.TabIndex = 1;
            picCamera.TabStop = false;
            // 
            // lblCroppedCamera
            // 
            lblCroppedCamera.AutoSize = true;
            lblCroppedCamera.BackColor = System.Drawing.Color.Transparent;
            lblCroppedCamera.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            lblCroppedCamera.Location = new System.Drawing.Point(700, 10);
            lblCroppedCamera.Name = "lblCroppedCamera";
            lblCroppedCamera.Size = new System.Drawing.Size(127, 21);
            lblCroppedCamera.TabIndex = 2;
            lblCroppedCamera.Text = "Cropped Image";
            // 
            // picCroppedCamera
            // 
            picCroppedCamera.BackColor = System.Drawing.Color.Black;
            picCroppedCamera.BorderStyle = BorderStyle.FixedSingle;
            picCroppedCamera.Location = new System.Drawing.Point(700, 30);
            picCroppedCamera.Name = "picCroppedCamera";
            picCroppedCamera.Size = new System.Drawing.Size(400, 320);
            picCroppedCamera.SizeMode = PictureBoxSizeMode.Zoom;
            picCroppedCamera.TabIndex = 2;
            picCroppedCamera.TabStop = false;
            // 
            // btnStartCamera
            // 
            btnStartCamera.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            btnStartCamera.Location = new System.Drawing.Point(280, 470);
            btnStartCamera.Name = "btnStartCamera";
            btnStartCamera.Size = new System.Drawing.Size(160, 52);
            btnStartCamera.TabIndex = 3;
            btnStartCamera.Text = "▶  Start";
            btnStartCamera.UseVisualStyleBackColor = false;
            btnStartCamera.Click += btnStartCamera_Click;
            // 
            // chkHardwareTrigger
            // 
            chkHardwareTrigger.AutoSize = true;
            chkHardwareTrigger.Checked = true;
            chkHardwareTrigger.CheckState = CheckState.Checked;
            chkHardwareTrigger.Location = new System.Drawing.Point(560, 478);
            chkHardwareTrigger.Name = "chkHardwareTrigger";
            chkHardwareTrigger.Size = new System.Drawing.Size(163, 25);
            chkHardwareTrigger.TabIndex = 4;
            chkHardwareTrigger.Text = "Use Sensor Trigger";
            // 
            // lblCameraDetails
            // 
            lblCameraDetails.Location = new System.Drawing.Point(20, 120);
            lblCameraDetails.Name = "lblCameraDetails";
            lblCameraDetails.Size = new System.Drawing.Size(220, 250);
            lblCameraDetails.TabIndex = 2;
            lblCameraDetails.Text = "Camera Details";
            // 
            // btnCameraSettings
            // 
            btnCameraSettings.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnCameraSettings.FlatStyle = FlatStyle.Flat;
            btnCameraSettings.Font = new System.Drawing.Font("Segoe UI Symbol", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            btnCameraSettings.Location = new System.Drawing.Point(1446, 10);
            btnCameraSettings.Name = "btnCameraSettings";
            btnCameraSettings.Size = new System.Drawing.Size(60, 52);
            btnCameraSettings.TabIndex = 3;
            btnCameraSettings.Text = "⚙";
            btnCameraSettings.UseCompatibleTextRendering = true;
            btnCameraSettings.UseVisualStyleBackColor = true;
            btnCameraSettings.Click += btnCameraSettings_Click;
            // 
            // lblCapturedImagesHeader
            // 
            lblCapturedImagesHeader.AutoSize = true;
            lblCapturedImagesHeader.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            lblCapturedImagesHeader.Location = new System.Drawing.Point(20, 520);
            lblCapturedImagesHeader.Name = "lblCapturedImagesHeader";
            lblCapturedImagesHeader.Size = new System.Drawing.Size(128, 20);
            lblCapturedImagesHeader.TabIndex = 5;
            lblCapturedImagesHeader.Text = "Captured Images";
            // 
            // chkCapturedSelectAll
            // 
            chkCapturedSelectAll.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            chkCapturedSelectAll.AutoSize = true;
            chkCapturedSelectAll.BackColor = System.Drawing.Color.Transparent;
            chkCapturedSelectAll.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            chkCapturedSelectAll.Location = new System.Drawing.Point(653, 0);
            chkCapturedSelectAll.Name = "chkCapturedSelectAll";
            chkCapturedSelectAll.Size = new System.Drawing.Size(107, 27);
            chkCapturedSelectAll.TabIndex = 6;
            chkCapturedSelectAll.Text = "Select All";
            chkCapturedSelectAll.UseVisualStyleBackColor = false;
            chkCapturedSelectAll.CheckedChanged += chkCapturedSelectAll_CheckedChanged;
            // 
            // btnDeleteCapturedSelected
            // 
            btnDeleteCapturedSelected.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnDeleteCapturedSelected.Enabled = false;
            btnDeleteCapturedSelected.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            btnDeleteCapturedSelected.Location = new System.Drawing.Point(656, 0);
            btnDeleteCapturedSelected.Name = "btnDeleteCapturedSelected";
            btnDeleteCapturedSelected.Size = new System.Drawing.Size(170, 30);
            btnDeleteCapturedSelected.TabIndex = 7;
            btnDeleteCapturedSelected.Text = "🗑  Delete Selected";
            btnDeleteCapturedSelected.UseVisualStyleBackColor = false;
            btnDeleteCapturedSelected.Click += btnDeleteCapturedSelected_Click;
            // 
            // dgvCapturedImages
            // 
            dgvCapturedImages.AllowUserToAddRows = false;
            dgvCapturedImages.AllowUserToDeleteRows = false;
            dgvCapturedImages.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvCapturedImages.BackgroundColor = System.Drawing.SystemColors.Window;
            dgvCapturedImages.ColumnHeadersHeight = 26;
            dgvCapturedImages.Columns.AddRange(new DataGridViewColumn[] { colCapSelect, colCapSrNo });
            dgvCapturedImages.Location = new System.Drawing.Point(20, 545);
            dgvCapturedImages.MultiSelect = false;
            dgvCapturedImages.Name = "dgvCapturedImages";
            dgvCapturedImages.RowHeadersWidth = 51;
            dgvCapturedImages.RowTemplate.Height = 24;
            dgvCapturedImages.SelectionMode = DataGridViewSelectionMode.CellSelect;
            dgvCapturedImages.Size = new System.Drawing.Size(1486, 599);
            dgvCapturedImages.TabIndex = 6;
            // 
            // colCapSelect
            // 
            colCapSelect.HeaderText = "";
            colCapSelect.MinimumWidth = 6;
            colCapSelect.Name = "colCapSelect";
            colCapSelect.Resizable = DataGridViewTriState.False;
            colCapSelect.Width = 40;
            // 
            // colCapSrNo
            // 
            colCapSrNo.HeaderText = "Sr. No";
            colCapSrNo.MinimumWidth = 6;
            colCapSrNo.Name = "colCapSrNo";
            colCapSrNo.ReadOnly = true;
            colCapSrNo.SortMode = DataGridViewColumnSortMode.NotSortable;
            colCapSrNo.Width = 60;
            // 
            // tabStepEmbed
            // 
            tabStepEmbed.Controls.Add(flpEmbedImages);
            tabStepEmbed.Controls.Add(pnlEmbedTop);
            tabStepEmbed.Controls.Add(pnlEmbedBottom);
            tabStepEmbed.Location = new System.Drawing.Point(4, 29);
            tabStepEmbed.Name = "tabStepEmbed";
            tabStepEmbed.Size = new System.Drawing.Size(856, 621);
            tabStepEmbed.TabIndex = 1;
            tabStepEmbed.Text = "\U0001f9ec  Step 2 — Generate Embedding";
            tabStepEmbed.UseVisualStyleBackColor = true;
            // 
            // flpEmbedImages
            // 
            flpEmbedImages.AutoScroll = true;
            flpEmbedImages.BackColor = System.Drawing.Color.Transparent;
            flpEmbedImages.Dock = DockStyle.Fill;
            flpEmbedImages.Location = new System.Drawing.Point(0, 72);
            flpEmbedImages.Name = "flpEmbedImages";
            flpEmbedImages.Padding = new Padding(16);
            flpEmbedImages.Size = new System.Drawing.Size(856, 469);
            flpEmbedImages.TabIndex = 0;
            // 
            // pnlEmbedTop
            // 
            pnlEmbedTop.Controls.Add(cmbEmbedProduct);
            pnlEmbedTop.Controls.Add(lblEmbedProduct);
            pnlEmbedTop.Controls.Add(chkEmbedSelectAll);
            pnlEmbedTop.Controls.Add(btnEmbedDeleteSelected);
            pnlEmbedTop.Dock = DockStyle.Top;
            pnlEmbedTop.Location = new System.Drawing.Point(0, 0);
            pnlEmbedTop.Name = "pnlEmbedTop";
            pnlEmbedTop.Padding = new Padding(20, 12, 20, 12);
            pnlEmbedTop.Size = new System.Drawing.Size(856, 72);
            pnlEmbedTop.TabIndex = 1;
            // 
            // cmbEmbedProduct
            // 
            cmbEmbedProduct.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbEmbedProduct.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            cmbEmbedProduct.FormattingEnabled = true;
            cmbEmbedProduct.Location = new System.Drawing.Point(170, 17);
            cmbEmbedProduct.Name = "cmbEmbedProduct";
            cmbEmbedProduct.Size = new System.Drawing.Size(360, 36);
            cmbEmbedProduct.TabIndex = 0;
            cmbEmbedProduct.SelectedValueChanged += cmbEmbedProduct_SelectedValueChanged;
            // 
            // lblEmbedProduct
            // 
            lblEmbedProduct.AutoSize = true;
            lblEmbedProduct.BackColor = System.Drawing.Color.Transparent;
            lblEmbedProduct.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            lblEmbedProduct.Location = new System.Drawing.Point(20, 22);
            lblEmbedProduct.Name = "lblEmbedProduct";
            lblEmbedProduct.Size = new System.Drawing.Size(154, 28);
            lblEmbedProduct.TabIndex = 1;
            lblEmbedProduct.Text = "Select Product:";
            // 
            // chkEmbedSelectAll
            // 
            chkEmbedSelectAll.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            chkEmbedSelectAll.AutoSize = true;
            chkEmbedSelectAll.BackColor = System.Drawing.Color.Transparent;
            chkEmbedSelectAll.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            chkEmbedSelectAll.Location = new System.Drawing.Point(1203, 25);
            chkEmbedSelectAll.Name = "chkEmbedSelectAll";
            chkEmbedSelectAll.Size = new System.Drawing.Size(107, 27);
            chkEmbedSelectAll.TabIndex = 2;
            chkEmbedSelectAll.Text = "Select All";
            chkEmbedSelectAll.UseVisualStyleBackColor = false;
            chkEmbedSelectAll.CheckedChanged += chkEmbedSelectAll_CheckedChanged;
            // 
            // btnEmbedDeleteSelected
            // 
            btnEmbedDeleteSelected.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnEmbedDeleteSelected.Enabled = false;
            btnEmbedDeleteSelected.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            btnEmbedDeleteSelected.Location = new System.Drawing.Point(1316, 17);
            btnEmbedDeleteSelected.Name = "btnEmbedDeleteSelected";
            btnEmbedDeleteSelected.Size = new System.Drawing.Size(170, 36);
            btnEmbedDeleteSelected.TabIndex = 3;
            btnEmbedDeleteSelected.Text = "🗑  Delete Selected";
            btnEmbedDeleteSelected.UseVisualStyleBackColor = false;
            btnEmbedDeleteSelected.Click += btnEmbedDeleteSelected_Click;
            // 
            // pnlEmbedBottom
            // 
            pnlEmbedBottom.Controls.Add(btnGenerateEmbedding);
            pnlEmbedBottom.Controls.Add(lblStep2Instructions);
            pnlEmbedBottom.Dock = DockStyle.Bottom;
            pnlEmbedBottom.Location = new System.Drawing.Point(0, 541);
            pnlEmbedBottom.Name = "pnlEmbedBottom";
            pnlEmbedBottom.Padding = new Padding(20, 12, 20, 12);
            pnlEmbedBottom.Size = new System.Drawing.Size(856, 80);
            pnlEmbedBottom.TabIndex = 2;
            // 
            // btnGenerateEmbedding
            // 
            btnGenerateEmbedding.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            btnGenerateEmbedding.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            btnGenerateEmbedding.Location = new System.Drawing.Point(656, 0);
            btnGenerateEmbedding.Name = "btnGenerateEmbedding";
            btnGenerateEmbedding.Size = new System.Drawing.Size(220, 56);
            btnGenerateEmbedding.TabIndex = 0;
            btnGenerateEmbedding.Text = "\U0001f9ec  Generate Embedding";
            btnGenerateEmbedding.Click += btnGenerateEmbedding_Click;
            // 
            // lblStep2Instructions
            // 
            lblStep2Instructions.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            lblStep2Instructions.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            lblStep2Instructions.Location = new System.Drawing.Point(20, 12);
            lblStep2Instructions.Name = "lblStep2Instructions";
            lblStep2Instructions.Size = new System.Drawing.Size(560, 56);
            lblStep2Instructions.TabIndex = 1;
            lblStep2Instructions.Text = "Select a product above, review the cropped samples, then click Generate Embedding to launch the make_embedding pipeline.";
            lblStep2Instructions.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlTitleBar
            // 
            pnlTitleBar.BackColor = System.Drawing.Color.FromArgb(45, 74, 72);
            pnlTitleBar.Controls.Add(lblAppTitle);
            pnlTitleBar.Controls.Add(btnTitleLogout);
            pnlTitleBar.Controls.Add(btnTitleClose);
            pnlTitleBar.Dock = DockStyle.Top;
            pnlTitleBar.Location = new System.Drawing.Point(0, 0);
            pnlTitleBar.Name = "pnlTitleBar";
            pnlTitleBar.Size = new System.Drawing.Size(920, 44);
            pnlTitleBar.TabIndex = 1;
            // 
            // lblAppTitle
            // 
            lblAppTitle.BackColor = System.Drawing.Color.Transparent;
            lblAppTitle.Dock = DockStyle.Fill;
            lblAppTitle.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            lblAppTitle.ForeColor = System.Drawing.Color.White;
            lblAppTitle.Location = new System.Drawing.Point(0, 0);
            lblAppTitle.Name = "lblAppTitle";
            lblAppTitle.Size = new System.Drawing.Size(660, 44);
            lblAppTitle.TabIndex = 0;
            lblAppTitle.Text = "Tracksure Admin Application";
            lblAppTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnTitleLogout
            // 
            btnTitleLogout.Dock = DockStyle.Right;
            btnTitleLogout.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            btnTitleLogout.Location = new System.Drawing.Point(660, 0);
            btnTitleLogout.Name = "btnTitleLogout";
            btnTitleLogout.Size = new System.Drawing.Size(130, 44);
            btnTitleLogout.TabIndex = 1;
            btnTitleLogout.Text = "⎋  Log Out";
            btnTitleLogout.UseVisualStyleBackColor = false;
            btnTitleLogout.Click += btnTitleLogout_Click;
            // 
            // btnTitleClose
            // 
            btnTitleClose.Dock = DockStyle.Right;
            btnTitleClose.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            btnTitleClose.Location = new System.Drawing.Point(790, 0);
            btnTitleClose.Name = "btnTitleClose";
            btnTitleClose.Size = new System.Drawing.Size(130, 44);
            btnTitleClose.TabIndex = 2;
            btnTitleClose.Text = "✕  Close";
            btnTitleClose.UseVisualStyleBackColor = false;
            btnTitleClose.Click += btnTitleClose_Click;
            // 
            // ConfigEditorForm
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = System.Drawing.Color.FromArgb(45, 74, 72);
            ClientSize = new System.Drawing.Size(920, 720);
            Controls.Add(tabControl1);
            Controls.Add(pnlTitleBar);
            Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            ForeColor = System.Drawing.Color.White;
            FormBorderStyle = FormBorderStyle.None;
            MinimumSize = new System.Drawing.Size(860, 600);
            Name = "ConfigEditorForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Tracksure Admin — Configuration";
            WindowState = FormWindowState.Maximized;
            tabControl1.ResumeLayout(false);
            tabHardware.ResumeLayout(false);
            pnlHardwareScroll.ResumeLayout(false);
            pnlHardwareScroll.PerformLayout();
            grpCompany.ResumeLayout(false);
            grpCompany.PerformLayout();
            grpNetwork.ResumeLayout(false);
            grpNetwork.PerformLayout();
            grpMachine.ResumeLayout(false);
            grpMachine.PerformLayout();
            grpModBus.ResumeLayout(false);
            grpModBus.PerformLayout();
            grpCameraInfo.ResumeLayout(false);
            grpCameraInfo.PerformLayout();
            grpShifts.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvShifts).EndInit();
            grpS3.ResumeLayout(false);
            grpS3.PerformLayout();
            tabProduct.ResumeLayout(false);
            tabProduct.PerformLayout();
            grpDefault.ResumeLayout(false);
            grpDefault.PerformLayout();
            grpWeightList.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvWeights).EndInit();
            tabCamera.ResumeLayout(false);
            grpCamera.ResumeLayout(false);
            tabCameraSteps.ResumeLayout(false);
            tabStepCapture.ResumeLayout(false);
            tabStepCapture.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picCamera).EndInit();
            ((System.ComponentModel.ISupportInitialize)picCroppedCamera).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvCapturedImages).EndInit();
            tabStepEmbed.ResumeLayout(false);
            pnlEmbedTop.ResumeLayout(false);
            pnlEmbedTop.PerformLayout();
            pnlEmbedBottom.ResumeLayout(false);
            pnlTitleBar.ResumeLayout(false);
            ResumeLayout(false);
        }

        // ---- Field declarations ----
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabHardware;
        private System.Windows.Forms.TabPage tabProduct;
        private System.Windows.Forms.TabPage tabCamera;
        private System.Windows.Forms.Panel pnlHardwareScroll;
        private System.Windows.Forms.Label lblSettingsPath;
        private System.Windows.Forms.Button btnBrowseSettings;
        private System.Windows.Forms.GroupBox grpCompany;
        private System.Windows.Forms.Label lblCompanyName;
        private System.Windows.Forms.TextBox txtCompanyName;
        private System.Windows.Forms.Label lblCompanyId;
        private System.Windows.Forms.TextBox txtCompanyId;
        private System.Windows.Forms.Label lblState;
        private System.Windows.Forms.TextBox txtState;
        private System.Windows.Forms.Label lblDistrict;
        private System.Windows.Forms.TextBox txtDistrict;
        private System.Windows.Forms.Label lblAddress;
        private System.Windows.Forms.TextBox txtAddress;
        private System.Windows.Forms.Label lblLat;
        private System.Windows.Forms.TextBox txtLat;
        private System.Windows.Forms.Label lblLon;
        private System.Windows.Forms.TextBox txtLon;
        private System.Windows.Forms.GroupBox grpNetwork;
        private System.Windows.Forms.Label lblTcpIpAddress;
        private System.Windows.Forms.TextBox txtTcpIpAddress;
        private System.Windows.Forms.Label lblTcpIpPort;
        private System.Windows.Forms.TextBox txtTcpIpPort;
        private System.Windows.Forms.Label lblCrateResetHour;
        private System.Windows.Forms.TextBox txtCrateResetHour;
        private System.Windows.Forms.Label lblCrateResetMinute;
        private System.Windows.Forms.TextBox txtCrateResetMinute;
        private System.Windows.Forms.CheckBox chkUseTcp;
        private System.Windows.Forms.CheckBox chkIsResetNegated;
        private System.Windows.Forms.GroupBox grpMachine;
        private System.Windows.Forms.Label lblComPort;
        private System.Windows.Forms.TextBox txtComPort;
        private System.Windows.Forms.Label lblBaudRate;
        private System.Windows.Forms.TextBox txtBaudRate;
        private System.Windows.Forms.Label lblParity;
        private System.Windows.Forms.ComboBox cmbParity;
        private System.Windows.Forms.Label lblDataBits;
        private System.Windows.Forms.TextBox txtDataBits;
        private System.Windows.Forms.Label lblStopBits;
        private System.Windows.Forms.ComboBox cmbStopBits;
        private System.Windows.Forms.Label lblTriggerDelay;
        private System.Windows.Forms.TextBox txtTriggerDelay;
        private System.Windows.Forms.Label lblOnTime;
        private System.Windows.Forms.TextBox txtOnTime;
        private System.Windows.Forms.Label lblProcessTimeBuffer;
        private System.Windows.Forms.TextBox txtProcessTimeBuffer;
        private System.Windows.Forms.Label lblPreWaitTime;
        private System.Windows.Forms.TextBox txtPreWaitTime;
        private System.Windows.Forms.Label lblPostWaitTime;
        private System.Windows.Forms.TextBox txtPostWaitTime;
        private System.Windows.Forms.Label lblIPAddress;
        private System.Windows.Forms.TextBox txtIPAddress;
        private System.Windows.Forms.Label lblHost;
        private System.Windows.Forms.TextBox txtHost;
        private System.Windows.Forms.Label lblPort;
        private System.Windows.Forms.TextBox txtPort;
        private System.Windows.Forms.CheckBox chkUseSerialPort;
        private System.Windows.Forms.CheckBox chkUseReject;
        private System.Windows.Forms.CheckBox chkUseModBus;
        private System.Windows.Forms.GroupBox grpModBus;
        private System.Windows.Forms.Label lblModBusIP;
        private System.Windows.Forms.TextBox txtModBusIP;
        private System.Windows.Forms.Label lblModBusPort;
        private System.Windows.Forms.TextBox txtModBusPort;
        private System.Windows.Forms.Label lblModBusDeviceId;
        private System.Windows.Forms.TextBox txtModBusDeviceId;
        private System.Windows.Forms.Label lblModBusDelay;
        private System.Windows.Forms.TextBox txtModBusDelay;
        private System.Windows.Forms.Label lblModBusTimeout;
        private System.Windows.Forms.TextBox txtModBusTimeout;
        private System.Windows.Forms.CheckBox chkModBusTCP;
        private System.Windows.Forms.CheckBox chkModBusRejection;
        private System.Windows.Forms.GroupBox grpCameraInfo;
        private System.Windows.Forms.Label lblCameraName;
        private System.Windows.Forms.TextBox txtCameraName;
        private System.Windows.Forms.Label lblCameraSerial;
        private System.Windows.Forms.TextBox txtCameraSerial;
        private System.Windows.Forms.Label lblCameraIP;
        private System.Windows.Forms.TextBox txtCameraIP;
        private System.Windows.Forms.Label lblCameraExposure;
        private System.Windows.Forms.TextBox txtCameraExposure;
        private System.Windows.Forms.Label lblCameraGain;
        private System.Windows.Forms.TextBox txtCameraGain;
        private System.Windows.Forms.GroupBox grpShifts;
        private System.Windows.Forms.DataGridView dgvShifts;
        private System.Windows.Forms.DataGridViewTextBoxColumn colShiftName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colShiftStart;
        private System.Windows.Forms.DataGridViewTextBoxColumn colShiftEnd;
        private System.Windows.Forms.GroupBox grpS3;
        private System.Windows.Forms.Label lblBucketName;
        private System.Windows.Forms.TextBox txtBucketName;
        private System.Windows.Forms.Label lblAWSRegion;
        private System.Windows.Forms.TextBox txtAWSRegion;
        private System.Windows.Forms.Label lblAccessKey;
        private System.Windows.Forms.TextBox txtAccessKey;
        private System.Windows.Forms.Label lblAccessSecret;
        private System.Windows.Forms.TextBox txtAccessSecret;
        private System.Windows.Forms.CheckBox chkUseS3;
        private System.Windows.Forms.Button btnSaveHardware;
        private System.Windows.Forms.Label lblWeightsPath;
        private System.Windows.Forms.Button btnBrowseWeights;
        private System.Windows.Forms.GroupBox grpDefault;
        private System.Windows.Forms.Label lblDefaultProduct;
        private System.Windows.Forms.TextBox txtDefaultProduct;
        private System.Windows.Forms.Label lblDefaultMin;
        private System.Windows.Forms.TextBox txtDefaultMin;
        private System.Windows.Forms.Label lblDefaultMax;
        private System.Windows.Forms.TextBox txtDefaultMax;
        private System.Windows.Forms.GroupBox grpWeightList;
        private System.Windows.Forms.DataGridView dgvWeights;
        private System.Windows.Forms.DataGridViewTextBoxColumn colProduct;
        private System.Windows.Forms.DataGridViewTextBoxColumn colProductClass;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMinWeight;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMaxWeight;
        private System.Windows.Forms.Button btnAddProduct;
        private System.Windows.Forms.Button btnEditProduct;
        private System.Windows.Forms.Button btnDeleteProduct;
        private System.Windows.Forms.Button btnSaveProduct;
        private System.Windows.Forms.GroupBox grpCamera;
        private System.Windows.Forms.Label lblCameraProduct;
        private System.Windows.Forms.ComboBox cmbCameraProduct;
        private System.Windows.Forms.PictureBox picCamera;
        private System.Windows.Forms.Button btnStartCamera;
        private System.Windows.Forms.CheckBox chkHardwareTrigger;
        private System.Windows.Forms.Label lblCameraDetails;
        private System.Windows.Forms.Button btnCameraSettings;
        private System.Windows.Forms.Button btnGenerateEmbedding;
        private System.Windows.Forms.TabControl tabCameraSteps;
        private System.Windows.Forms.TabPage tabStepCapture;
        private System.Windows.Forms.TabPage tabStepEmbed;
        private System.Windows.Forms.Label lblStep2Instructions;
        // Step 2 (Generate Embedding tab) — product picker, gallery, action strip
        private System.Windows.Forms.Panel           pnlEmbedTop;
        private System.Windows.Forms.Label           lblEmbedProduct;
        private System.Windows.Forms.ComboBox        cmbEmbedProduct;
        private System.Windows.Forms.CheckBox        chkEmbedSelectAll;
        private System.Windows.Forms.Button          btnEmbedDeleteSelected;
        private System.Windows.Forms.FlowLayoutPanel flpEmbedImages;
        private System.Windows.Forms.Panel           pnlEmbedBottom;
        private System.Windows.Forms.Label lblRawCamera;
        private System.Windows.Forms.Label lblCroppedCamera;
        private System.Windows.Forms.PictureBox picCroppedCamera;
        private System.Windows.Forms.Label lblCapturedImagesHeader;
        private System.Windows.Forms.DataGridView dgvCapturedImages;
        private System.Windows.Forms.DataGridViewCheckBoxColumn colCapSelect;
        private System.Windows.Forms.DataGridViewTextBoxColumn  colCapSrNo;
        private System.Windows.Forms.Button   btnDeleteCapturedSelected;
        private System.Windows.Forms.CheckBox chkCapturedSelectAll;
        // Custom title bar controls.
        private System.Windows.Forms.Panel  pnlTitleBar;
        private System.Windows.Forms.Label  lblAppTitle;
        private System.Windows.Forms.Button btnTitleLogout;
        private System.Windows.Forms.Button btnTitleClose;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCapImageName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCapRawPath;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCapCroppedPath;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCapDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCapTime;
    }
}
