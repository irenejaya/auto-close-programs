using System;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace WorkspaceCleaner
{
    /// <summary>
    /// Workspace Cleaner - Closes all open application windows while preserving system processes
    /// </summary>
    public class WorkspaceCleanerForm : Form
    {
        private Button btnCloseAll;
        private Label lblStatus;
        private string currentProcessName;

        public WorkspaceCleanerForm()
        {
            // Store the current process name for self-exclusion
            currentProcessName = Process.GetCurrentProcess().ProcessName.ToLower();

            InitializeComponents();
        }

        private void InitializeComponents()
        {
            // Form Configuration
            this.Text = "Workspace Cleaner";
            this.Size = new Size(400, 200);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.WhiteSmoke;

            // Status Label
            lblStatus = new Label
            {
                Text = "Ready",
                Font = new Font("Segoe UI", 10F, FontStyle.Regular),
                ForeColor = Color.DarkSlateGray,
                AutoSize = false,
                Size = new Size(350, 30),
                Location = new Point(25, 30),
                TextAlign = ContentAlignment.MiddleCenter
            };

            // Close All Button
            btnCloseAll = new Button
            {
                Text = "Close All Programs",
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                Size = new Size(350, 70),
                Location = new Point(25, 70),
                BackColor = Color.Tomato,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnCloseAll.FlatAppearance.BorderSize = 0;
            btnCloseAll.Click += BtnCloseAll_Click;

            // Add controls to form
            this.Controls.Add(lblStatus);
            this.Controls.Add(btnCloseAll);
        }

        private void BtnCloseAll_Click(object sender, EventArgs e)
        {
            // Confirm action with user
            DialogResult result = MessageBox.Show(
                "This will close all open application windows.\n\nUnsaved work may be lost if applications don't prompt to save.\n\nContinue?",
                "Confirm Close All",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2
            );

            if (result != DialogResult.Yes)
            {
                lblStatus.Text = "Operation cancelled";
                lblStatus.ForeColor = Color.Gray;
                return;
            }

            // Disable button during operation
            btnCloseAll.Enabled = false;
            lblStatus.Text = "Closing applications...";
            lblStatus.ForeColor = Color.DarkOrange;
            Application.DoEvents(); // Update UI

            int closedCount = 0;

            try
            {
                // Get all running processes
                Process[] allProcesses = Process.GetProcesses();

                foreach (Process process in allProcesses)
                {
                    try
                    {
                        // FILTERING CRITERIA:
                        // 1. Must have a visible main window (MainWindowHandle != IntPtr.Zero)
                        // 2. Must NOT be this application itself
                        // 3. Must NOT be Windows Explorer (desktop/taskbar)

                        if (process.MainWindowHandle != IntPtr.Zero)
                        {
                            string processName = process.ProcessName.ToLower();

                            // Exclude self and critical Windows processes
                            if (processName != currentProcessName &&
                                processName != "explorer")
                            {
                                // Use CloseMainWindow for graceful shutdown
                                // This allows apps to prompt for save operations
                                bool closed = process.CloseMainWindow();

                                if (closed)
                                {
                                    closedCount++;

                                    // Give the process a moment to respond
                                    process.WaitForExit(500);
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        // Individual process errors are silently ignored
                        // (e.g., access denied for system processes)
                        Debug.WriteLine(string.Format("Could not close {0}: {1}", process.ProcessName, ex.Message));
                    }
                    finally
                    {
                        process.Dispose();
                    }
                }

                // Update status
                lblStatus.Text = string.Format("Closed {0} application(s)", closedCount);
                lblStatus.ForeColor = Color.Green;
            }
            catch (Exception ex)
            {
                lblStatus.Text = "Error occurred";
                lblStatus.ForeColor = Color.Red;
                MessageBox.Show(
                    string.Format("An error occurred: {0}", ex.Message),
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
            finally
            {
                // Re-enable button
                btnCloseAll.Enabled = true;
            }
        }

        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new WorkspaceCleanerForm());
        }
    }
}
