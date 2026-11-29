using System;
using System.Diagnostics;
using System.IO;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AICMS_GUI
{
    public partial class FacultyDashboard : Form
    {
        private string facultyId;
        private string facultyName;

        public FacultyDashboard(string userId, string name)
        {
            InitializeComponent();

            facultyId = userId;
            facultyName = name;

            lblWelcome.Text = "Welcome, " + facultyName + "!";

            cmbSearchBy.Items.AddRange(new object[]
            {
                "Case ID",
                "Student Name",
                "Student Number",
                "Faculty Name"
            });

            cmbSearchBy.SelectedIndex = 0;

            btnSearch.Click += btnSearch_Click;

            btnLogout.Click += btnLogout_Click;
            btnRefresh.Click += btnRefresh_Click;
            btnCreateCase.Click += btnCreateCase_Click;
            btnViewDetails.Click += btnViewDetails_Click;
            btnUpdateCase.Click += btnUpdateCase_Click;
            btnDeleteCase.Click += btnDeleteCase_Click;

            Load += FacultyDashboard_Load;
        }

        private void btnCreateCase_Click(object sender, EventArgs e)
        {
            using CreateCaseForm form = new CreateCaseForm(facultyId, facultyName);
            form.ShowDialog();
        }

        private async Task LoadFacultyCases(string? field = null, string? value = null)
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

                if (!File.Exists(Path.Combine(backendPath, "bridge.py")))
                {
                    MessageBox.Show("bridge.py was not found.");
                    return;
                }

                using Process process = Process.Start(psi)!;

                //string request = JsonSerializer.Serialize(new
                //{
                //    action = "faculty_cases",
                //    faculty_id = facultyId
                //});
                string request;

                if (field != null && value != null)
                {
                    request = JsonSerializer.Serialize(new
                    {
                        action = "search_cases",
                        faculty_id = facultyId,
                        field = field,
                        value = value
                    });
                }
                else
                {
                    request = JsonSerializer.Serialize(new
                    {
                        action = "faculty_cases",
                        faculty_id = facultyId
                    });
                }

                await process.StandardInput.WriteLineAsync(request);
                process.StandardInput.Close();

                var outputTask = process.StandardOutput.ReadToEndAsync();
                var errorTask = process.StandardError.ReadToEndAsync();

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
                        record[5].ToString()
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

        private async void FacultyDashboard_Load(object sender, EventArgs e)
        {
            await LoadFacultyCases();
        }

        private async void btnRefresh_Click(object sender, EventArgs e)
        {
            await LoadFacultyCases();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void lblTitle_Click(object sender, EventArgs e)
        {
        }

        private void button2_Click(object sender, EventArgs e)
        {
        }


        private void btnViewDetails_Click(object? sender, EventArgs e)
        {
            if (dvgCases.SelectedRows.Count > 0)
            {
                DataGridViewRow row = dvgCases.SelectedRows[0];

                if(int.TryParse(row.Cells[0].Value.ToString(), out int caseId))
                {
                    using CreateCaseForm detailsForm = new CreateCaseForm(caseId, true, facultyId);

                    detailsForm.ShowDialog();
                }
                else
                {
                    MessageBox.Show("Invalid Case ID.");
                }
            }
            else
            {
                MessageBox.Show("Please select a case to view details.");
            }
        }

        private async void btnUpdateCase_Click(object? sender, EventArgs e)
        {
            if (dvgCases.SelectedRows.Count > 0)
            {
                DataGridViewRow row = dvgCases.SelectedRows[0];

                if (int.TryParse(row.Cells[0].Value?.ToString(), out int caseId))
                {
                    using CreateCaseForm updateForm =
                        new CreateCaseForm(caseId, false, facultyId);

                    //updateForm.ShowDialog();
                    if(updateForm.ShowDialog() == DialogResult.OK)
                    {
                        // Handle successful update
                        await LoadFacultyCases();
                    }
                }
                else
                {
                    MessageBox.Show("Invalid Case ID.");
                }
            }
            else
            {
                MessageBox.Show("Please select a case to update.");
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

            if (!int.TryParse(row.Cells[0].Value?.ToString(), out int caseId))
            {
                MessageBox.Show("Invalid Case ID.");
                return;
            }

            DialogResult confirmation = MessageBox.Show(
                "Are you sure you want to delete Case " + caseId +
                "?\nThis action cannot be undone.",
                "Confirm Deletion",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2
            );

            if (confirmation != DialogResult.Yes)
            {
                return;
            }

            await DeleteCase(caseId);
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

            await LoadFacultyCases(field, value);
        }

        private async Task DeleteCase(int caseId)
        {
            string request = JsonSerializer.Serialize(new
            {
                action = "delete_case",
                case_id = caseId,
                faculty_id = facultyId
            });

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

                string message = result.RootElement
                    .GetProperty("message").GetString() ?? "";

                MessageBox.Show(message);

                if (success)
                {
                    await LoadFacultyCases();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
            finally
            {
                btnDeleteCase.Enabled = true;
            }
        }
    }
}