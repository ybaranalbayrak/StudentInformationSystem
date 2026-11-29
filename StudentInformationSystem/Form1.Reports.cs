using System;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using MaterialSkin.Controls;

namespace StudentInformationSystem
{
    
    public partial class Form1
    {
        private const string RepAllStudents = "Student List";
        private const string RepStudentCourses = "Courses of a Student";
        private const string RepCourseRoster = "Students in a Course";

        private void InitReports()
        {
            cmbReportType.Hint = "Select Report";
            cmbReportItem.Hint = "Select Student or Course";
            btnExportReport.Text = "Export CSV";
            btnExportReport.Visible = true;

            lblReportInfo.Text = "No report shown yet";
            lblReportInfo.BringToFront();
            lblReportInfo.UseAccent = true;

            cmbReportType.Items.Clear();
            cmbReportType.Items.AddRange(new object[]
                { RepAllStudents, RepStudentCourses, RepCourseRoster });
            cmbReportType.SelectedIndex = -1;
            cmbReportItem.Enabled = false;

            cmbReportType.SelectedIndexChanged += (s, e) => ReportTypeChanged();
            btnShowReport.Click += btnShowReport_Click;
            btnExportReport.Click += btnExportReport_Click;

            // Refresh the student/course choices every time the Reports tab is opened
            var tabs = Controls.OfType<MaterialTabControl>().FirstOrDefault();
            if (tabs != null)
            {
                tabs.SelectedIndexChanged += (s, e) =>
                {
                    if (tabs.SelectedTab != null && tabs.SelectedTab.Text == "Reports")
                        LoadReportItems();
                };
            }
        }

        // Called when the report type changes: resets and refills the second list
        private void ReportTypeChanged()
        {
            cmbReportItem.DataSource = null;   
            LoadReportItems();
        }

        private void LoadReportItems()
        {
            string type = cmbReportType.SelectedItem as string;
            try
            {
                if (type == RepStudentCourses)
                {
                    cmbReportItem.Enabled = true;
                    cmbReportItem.Hint = "Select Student";
                    FillCombo(cmbReportItem,
                        @"SELECT StudentID, StudentNumber + ' - ' + FirstName + ' ' + LastName AS DisplayName
                          FROM Students ORDER BY StudentNumber",
                        "DisplayName", "StudentID");
                }
                else if (type == RepCourseRoster)
                {
                    cmbReportItem.Enabled = true;
                    cmbReportItem.Hint = "Select Course";
                    FillCombo(cmbReportItem,
                        @"SELECT CourseID, CourseCode + ' - ' + CourseName AS DisplayName
                          FROM Courses ORDER BY CourseCode",
                        "DisplayName", "CourseID");
                }
                else
                {
                    cmbReportItem.DataSource = null;
                    cmbReportItem.Enabled = false;
                    cmbReportItem.Hint = "Select Student or Course";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load the list: " + ex.Message);
            }
        }

        private void btnShowReport_Click(object sender, EventArgs e)
        {
            string type = cmbReportType.SelectedItem as string;
            if (type == null)
            {
                MessageBox.Show("Please select a report type.");
                return;
            }

            try
            {
                DataTable table;

                switch (type)
                {
                    case RepAllStudents:
                        table = DbHelper.GetTable(
                            @"SELECT StudentNumber AS [Number], FirstName AS [First Name],
                                     LastName AS [Last Name], Department, Phone, Email,
                                     RegistrationDate AS [Registered]
                              FROM Students
                              ORDER BY StudentNumber");
                        break;

                    case RepStudentCourses:
                        if (cmbReportItem.SelectedValue == null)
                        {
                            MessageBox.Show("Please select a student.");
                            return;
                        }
                        table = DbHelper.GetTable(
                            @"SELECT c.CourseCode AS [Code], c.CourseName AS [Course],
                                     c.Credits, c.Semester, e.EnrollmentDate AS [Enrolled]
                              FROM Enrollments e
                              JOIN Courses c ON c.CourseID = e.CourseID
                              WHERE e.StudentID = @id
                              ORDER BY c.CourseCode",
                            new SqlParameter("@id", Convert.ToInt32(cmbReportItem.SelectedValue)));
                        break;

                    default: // RepCourseRoster
                        if (cmbReportItem.SelectedValue == null)
                        {
                            MessageBox.Show("Please select a course.");
                            return;
                        }
                        table = DbHelper.GetTable(
                            @"SELECT s.StudentNumber AS [Number], s.FirstName AS [First Name],
                                     s.LastName AS [Last Name], s.Department,
                                     e.EnrollmentDate AS [Enrolled]
                              FROM Enrollments e
                              JOIN Students s ON s.StudentID = e.StudentID
                              WHERE e.CourseID = @id
                              ORDER BY s.StudentNumber",
                            new SqlParameter("@id", Convert.ToInt32(cmbReportItem.SelectedValue)));
                        break;
                }

                gridReport.DataSource = table;

                // Show dates as dd.MM.yyyy
                foreach (DataGridViewColumn col in gridReport.Columns)
                    if (col.ValueType == typeof(DateTime))
                        col.DefaultCellStyle.Format = "dd.MM.yyyy";

                string info = table.Rows.Count + " record(s)";

                if (type == RepStudentCourses)
                {
                    int totalCredits = 0;
                    foreach (DataRow row in table.Rows)
                        totalCredits += Convert.ToInt32(row["Credits"]);

                    info += Environment.NewLine + "Total credits: " + totalCredits;
                }

                lblReportInfo.Text = info;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not create the report: " + ex.Message);
            }
        }

        // ---------- CSV export ----------
        private void btnExportReport_Click(object sender, EventArgs e)
        {
            var table = gridReport.DataSource as DataTable;
            if (table == null || table.Rows.Count == 0)
            {
                MessageBox.Show("There is no report to export. Show a report first.");
                return;
            }

            using (var dlg = new SaveFileDialog())
            {
                dlg.Filter = "CSV file (*.csv)|*.csv";
                dlg.FileName = "report.csv";
                if (dlg.ShowDialog() != DialogResult.OK) return;

                try
                {
                    var sb = new StringBuilder();

                    // Header line
                    sb.AppendLine(string.Join(";",
                        table.Columns.Cast<DataColumn>().Select(c => CsvValue(c.ColumnName))));

                    // Data lines
                    foreach (DataRow row in table.Rows)
                    {
                        sb.AppendLine(string.Join(";", row.ItemArray.Select(v =>
                            CsvValue(v is DateTime d ? d.ToString("dd.MM.yyyy") : Convert.ToString(v)))));
                    }

                    // The "courses of a student" report also gets a total credits line
                    if (table.Columns.Contains("Credits"))
                    {
                        int total = 0;
                        foreach (DataRow row in table.Rows)
                            total += Convert.ToInt32(row["Credits"]);

                        var cells = new string[table.Columns.Count];
                        for (int i = 0; i < cells.Length; i++) cells[i] = "";
                        cells[0] = "Total credits";
                        cells[table.Columns["Credits"].Ordinal] = total.ToString();
                        sb.AppendLine(string.Join(";", cells));
                    }

                    // UTF-8 with BOM so Excel shows Turkish characters correctly
                    File.WriteAllText(dlg.FileName, sb.ToString(), new UTF8Encoding(true));
                    MessageBox.Show("Report exported successfully.");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Could not save the file: " + ex.Message);
                }
            }
        }

        private static string CsvValue(string v)
        {
            v = v ?? "";
            if (v.Contains(";") || v.Contains("\"") || v.Contains("\n"))
                v = "\"" + v.Replace("\"", "\"\"") + "\"";
            return v;
        }
    }
}