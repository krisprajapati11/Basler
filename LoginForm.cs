using System;
using System.Windows.Forms;
using ConfigEditor.Common;
using ConfigEditor.Services;

namespace ConfigEditor
{
    /// <summary>
    /// Sign-in dialog shown before the main config window. Validates the
    /// entered username/password against the values in App.config (keys
    /// <c>AdminUsername</c> / <c>AdminPassword</c>), exposed via
    /// <see cref="AppConfigService"/>.
    ///
    /// Returns <see cref="DialogResult.OK"/> on a successful login so the
    /// caller (Program.Main) can proceed to open <see cref="ConfigEditorForm"/>.
    /// Returns <see cref="DialogResult.Cancel"/> if the user closes/cancels
    /// without authenticating.
    /// </summary>
    public partial class LoginForm : Form
    {
        private readonly AppConfigService _appConfig;

        public LoginForm() : this(new AppConfigService()) { }

        public LoginForm(AppConfigService appConfig)
        {
            InitializeComponent();
            _appConfig = appConfig ?? new AppConfigService();

            // Pre-focus the username for immediate keyboard entry.
            this.Shown += (_, __) => txtUsername.Focus();

            // Brand palette: dark backdrop + white labels everywhere, plus
            // primary-button styling for Sign In / Cancel.
            Theme.ApplyDarkBackgroundRecursive(this);
            Theme.ApplyToAllButtons(this);
        }

        private void btnSignIn_Click(object sender, EventArgs e)
        {
            string u = txtUsername.Text?.Trim() ?? string.Empty;
            string p = txtPassword.Text ?? string.Empty;

            if (string.IsNullOrEmpty(u) || string.IsNullOrEmpty(p))
            {
                ShowMessage("Please enter both username and password.");
                return;
            }

            // Hardcoded compare against App.config values. Username is compared
            // case-insensitively (operators sometimes shift-case "Tracksure
            // Admin"); password is case-sensitive.
            bool userOk = string.Equals(u, _appConfig.AdminUsername, StringComparison.OrdinalIgnoreCase);
            bool passOk = string.Equals(p, _appConfig.AdminPassword, StringComparison.Ordinal);

            if (userOk && passOk)
            {
                DialogResult = DialogResult.OK;
                Close();
                return;
            }

            ShowMessage("Invalid username or password. Please try again.");
            txtPassword.SelectAll();
            txtPassword.Focus();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void ShowMessage(string text)
            => MessageBox.Show(this, text, "Sign In", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }
}
