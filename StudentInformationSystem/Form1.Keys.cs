using System.Windows.Forms;

namespace StudentInformationSystem
{
    // Keyboard handling for Form1: Enter moves to the next field
    public partial class Form1
    {
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Enter)
            {
                for (Control c = FindFocused(this); c != null; c = c.Parent)
                {
                    Control next = GetNextOnEnter(c);
                    if (next != null)
                    {
                        FocusField(next);
                        return true;   // key handled
                    }
                }
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        // Puts the cursor into a field. A MaterialTextBox2 contains a real TextBox,
        // so that inner box has to receive the focus.
        private void FocusField(Control c)
        {
            TextBoxBase direct = c as TextBoxBase;
            TextBoxBase inner = direct ?? FindInnerTextBox(c);

            if (inner != null)
            {
                inner.Focus();
                inner.SelectAll();
            }
            else
            {
                c.Focus();
            }
        }

        private TextBoxBase FindInnerTextBox(Control parent)
        {
            foreach (Control child in parent.Controls)
            {
                var tb = child as TextBoxBase;
                if (tb != null) return tb;

                var deeper = FindInnerTextBox(child);
                if (deeper != null) return deeper;
            }
            return null;
        }

        private Control FindFocused(Control parent)
        {
            foreach (Control c in parent.Controls)
            {
                if (c.Focused) return c;
                Control inner = FindFocused(c);
                if (inner != null) return inner;
            }
            return null;
        }

        // Enter order. Returns null for controls that are not part of a chain.
        private Control GetNextOnEnter(Control c)
        {
            // Students tab
            if (c == txtNumber) return txtFirstName;
            if (c == txtFirstName) return txtLastName;
            if (c == txtLastName) return txtDepartment;
            if (c == txtDepartment) return txtPhone;
            if (c == txtPhone) return txtEmail;
            if (c == txtEmail) return selectedId != 0 ? (Control)btnUpdate : btnAdd;

            // Courses tab
            if (c == txtCourseCode) return txtCourseName;
            if (c == txtCourseName) return txtCredits;
            if (c == txtCredits) return txtSemester;
            if (c == txtSemester) return selectedCourseId != 0 ? (Control)btnCourseUpdate : btnCourseAdd;

            return null;
        }
    }
}