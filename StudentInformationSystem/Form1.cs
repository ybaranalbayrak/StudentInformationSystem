using System;
using System.Drawing;
using System.Windows.Forms;
using MaterialSkin;
using MaterialSkin.Controls;

namespace StudentInformationSystem
{
    
    public partial class Form1 : MaterialForm
    {
        // Table colors and font
        private static readonly Color gridHeader = Color.FromArgb(0, 77, 64);
        private static readonly Color gridSelect = Color.FromArgb(0, 105, 92);
        private static readonly Color gridAlt = Color.FromArgb(58, 58, 58);
        private static readonly Color gridBack = Color.FromArgb(48, 48, 48);
        private const string GridFont = "Bahnschrift";

        public Form1()
        {
            InitializeComponent();
            ApplyTheme();
            Text = "Student Information System V1.0";

            Load += Form1_Load;

            InitStudents();
            InitCourses();
            InitEnrollment();
            InitReports();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            StyleGrid(gridStudents);
            StyleGrid(gridCourses);
            StyleGrid(gridEnrollments);
            StyleGrid(gridReport);

            LoadStudents();
            LoadCourses();
            LoadEnrollmentLists();
            LoadEnrollments();
        }

        private void ApplyTheme()
        {
            var sm = MaterialSkinManager.Instance;
            sm.AddFormToManage(this);
            sm.Theme = MaterialSkinManager.Themes.DARK;
            sm.ColorScheme = new ColorScheme(
                (Primary)0x00695C, (Primary)0x004D40, (Primary)0x4DB6AC,
                (Accent)0x4DB6AC, TextShade.WHITE);
        }

        // Applies the same look to every table
        private void StyleGrid(DataGridView g)
        {
            g.ReadOnly = true;
            g.AllowUserToAddRows = false;
            g.AllowUserToDeleteRows = false;
            g.MultiSelect = false;
            g.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            g.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            g.RowHeadersVisible = false;

            g.EnableHeadersVisualStyles = false;
            g.BackgroundColor = gridBack;
            g.BorderStyle = BorderStyle.None;
            g.GridColor = gridAlt;
            g.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            g.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            g.ColumnHeadersHeight = 40;
            g.RowTemplate.Height = 32;

            g.ColumnHeadersDefaultCellStyle.BackColor = gridHeader;
            g.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            g.ColumnHeadersDefaultCellStyle.SelectionBackColor = gridHeader;
            g.ColumnHeadersDefaultCellStyle.Font = new Font(GridFont, 10F, FontStyle.Bold);

            g.DefaultCellStyle.BackColor = gridBack;
            g.DefaultCellStyle.ForeColor = Color.White;
            g.DefaultCellStyle.Font = new Font(GridFont, 10F);
            g.DefaultCellStyle.SelectionBackColor = gridSelect;
            g.DefaultCellStyle.SelectionForeColor = Color.White;
            g.AlternatingRowsDefaultCellStyle.BackColor = gridAlt;
        }
    }
}