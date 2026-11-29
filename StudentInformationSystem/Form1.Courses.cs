using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace StudentInformationSystem
{
    // Courses tab
    public partial class Form1
    {
        private int selectedCourseId = 0;

        private void InitCourses()
        {
            btnCourseAdd.Click += btnCourseAdd_Click;
            btnCourseUpdate.Click += btnCourseUpdate_Click;
            btnCourseDelete.Click += btnCourseDelete_Click;
            btnCourseClear.Click += (s, e) => ClearCourseFields();
            txtCourseSearch.TextChanged += (s, e) => LoadCourses();
            gridCourses.CellClick += gridCourses_CellClick;
        }

        private void LoadCourses()
        {
            try
            {
                DataTable table = DbHelper.GetTable(
                    @"SELECT CourseID, CourseCode, CourseName, Credits, Semester
                      FROM Courses
                      WHERE CourseCode LIKE @s OR CourseName LIKE @s
                      ORDER BY CourseCode",
                    new SqlParameter("@s", "%" + txtCourseSearch.Text.Trim() + "%"));

                gridCourses.DataSource = table;
                gridCourses.Columns["CourseID"].Visible = false;
                gridCourses.Columns["CourseCode"].HeaderText = "Code";
                gridCourses.Columns["CourseName"].HeaderText = "Course Name";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load courses: " + ex.Message);
            }
        }

        private bool ValidateCourse(out int credits)
        {
            credits = 0;
            if (txtCourseCode.Text.Trim() == "" || txtCourseName.Text.Trim() == "")
            {
                MessageBox.Show("Course code and course name are required.");
                return false;
            }
            if (!int.TryParse(txtCredits.Text.Trim(), out credits) || credits <= 0)
            {
                MessageBox.Show("Credits must be a positive whole number.");
                return false;
            }
            return true;
        }

        private SqlParameter[] GetCourseParams(int credits)
        {
            return new[]
            {
                new SqlParameter("@id",   selectedCourseId),
                new SqlParameter("@code", txtCourseCode.Text.Trim()),
                new SqlParameter("@name", txtCourseName.Text.Trim()),
                new SqlParameter("@cr",   credits),
                new SqlParameter("@sem",  txtSemester.Text.Trim())
            };
        }

        private void ClearCourseFields()
        {
            selectedCourseId = 0;
            txtCourseCode.Text = "";
            txtCourseName.Text = "";
            txtCredits.Text = "";
            txtSemester.Text = "";
            gridCourses.ClearSelection();
        }

        private void gridCourses_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = gridCourses.Rows[e.RowIndex];

            selectedCourseId = Convert.ToInt32(row.Cells["CourseID"].Value);
            txtCourseCode.Text = row.Cells["CourseCode"].Value.ToString();
            txtCourseName.Text = row.Cells["CourseName"].Value.ToString();
            txtCredits.Text = row.Cells["Credits"].Value.ToString();
            txtSemester.Text = row.Cells["Semester"].Value.ToString();
        }

        private void btnCourseAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateCourse(out int credits)) return;
            try
            {
                DbHelper.Execute(
                    @"INSERT INTO Courses (CourseCode, CourseName, Credits, Semester)
                      VALUES (@code, @name, @cr, @sem)", GetCourseParams(credits));
                MessageBox.Show("Course added successfully.");
                ClearCourseFields();
                LoadCourses();
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                MessageBox.Show("A course with this code already exists.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnCourseUpdate_Click(object sender, EventArgs e)
        {
            if (selectedCourseId == 0)
            {
                MessageBox.Show("Please select a course from the list first.");
                return;
            }
            if (!ValidateCourse(out int credits)) return;
            try
            {
                DbHelper.Execute(
                    @"UPDATE Courses
                      SET CourseCode=@code, CourseName=@name, Credits=@cr, Semester=@sem
                      WHERE CourseID=@id", GetCourseParams(credits));
                MessageBox.Show("Course updated successfully.");
                ClearCourseFields();
                LoadCourses();
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                MessageBox.Show("A course with this code already exists.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnCourseDelete_Click(object sender, EventArgs e)
        {
            if (selectedCourseId == 0)
            {
                MessageBox.Show("Please select a course from the list first.");
                return;
            }
            var result = MessageBox.Show(
                "Delete this course and all student enrollments in it?",
                "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (result != DialogResult.Yes) return;

            try
            {
                DbHelper.Execute("DELETE FROM Courses WHERE CourseID=@id",
                                 new SqlParameter("@id", selectedCourseId));
                MessageBox.Show("Course deleted.");
                ClearCourseFields();
                LoadCourses();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
    }
}