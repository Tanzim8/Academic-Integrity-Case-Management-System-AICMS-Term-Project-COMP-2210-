using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AICMS_GUI
{
    public class AdminUsersForm : Form
    {
        private readonly string adminId;

        private DataGridView dvgUsers = new DataGridView();
        private Button btnRefresh = new Button();
        private Button btnClose = new Button();

        public AdminUsersForm(string userId)
        {
            adminId = userId;

            InitializeInterface();

            this.Load += async (sender, e) =>
                await LoadUsers();

            btnRefresh.Click += async (sender, e) =>
                await LoadUsers();

            btnClose.Click += (sender, e) =>
                this.Close();
        }

        private void InitializeInterface()
        {
            this.Text = "AICMS - Registered Users";
            this.ClientSize = new Size(1050, 600);
            this.MinimumSize = new Size(850, 500);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Font = new Font("Segoe UI", 10);

            Label lblTitle = new Label();
            lblTitle.Text = "Registered Users";
            lblTitle.Font = new Font("Segoe UI", 22, FontStyle.Bold);
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(30, 20);

            Label lblDescription = new Label();
            lblDescription.Text = "All registered accounts in AICMS";
            lblDescription.AutoSize = true;
            lblDescription.Location = new Point(32, 75);

            btnRefresh.Text = "Refresh";
            btnRefresh.Location = new Point(900, 35);
            btnRefresh.Size = new Size(120, 35);
            btnRefresh.Anchor =
                AnchorStyles.Top | AnchorStyles.Right;

            dvgUsers.Location = new Point(30, 120);
            dvgUsers.Size = new Size(990, 400);
            dvgUsers.ReadOnly = true;
            dvgUsers.AllowUserToAddRows = false;
            dvgUsers.AllowUserToDeleteRows = false;
            dvgUsers.MultiSelect = false;
            dvgUsers.RowHeadersVisible = false;
            dvgUsers.BackgroundColor = Color.White;

            dvgUsers.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dvgUsers.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dvgUsers.Anchor =
                AnchorStyles.Top |
                AnchorStyles.Bottom |
                AnchorStyles.Left |
                AnchorStyles.Right;

            btnClose.Text = "Close";
            btnClose.Location = new Point(900, 540);
            btnClose.Size = new Size(120, 35);
            btnClose.Anchor =
                AnchorStyles.Bottom | AnchorStyles.Right;

            Controls.Add(lblTitle);
            Controls.Add(lblDescription);
            Controls.Add(btnRefresh);
            Controls.Add(dvgUsers);
            Controls.Add(btnClose);
        }

        private async Task LoadUsers()
        {
            btnRefresh.Enabled = false;

            try
            {
                string backendPath = Path.GetFullPath(
                    Path.Combine(
                        AppContext.BaseDirectory,
                        "..", "..", "..", "..", ".."
                    )
                );

                string pythonPath = Path.Combine(
                    Environment.GetFolderPath(
                        Environment.SpecialFolder.LocalApplicationData),
                    "Programs", "Python", "Python314", "python.exe"
                );

                if (!File.Exists(pythonPath))
                {
                    pythonPath = @"C:\Python314\python.exe";
                }

                ProcessStartInfo psi = new ProcessStartInfo();

                psi.FileName = pythonPath;
                psi.Arguments = "bridge.py";
                psi.WorkingDirectory = backendPath;

                psi.UseShellExecute = false;
                psi.RedirectStandardInput = true;
                psi.RedirectStandardOutput = true;
                psi.RedirectStandardError = true;
                psi.CreateNoWindow = true;

                using Process process = Process.Start(psi)!;

                string request = JsonSerializer.Serialize(new
                {
                    action = "admin_get_users",
                    admin_id = adminId
                });

                var outputTask =
                    process.StandardOutput.ReadToEndAsync();

                var errorTask =
                    process.StandardError.ReadToEndAsync();

                await process.StandardInput.WriteLineAsync(request);
                process.StandardInput.Close();

                await process.WaitForExitAsync();

                string response = await outputTask;
                string error = await errorTask;

                if (process.ExitCode != 0)
                {
                    MessageBox.Show("Python error: " + error);
                    return;
                }

                using JsonDocument result =
                    JsonDocument.Parse(response);

                bool success = result.RootElement
                    .GetProperty("success").GetBoolean();

                if (!success)
                {
                    MessageBox.Show(
                        result.RootElement
                            .GetProperty("message").GetString()
                    );
                    return;
                }

                dvgUsers.Rows.Clear();
                dvgUsers.Columns.Clear();

                dvgUsers.Columns.Add("User ID", "User ID");
                dvgUsers.Columns.Add("Name", "Name");
                dvgUsers.Columns.Add("Email", "Email");
                dvgUsers.Columns.Add("Department", "Department");
                dvgUsers.Columns.Add("Role", "Role");
                dvgUsers.Columns.Add("Username", "Username");

                foreach (JsonElement user in result.RootElement
                    .GetProperty("users").EnumerateArray())
                {
                    dvgUsers.Rows.Add(
                        user[0].ToString(),
                        user[1].ToString(),
                        user[2].ToString(),
                        user[3].ToString(),
                        user[4].ToString(),
                        user[5].ToString()
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error loading users: " + ex.Message
                );
            }
            finally
            {
                btnRefresh.Enabled = true;
            }
        }
    }
}