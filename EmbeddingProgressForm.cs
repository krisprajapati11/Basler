using System;
using System.Diagnostics;
using System.IO;
using System.Windows.Forms;
using ConfigEditor.Common;

namespace ConfigEditor
{
    /// <summary>
    /// Modal dialog driving the make_embedding workflow.
    ///
    /// On open:
    ///   1. Kicks off the embedding .bat as a background process.
    ///   2. Polls the status file every ~500ms to surface STEP / STATUS /
    ///      MESSAGE values written by the script.
    ///   3. Updates the progress bar based on the parsed step number.
    ///   4. When STATUS reaches a terminal success marker (or the bat exits
    ///      cleanly), shows a success message and chains the Run .bat.
    ///   5. On failure, shows the error and stops polling.
    ///
    /// Status file format (one key=value per line):
    ///   STATUS=RUNNING
    ///   STARTED_AT=2026-05-20 15:29:43
    ///   STEP=Step 3 - Running Embedding Container
    ///   MESSAGE=Running embedding generation container...
    /// </summary>
    public partial class EmbeddingProgressForm : Form
    {
        // The pipeline is documented as 5 steps end-to-end.
        private const int TotalSteps = 5;

        private readonly string _embedBatPath;
        private readonly string _runBatPath;
        private readonly string _statusFilePath;
        private readonly string _tracksureRunBatPath;

        private Process? _embedProcess;
        private System.Windows.Forms.Timer? _pollTimer;
        private bool _finished;

        public EmbeddingProgressForm(
            string embedBatPath,
            string runBatPath,
            string statusFilePath,
            string tracksureRunBatPath)
        {
            InitializeComponent();
            _embedBatPath        = embedBatPath;
            _runBatPath          = runBatPath;
            _statusFilePath      = statusFilePath      ?? string.Empty;
            _tracksureRunBatPath = tracksureRunBatPath ?? string.Empty;

            // Bar starts pre-filled at Step 1 so the user immediately sees
            // visible progress (an empty bar at launch looked like nothing
            // was happening). Polling will raise it to step 2..5 as the
            // status file reports each milestone.
            lblStatus.Text  = "Starting…";
            lblStep.Text    = "Step 1 of " + TotalSteps;
            lblMessage.Text = "";
            progressBar.Minimum = 0;
            progressBar.Maximum = TotalSteps;
            progressBar.Value   = 1;
            btnClose.Text       = "Cancel";

            // Brand palette: dark backdrop + white text, plus button styling.
            Theme.ApplyDarkBackgroundRecursive(this);
            Theme.ApplyToAllButtons(this);
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            StartWorkflow();
        }

        private void StartWorkflow()
        {
            // Clear any stale status file so we don't read yesterday's run.
            try
            {
                if (File.Exists(_statusFilePath))
                    File.Delete(_statusFilePath);
            }
            catch { /* not fatal — bat will overwrite */ }

            // Launch the embedding bat.
            try
            {
                var psi = new ProcessStartInfo
                {
                    FileName         = _embedBatPath,
                    WorkingDirectory = Path.GetDirectoryName(_embedBatPath) ?? string.Empty,
                    UseShellExecute  = true,
                };
                _embedProcess = Process.Start(psi);
            }
            catch (Exception ex)
            {
                Fail("Could not launch embedding bat:\n" + ex.Message);
                return;
            }

            // Poll the status file. WinForms Timer fires on the UI thread, so
            // we can update controls directly from the Tick handler.
            _pollTimer = new System.Windows.Forms.Timer { Interval = 500 };
            _pollTimer.Tick += PollTimer_Tick;
            _pollTimer.Start();
        }

        private void PollTimer_Tick(object? sender, EventArgs e)
        {
            if (_finished) return;

            // 1. Read status snapshot (best-effort — file may not exist yet,
            //    or may be in the middle of a write).
            var snap = TryReadStatus();
            if (snap != null)
            {
                lblStatus.Text  = "Status: " + (string.IsNullOrEmpty(snap.Status) ? "—" : snap.Status);
                lblMessage.Text = snap.Message ?? "";

                // Primary completion signal: STEP=Complete (case-insensitive,
                // also matches "Completed" and "Complete - All done"). This is
                // what the bat writes when the whole pipeline finishes.
                if (IsStepComplete(snap.StepLine))
                {
                    Succeed();
                    return;
                }

                int step = ExtractStepNumber(snap.StepLine);
                if (step > 0)
                {
                    lblStep.Text = $"Step {step} of {TotalSteps}" +
                                   (string.IsNullOrEmpty(snap.StepLine) ? "" : "  —  " + snap.StepLine);
                    int clamped = Math.Min(step, TotalSteps);
                    if (clamped > progressBar.Value)
                        progressBar.Value = clamped;
                }

                // Safety net: also accept terminal STATUS markers in case the
                // bat writes COMPLETED/SUCCESS/etc. instead of STEP=Complete.
                if (IsTerminalSuccess(snap.Status))
                {
                    Succeed();
                    return;
                }
                if (IsTerminalFailure(snap.Status))
                {
                    Fail("Embedding generation reported: " + snap.Status +
                         (string.IsNullOrEmpty(snap.Message) ? "" : "\n" + snap.Message));
                    return;
                }
            }

            // 2. Process exit acts as a backup completion signal — some bats
            //    don't write a final STATUS line. Treat exit code 0 as success.
            if (_embedProcess != null && _embedProcess.HasExited)
            {
                if (_embedProcess.ExitCode == 0)
                    Succeed();
                else
                    Fail($"Embedding bat exited with code {_embedProcess.ExitCode}.");
            }
        }

