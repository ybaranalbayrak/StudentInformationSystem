using System;
using System.Data;
using System.Data.SqlClient;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace StudentInformationSystem
{
    // Students tab
    public partial class Form1
    {
        private int selectedId = 0;

        private void InitStudents()
        {
            btnAdd.Click += btnAdd_Click;
            btnUpdate.Click += btnUpdate_Click;
            btnDelete.Click += btnDelete_Click;
            btnClear.Click += (s, e) => ClearFields();
            txtSearch.TextChanged += (s, e) => LoadStudents();
            gridStudents.CellClick += gridStudents_CellClick;
        }

        private void LoadStudents()
        {
            try
            {
                DataTable table = DbHelper.GetTable(
                    @"SELECT StudentID, StudentNumber, FirstName, LastName, Department, Phone, Email
                      FROM Students
                      WHERE StudentNumber LIKE @s OR FirstName LIKE @s OR LastName LIKE @s
                      ORDER BY StudentNumber",
                    new SqlParameter("@s", "%" + txtSearch.Text.Trim() + "%"));

                gridStudents.DataSource = table;
                gridStudents.Columns["StudentID"].Visible = false;
                gridStudents.Columns["StudentNumber"].HeaderText = "Number";
                gridStudents.Columns["FirstName"].HeaderText = "First Name";
                gridStudents.Columns["LastName"].HeaderText = "Last Name";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load students: " + ex.Message);
            }
        }

        private SqlParameter[] GetParams()
        {
            return new[]
            {
                new SqlParameter("@id",  selectedId),
                new SqlParameter("@no",  txtNumber.Text.Trim()),
                new SqlParameter("@fn",  txtFirstName.Text.Trim()),
                new SqlParameter("@ln",  txtLastName.Text.Trim()),
                new SqlParameter("@dep", txtDepartment.Text.Trim()),
                new SqlParameter("@ph",  txtPhone.Text.Trim()),
                new SqlParameter("@em",  txtEmail.Text.Trim())
            };
        }

        private bool ValidateInput()
        {
            if (txtNumber.Text.Trim() == "" ||
                txtFirstName.Text.Trim() == "" ||
                txtLastName.Text.Trim() == "")
            {
                MessageBox.Show("Student number, first name and last name are required.");
                return false;
            }

            string phone = txtPhone.Text.Trim();
            if (phone != "" && !IsValidPhone(phone))
            {
                MessageBox.Show("Phone number is not valid. Use 10 to 15 digits, for example 535 123 45 67.");
                FocusField(txtPhone);
                return false;
            }

            string email = txtEmail.Text.Trim();
            if (email != "" && !Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                MessageBox.Show("Email address is not valid. Example: name@example.com");
                FocusField(txtEmail);
                return false;
            }

            return true;
        }

        private static bool IsValidPhone(string phone)
        {
            int digits = 0;
            foreach (char ch in phone)
            {
                if (char.IsDigit(ch)) digits++;
                else if (ch != ' ' && ch != '+' && ch != '-' && ch != '(' && ch != ')') return false;
            }
            return digits >= 10 && digits <= 15;
        }

        private void ClearFields()
        {
            selectedId = 0;
            txtNumber.Text = "";
            txtFirstName.Text = "";
            txtLastName.Text = "";
            txtDepartment.Text = "";
            txtPhone.Text = "";
            txtEmail.Text = "";
            gridStudents.ClearSelection();
        }

        private void gridStudents_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = gridStudents.Rows[e.RowIndex];

            selectedId = Convert.ToInt32(row.Cells["StudentID"].Value);
            txtNumber.Text = row.Cells["StudentNumber"].Value.ToString();
            txtFirstName.Text = row.Cells["FirstName"].Value.ToString();
            txtLastName.Text = row.Cells["LastName"].Value.ToString();
            txtDepartment.Text = row.Cells["Department"].Value.ToString();
            txtPhone.Text = row.Cells["Phone"].Value.ToString();
            txtEmail.Text = row.Cells["Email"].Value.ToString();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateInput()) return;
            try
            {
                DbHelper.Execute(
                    @"INSERT INTO Students (StudentNumber, FirstName, LastName, Department, Phone, Email)
                      VALUES (@no, @fn, @ln, @dep, @ph, @em)", GetParams());
                MessageBox.Show("Student added successfully.");
                ClearFields();
                LoadStudents();
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                MessageBox.Show("A student with this number already exists.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedId == 0)
            {
                MessageBox.Show("Please select a student from the list first.");
                return;
            }
            if (!ValidateInput()) return;
            try
            {
                DbHelper.Execute(
                    @"UPDATE Students
                      SET StudentNumber=@no, FirstName=@fn, LastName=@ln,
                          Department=@dep, Phone=@ph, Email=@em
                      WHERE StudentID=@id", GetParams());
                MessageBox.Show("Student updated successfully.");
                ClearFields();
                LoadStudents();
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                MessageBox.Show("A student with this number already exists.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedId == 0)
            {
                MessageBox.Show("Please select a student from the list first.");
                return;
            }
            var result = MessageBox.Show(
                "Delete this student and all of their course enrollments?",
                "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (result != DialogResult.Yes) return;

            try
            {
                DbHelper.Execute("DELETE FROM Students WHERE StudentID=@id",
                                 new SqlParameter("@id", selectedId));
                MessageBox.Show("Student deleted.");
                ClearFields();
                LoadStudents();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
    }
}