using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Diagnostics;
using System.Text.Json;
using System.IO;

namespace AICMS_GUI
{
    public partial class AdminDashboard : Form
    {
        private string adminId = "";
        private string adminName = "";
        public AdminDashboard()
        {
            InitializeComponent();

            cmbSearchBy.Items.AddRange(new object[]
            {
                "Case ID",
                "Student Name",
                "Student Number",
                "Faculty Name"
            });

            cmbSearchBy.SelectedIndex = 0;

        }

        public AdminDashboard(string userId, string name) : this()
        {
            adminId = userId;
            adminName = name;

            lblWelcome.Text = "Welcome, " + adminName + "!";

            this.Load += async (sender, e) => await LoadAdminCases();

            btnRefresh.Click += async (sender, e) => await LoadAdminCases();

            btnSearch.Click += btnSearch_Click;

            btnViewDetails.Click += btnViewDetails_Click;

            btnViewUsers.Click += btnViewUsers_Click;

            btnDeleteCase.Click += btnDeleteCase_Click;

            btnLogout.Click += (sender, e) => this.Close();
        }

        private void AdminDashboard_Load(object sender, EventArgs e)
        {


        }
        private async Task LoadAdminCases(string? field = null, string? value = null)
        {
            btnRefresh.Enabled = false;
            btnSearch.Enabled = false;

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

                //string request = JsonSerializer.Serialize(new
                //{
                //    action = "admin_cases",
                //    admin_id = adminId
                //});

                string request;

                if (field != null && value != null)
                {
                    request = JsonSerializer.Serialize(new
                    {
                        action = "admin_search_cases",
                        admin_id = adminId,
                        field = field,
                        value = value
                    });
                }
                else
                {
                    request = JsonSerializer.Serialize(new
                    {
                        action = "admin_cases",
                        admin_id = adminId
                    });
                }

                var outputTask = process.StandardOutput.ReadToEndAsync();
                var errorTask = process.StandardError.ReadToEndAsync();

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

                using JsonDocument result = JsonDocument.Parse(response);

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

                dvgCases.Rows.Clear();
                dvgCases.Columns.Clear();

                dvgCases.Columns.Add("Case ID", "Case ID");
                dvgCases.Columns.Add("Student ID", "Student ID");
                dvgCases.Columns.Add("Faculty ID", "Faculty ID");
                dvgCases.Columns.Add("Term", "Term");
                dvgCases.Columns.Add("Assignment", "Assignment");
                dvgCases.Columns.Add("Violation", "Violation");
                dvgCases.Columns.Add("Date", "Date");

                foreach (JsonElement record in result.RootElement
                    .GetProperty("cases").EnumerateArray())
                {
                    dvgCases.Rows.Add(
                        record[0].ToString(),
                        record[1].ToString(),
                        record[2].ToString(),
                        record[3].ToString(),
                        record[4].ToString(),
                        record[5].ToString(),
                        record[6].ToString()
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading cases: " + ex.Message);
            }
            finally
            {
                btnRefresh.Enabled = true;
                btnSearch.Enabled = true;
            }
        }

        private async void btnSearch_Click(object? sender, EventArgs e)
        {
            string value = txtSearchValue.Text.Trim();

            if (string.IsNullOrWhiteSpace(value))
            {
                MessageBox.Show("Please enter a search value.");
                return;
            }

            string field = cmbSearchBy.SelectedIndex switch
            {
                0 => "case_id",
                1 => "student_name",
                2 => "student_id",
                3 => "faculty_name",
                _ => "case_id"
            };

            await LoadAdminCases(field, value);
        }

        private void btnViewDetails_Click(object? sender, EventArgs e)
        {
            if (dvgCases.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a case to view.");
                return;
            }

            DataGridViewRow row = dvgCases.SelectedRows[0];

            if (int.TryParse(
                row.Cells["Case ID"].Value?.ToString(),
                out int caseId))
            {
                using CreateCaseForm detailsForm =
                    new CreateCaseForm(caseId, true, adminId);

                detailsForm.ShowDialog();
            }
            else
            {
                MessageBox.Show("Invalid Case ID.");
            }
        }

        private async void btnDeleteCase_Click(object? sender, EventArgs e)
        {
            if (dvgCases.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a case to delete.");
                return;
            }

            DataGridViewRow row = dvgCases.SelectedRows[0];

            if (!int.TryParse(
                row.Cells["Case ID"].Value?.ToString(),
                out int caseId))
            {
                MessageBox.Show("Invalid Case ID.");
                return;
            }

            DialogResult confirmation = MessageBox.Show(
                $"Are you sure you want to delete Case {caseId}?\n" +
                "This action cannot be undone.",
                "Confirm Deletion",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (confirmation != DialogResult.Yes)
            {
                return;
            }

            btnDeleteCase.Enabled = false;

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
                    action = "admin_delete_case",
                    admin_id = adminId,
                    case_id = caseId
                });

                var outputTask = process.StandardOutput.ReadToEndAsync();
                var errorTask = process.StandardError.ReadToEndAsync();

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

                using JsonDocument result = JsonDocument.Parse(response);

                bool success = result.RootElement
                    .GetProperty("success").GetBoolean();

                string? message = result.RootElement
                    .GetProperty("message").GetString();

                MessageBox.Show(message);

                if (success)
                {
                    await LoadAdminCases();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error deleting case: " + ex.Message);
            }
            finally
            {
                btnDeleteCase.Enabled = true;
            }
        }

        private void btnViewUsers_Click(object? sender, EventArgs e)
        {
            using AdminUsersForm usersForm =
                new AdminUsersForm(adminId);

            usersForm.ShowDialog();
        }
    }
}