        // ---- Terminal handlers ----

        private void Succeed()
        {
            if (_finished) return;
            _finished = true;
            StopPolling();

            progressBar.Value = TotalSteps;
            lblStatus.Text    = "Status: COMPLETED";
            lblStep.Text      = $"Step {TotalSteps} of {TotalSteps}";
            lblMessage.Text   = "Embedding Generated successfully.";
            btnClose.Text     = "Close";

            // Deploy the latest run.bat to the production Tracksure folder.
            // Replaces any existing run.bat at that destination so the next
            // Tracksure launch picks up the refreshed script.
            DeployTracksureRunBat();

            // Chain the configured Run .bat. Wrapped in try so a missing
            // run.bat doesn't tarnish the success message.
            if (!string.IsNullOrWhiteSpace(_runBatPath) && File.Exists(_runBatPath))
            {
                try
                {
                    var psi = new ProcessStartInfo
                    {
                        FileName         = _runBatPath,
                        WorkingDirectory = Path.GetDirectoryName(_runBatPath) ?? string.Empty,
                        UseShellExecute  = true,
                    };
                    Process.Start(psi);
                    lblMessage.Text += "\nRun script launched.";
                }
                catch (Exception ex)
                {
                    lblMessage.Text += "\nRun script failed to launch: " + ex.Message;
                }
            }

            MessageBox.Show(this, "Embedding Generated successfully.",
                "Done", MessageBoxButtons.OK, MessageBoxIcon.Information);

            // Once the user dismisses the success popup, there's nothing more
            // to do here — auto-close the progress dialog instead of making
            // them click Close a second time.
            DialogResult = DialogResult.OK;
            Close();
        }

        private void Fail(string reason)
        {
            if (_finished) return;
            _finished = true;
            StopPolling();

            lblStatus.Text  = "Status: FAILED";
            lblMessage.Text = reason;
            btnClose.Text   = "Close";

            MessageBox.Show(this, reason, "Embedding failed",
                MessageBoxButtons.OK, MessageBoxIcon.Error);

            // Dismiss the progress dialog too — keeping it open after a
            // terminal failure just clutters the screen.
            DialogResult = DialogResult.Abort;
            Close();
        }

        /// <summary>
        /// Copy the Run-Path run.bat into the configured Tracksure folder.
        ///
        /// Source      : <c>_runBatPath</c> (file picked in Camera Settings → Run Path)
        /// Destination : <c>_tracksureRunBatPath</c> (FOLDER picked in Camera Settings)
        ///               + literal filename "run.bat"
        ///
        /// Behaviour:
        ///   * Operator hasn't configured a destination folder  -> deploy skipped.
        ///   * Source run.bat missing                            -> deploy skipped.
        ///   * Destination folder missing                        -> created.
        ///   * Destination run.bat absent                        -> copied in.
        ///   * Destination run.bat already there                 -> deleted, then copied.
        ///
        /// Failures surface in the progress dialog's status message but never
        /// block the success path -- the embedding itself already succeeded.
        /// </summary>
        private void DeployTracksureRunBat()
        {
            if (string.IsNullOrWhiteSpace(_tracksureRunBatPath))
                return; // Operator hasn't configured a deployment destination.

            if (string.IsNullOrWhiteSpace(_runBatPath) || !File.Exists(_runBatPath))
            {
                lblMessage.Text += "\nDeploy skipped: source run.bat missing.";
                return;
            }

            try
            {
                // Accept either a folder or (legacy) a full file path -- if the
                // configured value is an existing .bat file, fall back to its
                // parent directory so old settings keep working.
                string destFolder = _tracksureRunBatPath;
                if (File.Exists(destFolder))
                    destFolder = Path.GetDirectoryName(destFolder) ?? destFolder;

                // Create the destination folder if it doesn't exist yet.
                if (!Directory.Exists(destFolder))
                    Directory.CreateDirectory(destFolder);

                // Destination filename is always literally "run.bat" -- that's
                // what the production Tracksure app expects to load.
                string destFile = Path.Combine(destFolder, "run.bat");

                if (File.Exists(destFile))
                {
                    // Existing run.bat at destination -> delete then copy.
                    File.Delete(destFile);
                    File.Copy(_runBatPath, destFile, overwrite: false);
                    lblMessage.Text += $"\nReplaced run.bat → {destFile}";
                }
                else
                {
                    // No file at destination -> just copy.
                    File.Copy(_runBatPath, destFile, overwrite: false);
                    lblMessage.Text += $"\nDeployed run.bat → {destFile}";
                }
            }
            catch (Exception ex)
            {
                lblMessage.Text += "\nDeploy failed: " + ex.Message;
            }
        }

