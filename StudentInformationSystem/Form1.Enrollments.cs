using System;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Windows.Forms;
using MaterialSkin.Controls;

namespace StudentInformationSystem
{
    // Enrollment tab 
    public partial class Form1
    {
        private int selectedEnrollmentId = 0;

        private void InitEnrollment()
        {
            cmbStudent.Hint = "Select Student";
            cmbCourse.Hint = "Select Course";
            btnEnroll.Click += btnEnroll_Click;
            btnUnenroll.Click += btnUnenroll_Click;
            txtEnrollSearch.TextChanged += (s, e) => LoadEnrollments();
            gridEnrollments.CellClick += gridEnrollments_CellClick;

            // Refresh the lists every time this tab is opened,
           
            var tabs = Controls.OfType<MaterialTabControl>().FirstOrDefault();
            if (tabs != null)
            {
                tabs.SelectedIndexChanged += (s, e) =>
                {
                    if (tabs.SelectedTab != null && tabs.SelectedTab.Text == "Enrollment")
                    {
                        LoadEnrollmentLists();
                        LoadEnrollments();
                    }
                };
            }
        }

        // Fills a combo box from a query and keeps the current selection if possible
        private void FillCombo(MaterialComboBox cmb, string sql, string displayMember, string valueMember)
        {
            object previous = cmb.SelectedValue;

            DataTable table = DbHelper.GetTable(sql);
            cmb.DisplayMember = displayMember;
            cmb.ValueMember = valueMember;
            cmb.DataSource = table;

            if (previous != null)
                cmb.SelectedValue = previous;
            else
                cmb.SelectedIndex = -1;   
        }

        private void LoadEnrollmentLists()
        {
            try
            {
                FillCombo(cmbStudent,
                    @"SELECT StudentID, StudentNumber + ' - ' + FirstName + ' ' + LastName AS DisplayName
                      FROM Students ORDER BY StudentNumber",
                    "DisplayName", "StudentID");

                FillCombo(cmbCourse,
                    @"SELECT CourseID, CourseCode + ' - ' + CourseName AS DisplayName
                      FROM Courses ORDER BY CourseCode",
                    "DisplayName", "CourseID");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load lists: " + ex.Message);
            }
        }

        private void LoadEnrollments()
        {
            try
            {
                DataTable table = DbHelper.GetTable(
                    @"SELECT e.EnrollmentID, s.StudentNumber,
                             s.FirstName + ' ' + s.LastName AS StudentName,
                             c.CourseCode, c.CourseName, e.EnrollmentDate
                      FROM Enrollments e
                      JOIN Students s ON s.StudentID = e.StudentID
                      JOIN Courses  c ON c.CourseID  = e.CourseID
                      WHERE s.StudentNumber LIKE @s OR s.FirstName LIKE @s OR s.LastName LIKE @s
                         OR c.CourseCode LIKE @s OR c.CourseName LIKE @s
                      ORDER BY s.StudentNumber, c.CourseCode",
                    new SqlParameter("@s", "%" + txtEnrollSearch.Text.Trim() + "%"));

                gridEnrollments.DataSource = table;
                gridEnrollments.Columns["EnrollmentID"].Visible = false;
                gridEnrollments.Columns["StudentNumber"].HeaderText = "Number";
                gridEnrollments.Columns["StudentName"].HeaderText = "Student";
                gridEnrollments.Columns["CourseCode"].HeaderText = "Code";
                gridEnrollments.Columns["CourseName"].HeaderText = "Course";
                gridEnrollments.Columns["EnrollmentDate"].HeaderText = "Date";
                gridEnrollments.Columns["EnrollmentDate"].DefaultCellStyle.Format = "dd.MM.yyyy";
                selectedEnrollmentId = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load enrollments: " + ex.Message);
            }
        }

        private void gridEnrollments_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            selectedEnrollmentId = Convert.ToInt32(gridEnrollments.Rows[e.RowIndex].Cells["EnrollmentID"].Value);
        }

        private void btnEnroll_Click(object sender, EventArgs e)
        {
            if (cmbStudent.SelectedValue == null || cmbCourse.SelectedValue == null)
            {
                MessageBox.Show("Please select both a student and a course.");
                return;
            }
            try
            {
                DbHelper.Execute(
                    "INSERT INTO Enrollments (StudentID, CourseID) VALUES (@st, @co)",
                    new SqlParameter("@st", Convert.ToInt32(cmbStudent.SelectedValue)),
                    new SqlParameter("@co", Convert.ToInt32(cmbCourse.SelectedValue)));
                MessageBox.Show("Student enrolled successfully.");
                LoadEnrollments();
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                MessageBox.Show("This student is already enrolled in this course.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnUnenroll_Click(object sender, EventArgs e)
        {
            if (selectedEnrollmentId == 0)
            {
                MessageBox.Show("Please select an enrollment from the list first.");
                return;
            }
            var result = MessageBox.Show(
                "Remove this enrollment? The student and the course will not be deleted.",
                "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (result != DialogResult.Yes) return;

            try
            {
                DbHelper.Execute("DELETE FROM Enrollments WHERE EnrollmentID=@id",
                                 new SqlParameter("@id", selectedEnrollmentId));
                MessageBox.Show("Enrollment removed.");
                LoadEnrollments();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
    }
}