        private void StopPolling()
        {
            if (_pollTimer != null)
            {
                _pollTimer.Stop();
                _pollTimer.Dispose();
                _pollTimer = null;
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            // If still running, the user is asking to cancel. We don't kill
            // the bat (it may have started external work that shouldn't be
            // half-aborted), but we do stop polling and close the dialog.
            StopPolling();
            Close();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            StopPolling();
            base.OnFormClosed(e);
        }

        // ---- Status file parsing ----

        private sealed class StatusSnapshot
        {
            public string Status   { get; set; } = "";
            public string StepLine { get; set; } = "";  // raw "Step 3 - Running Embedding Container"
            public string Message  { get; set; } = "";
        }

        /// <summary>Reads the status file with retries swallowed. Returns null if not readable yet.</summary>
        private StatusSnapshot? TryReadStatus()
        {
            try
            {
                if (!File.Exists(_statusFilePath)) return null;

                // Open with FileShare.ReadWrite so we don't lock out the bat
                // mid-write. Lines we can't parse are just ignored.
                using var fs = new FileStream(_statusFilePath, FileMode.Open,
                    FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
                using var sr = new StreamReader(fs);
                string content = sr.ReadToEnd();
                if (string.IsNullOrWhiteSpace(content)) return null;

                var snap = new StatusSnapshot();
                foreach (string raw in content.Split(new[] { '\n', '\r' },
                                                     StringSplitOptions.RemoveEmptyEntries))
                {
                    int eq = raw.IndexOf('=');
                    if (eq <= 0) continue;
                    string key   = raw.Substring(0, eq).Trim();
                    string value = raw.Substring(eq + 1).Trim();
                    if (key.Equals("STATUS",  StringComparison.OrdinalIgnoreCase)) snap.Status   = value;
                    else if (key.Equals("STEP",    StringComparison.OrdinalIgnoreCase)) snap.StepLine = value;
                    else if (key.Equals("MESSAGE", StringComparison.OrdinalIgnoreCase)) snap.Message  = value;
                }
                return snap;
            }
            catch
            {
                return null; // transient — try again on the next tick
            }
        }

        /// <summary>Parses N out of "Step N - …". Returns 0 when no number found.</summary>
        private static int ExtractStepNumber(string stepLine)
        {
            if (string.IsNullOrWhiteSpace(stepLine)) return 0;
            // Find the first run of digits in the line.
            int start = -1;
            for (int i = 0; i < stepLine.Length; i++)
            {
                if (char.IsDigit(stepLine[i])) { start = i; break; }
            }
            if (start < 0) return 0;
            int end = start;
            while (end < stepLine.Length && char.IsDigit(stepLine[end])) end++;
            return int.TryParse(stepLine.AsSpan(start, end - start), out int n) ? n : 0;
        }

        /// <summary>
        /// True when the STEP value indicates the whole pipeline is finished —
        /// matches "Complete", "Completed", and any STEP=Complete… variant.
        /// We accept word-prefix rather than equality so messages like
        /// "Complete - all artefacts ready" still register as done.
        /// </summary>
        private static bool IsStepComplete(string stepLine)
        {
            if (string.IsNullOrWhiteSpace(stepLine)) return false;
            string trimmed = stepLine.Trim();
            return trimmed.StartsWith("Complete", StringComparison.OrdinalIgnoreCase);
        }

        private static bool IsTerminalSuccess(string status)
        {
            if (string.IsNullOrEmpty(status)) return false;
            return status.Equals("COMPLETED", StringComparison.OrdinalIgnoreCase)
                || status.Equals("SUCCESS",   StringComparison.OrdinalIgnoreCase)
                || status.Equals("DONE",      StringComparison.OrdinalIgnoreCase)
                || status.Equals("FINISHED",  StringComparison.OrdinalIgnoreCase);
        }

        private static bool IsTerminalFailure(string status)
        {
            if (string.IsNullOrEmpty(status)) return false;
            return status.Equals("FAILED",    StringComparison.OrdinalIgnoreCase)
                || status.Equals("ERROR",     StringComparison.OrdinalIgnoreCase)
                || status.Equals("FAILURE",   StringComparison.OrdinalIgnoreCase);
        }
    }
}
