namespace StudentInformationSystem
{
    partial class Form1
    {
        /// <summary>
        ///Gerekli tasarımcı değişkeni.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///Kullanılan tüm kaynakları temizleyin.
        /// </summary>
        ///<param name="disposing">yönetilen kaynaklar dispose edilmeliyse doğru; aksi halde yanlış.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer üretilen kod

        /// <summary>
        /// Tasarımcı desteği için gerekli metot - bu metodun 
        ///içeriğini kod düzenleyici ile değiştirmeyin.
        /// </summary>
        private void InitializeComponent()
        {
            this.TabSelector = new MaterialSkin.Controls.MaterialTabSelector();
            this.TabMain = new MaterialSkin.Controls.MaterialTabControl();
            this.pageStudents = new System.Windows.Forms.TabPage();
            this.gridStudents = new System.Windows.Forms.DataGridView();
            this.txtSearch = new MaterialSkin.Controls.MaterialTextBox2();
            this.btnClear = new MaterialSkin.Controls.MaterialButton();
            this.btnDelete = new MaterialSkin.Controls.MaterialButton();
            this.btnUpdate = new MaterialSkin.Controls.MaterialButton();
            this.btnAdd = new MaterialSkin.Controls.MaterialButton();
            this.txtEmail = new MaterialSkin.Controls.MaterialTextBox2();
            this.txtPhone = new MaterialSkin.Controls.MaterialTextBox2();
            this.txtDepartment = new MaterialSkin.Controls.MaterialTextBox2();
            this.txtLastName = new MaterialSkin.Controls.MaterialTextBox2();
            this.txtFirstName = new MaterialSkin.Controls.MaterialTextBox2();
            this.txtNumber = new MaterialSkin.Controls.MaterialTextBox2();
            this.pageCourses = new System.Windows.Forms.TabPage();
            this.btnCourseClear = new MaterialSkin.Controls.MaterialButton();
            this.btnCourseDelete = new MaterialSkin.Controls.MaterialButton();
            this.btnCourseUpdate = new MaterialSkin.Controls.MaterialButton();
            this.btnCourseAdd = new MaterialSkin.Controls.MaterialButton();
            this.txtSemester = new MaterialSkin.Controls.MaterialTextBox2();
            this.txtCredits = new MaterialSkin.Controls.MaterialTextBox2();
            this.txtCourseName = new MaterialSkin.Controls.MaterialTextBox2();
            this.txtCourseCode = new MaterialSkin.Controls.MaterialTextBox2();
            this.pageEnrollment = new System.Windows.Forms.TabPage();
            this.pageReports = new System.Windows.Forms.TabPage();
            this.materialTextBox21 = new MaterialSkin.Controls.MaterialTextBox2();
            this.txtCourseSearch = new MaterialSkin.Controls.MaterialTextBox2();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.gridCourses = new System.Windows.Forms.DataGridView();
            this.cmbStudent = new MaterialSkin.Controls.MaterialComboBox();
            this.cmbCourse = new MaterialSkin.Controls.MaterialComboBox();
            this.btnEnroll = new MaterialSkin.Controls.MaterialButton();
            this.btnUnenroll = new MaterialSkin.Controls.MaterialButton();
            this.txtEnrollSearch = new MaterialSkin.Controls.MaterialTextBox2();
            this.gridEnrollments = new System.Windows.Forms.DataGridView();
            this.cmbReportType = new MaterialSkin.Controls.MaterialComboBox();
            this.cmbReportItem = new MaterialSkin.Controls.MaterialComboBox();
            this.btnShowReport = new MaterialSkin.Controls.MaterialButton();
            this.btnExportReport = new MaterialSkin.Controls.MaterialButton();
            this.lblReportInfo = new MaterialSkin.Controls.MaterialLabel();
            this.gridReport = new System.Windows.Forms.DataGridView();
            this.TabMain.SuspendLayout();
            this.pageStudents.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridStudents)).BeginInit();
            this.pageCourses.SuspendLayout();
            this.pageEnrollment.SuspendLayout();
            this.pageReports.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridCourses)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridEnrollments)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridReport)).BeginInit();
            this.SuspendLayout();
            // 
            // TabSelector
            // 
            this.TabSelector.BaseTabControl = this.TabMain;
            this.TabSelector.CharacterCasing = MaterialSkin.Controls.MaterialTabSelector.CustomCharacterCasing.Normal;
            this.TabSelector.Depth = 0;
            this.TabSelector.Dock = System.Windows.Forms.DockStyle.Top;
            this.TabSelector.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.TabSelector.Location = new System.Drawing.Point(3, 64);
            this.TabSelector.MouseState = MaterialSkin.MouseState.HOVER;
            this.TabSelector.Name = "TabSelector";
            this.TabSelector.Size = new System.Drawing.Size(994, 48);
            this.TabSelector.TabIndex = 0;
            this.TabSelector.Text = "materialTabSelector1";
            // 
            // TabMain
            // 
            this.TabMain.Controls.Add(this.pageStudents);
            this.TabMain.Controls.Add(this.pageCourses);
            this.TabMain.Controls.Add(this.pageEnrollment);
            this.TabMain.Controls.Add(this.pageReports);
            this.TabMain.Depth = 0;
            this.TabMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.TabMain.Location = new System.Drawing.Point(3, 112);
            this.TabMain.MouseState = MaterialSkin.MouseState.HOVER;
            this.TabMain.Multiline = true;
            this.TabMain.Name = "TabMain";
            this.TabMain.SelectedIndex = 0;
            this.TabMain.Size = new System.Drawing.Size(994, 535);
            this.TabMain.TabIndex = 1;
            // 
            // pageStudents
            // 
            this.pageStudents.Controls.Add(this.gridStudents);
            this.pageStudents.Controls.Add(this.txtSearch);
            this.pageStudents.Controls.Add(this.btnClear);
            this.pageStudents.Controls.Add(this.btnDelete);
            this.pageStudents.Controls.Add(this.btnUpdate);
            this.pageStudents.Controls.Add(this.btnAdd);
            this.pageStudents.Controls.Add(this.txtEmail);
            this.pageStudents.Controls.Add(this.txtPhone);
            this.pageStudents.Controls.Add(this.txtDepartment);
            this.pageStudents.Controls.Add(this.txtLastName);
            this.pageStudents.Controls.Add(this.txtFirstName);
            this.pageStudents.Controls.Add(this.txtNumber);
            this.pageStudents.Location = new System.Drawing.Point(4, 22);
            this.pageStudents.Name = "pageStudents";
            this.pageStudents.Padding = new System.Windows.Forms.Padding(3);
            this.pageStudents.Size = new System.Drawing.Size(986, 509);
            this.pageStudents.TabIndex = 0;
            this.pageStudents.Text = "Students";
            this.pageStudents.UseVisualStyleBackColor = true;
            // 
            // gridStudents
            // 
            this.gridStudents.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.gridStudents.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridStudents.Location = new System.Drawing.Point(330, 80);
            this.gridStudents.Name = "gridStudents";
            this.gridStudents.Size = new System.Drawing.Size(640, 450);
            this.gridStudents.TabIndex = 11;
            // 
            // txtSearch
            // 
            this.txtSearch.AnimateReadOnly = false;
            this.txtSearch.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.txtSearch.CharacterCasing = System.Windows.Forms.CharacterCasing.Normal;
            this.txtSearch.Depth = 0;
            this.txtSearch.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.txtSearch.HideSelection = true;
            this.txtSearch.Hint = "Search by number or name";
            this.txtSearch.LeadingIcon = null;
            this.txtSearch.Location = new System.Drawing.Point(330, 20);
            this.txtSearch.MaxLength = 32767;
            this.txtSearch.MouseState = MaterialSkin.MouseState.OUT;
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.PasswordChar = '\0';
            this.txtSearch.PrefixSuffixText = null;
            this.txtSearch.ReadOnly = false;
            this.txtSearch.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.txtSearch.SelectedText = "";
            this.txtSearch.SelectionLength = 0;
            this.txtSearch.SelectionStart = 0;
            this.txtSearch.ShortcutsEnabled = true;
            this.txtSearch.Size = new System.Drawing.Size(640, 48);
            this.txtSearch.TabIndex = 10;
            this.txtSearch.TabStop = false;
            this.txtSearch.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.txtSearch.TrailingIcon = null;
            this.txtSearch.UseSystemPasswordChar = false;
            // 
            // btnClear
            // 
            this.btnClear.AutoSize = false;
            this.btnClear.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnClear.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnClear.Depth = 0;
            this.btnClear.HighEmphasis = true;
            this.btnClear.Icon = null;
            this.btnClear.Location = new System.Drawing.Point(165, 445);
            this.btnClear.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnClear.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnClear.Name = "btnClear";
            this.btnClear.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnClear.Size = new System.Drawing.Size(135, 36);
            this.btnClear.TabIndex = 9;
            this.btnClear.Text = "Clear";
            this.btnClear.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnClear.UseAccentColor = false;
            this.btnClear.UseVisualStyleBackColor = true;
            // 
            // btnDelete
            // 
            this.btnDelete.AutoSize = false;
            this.btnDelete.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnDelete.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnDelete.Depth = 0;
            this.btnDelete.HighEmphasis = true;
            this.btnDelete.Icon = null;
            this.btnDelete.Location = new System.Drawing.Point(20, 445);
            this.btnDelete.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnDelete.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnDelete.Size = new System.Drawing.Size(135, 36);
            this.btnDelete.TabIndex = 8;
            this.btnDelete.Text = "Delete";
            this.btnDelete.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnDelete.UseAccentColor = false;
            this.btnDelete.UseVisualStyleBackColor = true;
            // 
            // btnUpdate
            // 
            this.btnUpdate.AutoSize = false;
            this.btnUpdate.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnUpdate.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnUpdate.Depth = 0;
            this.btnUpdate.HighEmphasis = true;
            this.btnUpdate.Icon = null;
            this.btnUpdate.Location = new System.Drawing.Point(165, 395);
            this.btnUpdate.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnUpdate.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnUpdate.Size = new System.Drawing.Size(135, 36);
            this.btnUpdate.TabIndex = 7;
            this.btnUpdate.Text = "Update";
            this.btnUpdate.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnUpdate.UseAccentColor = false;
            this.btnUpdate.UseVisualStyleBackColor = true;
            // 
            // btnAdd
            // 
            this.btnAdd.AutoSize = false;
            this.btnAdd.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnAdd.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnAdd.Depth = 0;
            this.btnAdd.HighEmphasis = true;
            this.btnAdd.Icon = null;
            this.btnAdd.Location = new System.Drawing.Point(20, 395);
            this.btnAdd.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnAdd.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnAdd.Size = new System.Drawing.Size(135, 36);
            this.btnAdd.TabIndex = 6;
            this.btnAdd.Text = "Add";
            this.btnAdd.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnAdd.UseAccentColor = false;
            this.btnAdd.UseVisualStyleBackColor = true;
            // 
            // txtEmail
            // 
            this.txtEmail.AnimateReadOnly = false;
            this.txtEmail.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.txtEmail.CharacterCasing = System.Windows.Forms.CharacterCasing.Normal;
            this.txtEmail.Depth = 0;
            this.txtEmail.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.txtEmail.HideSelection = true;
            this.txtEmail.Hint = "Email";
            this.txtEmail.LeadingIcon = null;
            this.txtEmail.Location = new System.Drawing.Point(20, 320);
            this.txtEmail.MaxLength = 32767;
            this.txtEmail.MouseState = MaterialSkin.MouseState.OUT;
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.PasswordChar = '\0';
            this.txtEmail.PrefixSuffixText = null;
            this.txtEmail.ReadOnly = false;
            this.txtEmail.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.txtEmail.SelectedText = "";
            this.txtEmail.SelectionLength = 0;
            this.txtEmail.SelectionStart = 0;
            this.txtEmail.ShortcutsEnabled = true;
            this.txtEmail.Size = new System.Drawing.Size(280, 48);
            this.txtEmail.TabIndex = 5;
            this.txtEmail.TabStop = false;
            this.txtEmail.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.txtEmail.TrailingIcon = null;
            this.txtEmail.UseSystemPasswordChar = false;
            // 
            // txtPhone
            // 
            this.txtPhone.AnimateReadOnly = false;
            this.txtPhone.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.txtPhone.CharacterCasing = System.Windows.Forms.CharacterCasing.Normal;
            this.txtPhone.Depth = 0;
            this.txtPhone.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.txtPhone.HideSelection = true;
            this.txtPhone.Hint = "Phone";
            this.txtPhone.LeadingIcon = null;
            this.txtPhone.Location = new System.Drawing.Point(20, 260);
            this.txtPhone.MaxLength = 32767;
            this.txtPhone.MouseState = MaterialSkin.MouseState.OUT;
            this.txtPhone.Name = "txtPhone";
            this.txtPhone.PasswordChar = '\0';
            this.txtPhone.PrefixSuffixText = null;
            this.txtPhone.ReadOnly = false;
            this.txtPhone.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.txtPhone.SelectedText = "";
            this.txtPhone.SelectionLength = 0;
            this.txtPhone.SelectionStart = 0;
            this.txtPhone.ShortcutsEnabled = true;
            this.txtPhone.Size = new System.Drawing.Size(280, 48);
            this.txtPhone.TabIndex = 4;
            this.txtPhone.TabStop = false;
            this.txtPhone.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.txtPhone.TrailingIcon = null;
            this.txtPhone.UseSystemPasswordChar = false;
            // 
            // txtDepartment
            // 
            this.txtDepartment.AnimateReadOnly = false;
            this.txtDepartment.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.txtDepartment.CharacterCasing = System.Windows.Forms.CharacterCasing.Normal;
            this.txtDepartment.Depth = 0;
            this.txtDepartment.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.txtDepartment.HideSelection = true;
            this.txtDepartment.Hint = "Department";
            this.txtDepartment.LeadingIcon = null;
            this.txtDepartment.Location = new System.Drawing.Point(20, 200);
            this.txtDepartment.MaxLength = 32767;
            this.txtDepartment.MouseState = MaterialSkin.MouseState.OUT;
            this.txtDepartment.Name = "txtDepartment";
            this.txtDepartment.PasswordChar = '\0';
            this.txtDepartment.PrefixSuffixText = null;
            this.txtDepartment.ReadOnly = false;
            this.txtDepartment.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.txtDepartment.SelectedText = "";
            this.txtDepartment.SelectionLength = 0;
            this.txtDepartment.SelectionStart = 0;
            this.txtDepartment.ShortcutsEnabled = true;
            this.txtDepartment.Size = new System.Drawing.Size(280, 48);
            this.txtDepartment.TabIndex = 3;
            this.txtDepartment.TabStop = false;
            this.txtDepartment.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.txtDepartment.TrailingIcon = null;
            this.txtDepartment.UseSystemPasswordChar = false;
            // 
            // txtLastName
            // 
            this.txtLastName.AnimateReadOnly = false;
            this.txtLastName.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.txtLastName.CharacterCasing = System.Windows.Forms.CharacterCasing.Normal;
            this.txtLastName.Depth = 0;
            this.txtLastName.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.txtLastName.HideSelection = true;
            this.txtLastName.Hint = "Last Name";
            this.txtLastName.LeadingIcon = null;
            this.txtLastName.Location = new System.Drawing.Point(20, 140);
            this.txtLastName.MaxLength = 32767;
            this.txtLastName.MouseState = MaterialSkin.MouseState.OUT;
            this.txtLastName.Name = "txtLastName";
            this.txtLastName.PasswordChar = '\0';
            this.txtLastName.PrefixSuffixText = null;
            this.txtLastName.ReadOnly = false;
            this.txtLastName.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.txtLastName.SelectedText = "";
            this.txtLastName.SelectionLength = 0;
            this.txtLastName.SelectionStart = 0;
            this.txtLastName.ShortcutsEnabled = true;
            this.txtLastName.Size = new System.Drawing.Size(280, 48);
            this.txtLastName.TabIndex = 2;
            this.txtLastName.TabStop = false;
            this.txtLastName.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.txtLastName.TrailingIcon = null;
            this.txtLastName.UseSystemPasswordChar = false;
            // 
            // txtFirstName
            // 
            this.txtFirstName.AnimateReadOnly = false;
            this.txtFirstName.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.txtFirstName.CharacterCasing = System.Windows.Forms.CharacterCasing.Normal;
            this.txtFirstName.Depth = 0;
            this.txtFirstName.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.txtFirstName.HideSelection = true;
            this.txtFirstName.Hint = "First Name";
            this.txtFirstName.LeadingIcon = null;
            this.txtFirstName.Location = new System.Drawing.Point(20, 80);
            this.txtFirstName.MaxLength = 32767;
            this.txtFirstName.MouseState = MaterialSkin.MouseState.OUT;
            this.txtFirstName.Name = "txtFirstName";
            this.txtFirstName.PasswordChar = '\0';
            this.txtFirstName.PrefixSuffixText = null;
            this.txtFirstName.ReadOnly = false;
            this.txtFirstName.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.txtFirstName.SelectedText = "";
            this.txtFirstName.SelectionLength = 0;
            this.txtFirstName.SelectionStart = 0;
            this.txtFirstName.ShortcutsEnabled = true;
            this.txtFirstName.Size = new System.Drawing.Size(280, 48);
            this.txtFirstName.TabIndex = 1;
            this.txtFirstName.TabStop = false;
            this.txtFirstName.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.txtFirstName.TrailingIcon = null;
            this.txtFirstName.UseSystemPasswordChar = false;
            // 
            // txtNumber
            // 
            this.txtNumber.AnimateReadOnly = false;
            this.txtNumber.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.txtNumber.CharacterCasing = System.Windows.Forms.CharacterCasing.Normal;
            this.txtNumber.Depth = 0;
            this.txtNumber.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.txtNumber.HideSelection = true;
            this.txtNumber.Hint = "Student Number";
            this.txtNumber.LeadingIcon = null;
            this.txtNumber.Location = new System.Drawing.Point(20, 20);
            this.txtNumber.MaxLength = 32767;
            this.txtNumber.MouseState = MaterialSkin.MouseState.OUT;
            this.txtNumber.Name = "txtNumber";
            this.txtNumber.PasswordChar = '\0';
            this.txtNumber.PrefixSuffixText = null;
            this.txtNumber.ReadOnly = false;
            this.txtNumber.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.txtNumber.SelectedText = "";
            this.txtNumber.SelectionLength = 0;
            this.txtNumber.SelectionStart = 0;
            this.txtNumber.ShortcutsEnabled = true;
            this.txtNumber.Size = new System.Drawing.Size(280, 48);
            this.txtNumber.TabIndex = 0;
            this.txtNumber.TabStop = false;
            this.txtNumber.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.txtNumber.TrailingIcon = null;
            this.txtNumber.UseSystemPasswordChar = false;
            // 
            // pageCourses
            // 
            this.pageCourses.Controls.Add(this.gridCourses);
            this.pageCourses.Controls.Add(this.dataGridView1);
            this.pageCourses.Controls.Add(this.txtCourseSearch);
            this.pageCourses.Controls.Add(this.btnCourseClear);
            this.pageCourses.Controls.Add(this.btnCourseDelete);
            this.pageCourses.Controls.Add(this.btnCourseUpdate);
            this.pageCourses.Controls.Add(this.btnCourseAdd);
            this.pageCourses.Controls.Add(this.txtSemester);
            this.pageCourses.Controls.Add(this.txtCredits);
            this.pageCourses.Controls.Add(this.txtCourseName);
            this.pageCourses.Controls.Add(this.txtCourseCode);
            this.pageCourses.Location = new System.Drawing.Point(4, 22);
            this.pageCourses.Name = "pageCourses";
            this.pageCourses.Padding = new System.Windows.Forms.Padding(3);
            this.pageCourses.Size = new System.Drawing.Size(986, 509);
            this.pageCourses.TabIndex = 1;
            this.pageCourses.Text = "Courses";
            this.pageCourses.UseVisualStyleBackColor = true;
            // 
            // btnCourseClear
            // 
            this.btnCourseClear.AutoSize = false;
            this.btnCourseClear.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnCourseClear.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnCourseClear.Depth = 0;
            this.btnCourseClear.HighEmphasis = true;
            this.btnCourseClear.Icon = null;
            this.btnCourseClear.Location = new System.Drawing.Point(165, 325);
            this.btnCourseClear.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnCourseClear.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnCourseClear.Name = "btnCourseClear";
            this.btnCourseClear.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnCourseClear.Size = new System.Drawing.Size(135, 36);
            this.btnCourseClear.TabIndex = 13;
            this.btnCourseClear.Text = "Clear";
            this.btnCourseClear.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnCourseClear.UseAccentColor = false;
            this.btnCourseClear.UseVisualStyleBackColor = true;
            // 
            // btnCourseDelete
            // 
            this.btnCourseDelete.AutoSize = false;
            this.btnCourseDelete.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnCourseDelete.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnCourseDelete.Depth = 0;
            this.btnCourseDelete.HighEmphasis = true;
            this.btnCourseDelete.Icon = null;
            this.btnCourseDelete.Location = new System.Drawing.Point(20, 325);
            this.btnCourseDelete.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnCourseDelete.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnCourseDelete.Name = "btnCourseDelete";
            this.btnCourseDelete.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnCourseDelete.Size = new System.Drawing.Size(135, 36);
            this.btnCourseDelete.TabIndex = 12;
            this.btnCourseDelete.Text = "Delete";
            this.btnCourseDelete.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnCourseDelete.UseAccentColor = false;
            this.btnCourseDelete.UseVisualStyleBackColor = true;
            // 
            // btnCourseUpdate
            // 
            this.btnCourseUpdate.AutoSize = false;
            this.btnCourseUpdate.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnCourseUpdate.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnCourseUpdate.Depth = 0;
            this.btnCourseUpdate.HighEmphasis = true;
            this.btnCourseUpdate.Icon = null;
            this.btnCourseUpdate.Location = new System.Drawing.Point(165, 275);
            this.btnCourseUpdate.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnCourseUpdate.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnCourseUpdate.Name = "btnCourseUpdate";
            this.btnCourseUpdate.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnCourseUpdate.Size = new System.Drawing.Size(135, 36);
            this.btnCourseUpdate.TabIndex = 11;
            this.btnCourseUpdate.Text = "Update";
            this.btnCourseUpdate.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnCourseUpdate.UseAccentColor = false;
            this.btnCourseUpdate.UseVisualStyleBackColor = true;
            // 
            // btnCourseAdd
            // 
            this.btnCourseAdd.AutoSize = false;
            this.btnCourseAdd.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnCourseAdd.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnCourseAdd.Depth = 0;
            this.btnCourseAdd.HighEmphasis = true;
            this.btnCourseAdd.Icon = null;
            this.btnCourseAdd.Location = new System.Drawing.Point(20, 275);
            this.btnCourseAdd.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnCourseAdd.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnCourseAdd.Name = "btnCourseAdd";
            this.btnCourseAdd.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnCourseAdd.Size = new System.Drawing.Size(135, 36);
            this.btnCourseAdd.TabIndex = 10;
            this.btnCourseAdd.Text = "Add";
            this.btnCourseAdd.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnCourseAdd.UseAccentColor = false;
            this.btnCourseAdd.UseVisualStyleBackColor = true;
            // 
            // txtSemester
            // 
            this.txtSemester.AnimateReadOnly = false;
            this.txtSemester.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.txtSemester.CharacterCasing = System.Windows.Forms.CharacterCasing.Normal;
            this.txtSemester.Depth = 0;
            this.txtSemester.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.txtSemester.HideSelection = true;
            this.txtSemester.Hint = "Semester";
            this.txtSemester.LeadingIcon = null;
            this.txtSemester.Location = new System.Drawing.Point(20, 200);
            this.txtSemester.MaxLength = 32767;
            this.txtSemester.MouseState = MaterialSkin.MouseState.OUT;
            this.txtSemester.Name = "txtSemester";
            this.txtSemester.PasswordChar = '\0';
            this.txtSemester.PrefixSuffixText = null;
            this.txtSemester.ReadOnly = false;
            this.txtSemester.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.txtSemester.SelectedText = "";
            this.txtSemester.SelectionLength = 0;
            this.txtSemester.SelectionStart = 0;
            this.txtSemester.ShortcutsEnabled = true;
            this.txtSemester.Size = new System.Drawing.Size(280, 48);
            this.txtSemester.TabIndex = 3;
            this.txtSemester.TabStop = false;
            this.txtSemester.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.txtSemester.TrailingIcon = null;
            this.txtSemester.UseSystemPasswordChar = false;
            // 
            // txtCredits
            // 
            this.txtCredits.AnimateReadOnly = false;
            this.txtCredits.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.txtCredits.CharacterCasing = System.Windows.Forms.CharacterCasing.Normal;
            this.txtCredits.Depth = 0;
            this.txtCredits.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.txtCredits.HideSelection = true;
            this.txtCredits.Hint = "Credits";
            this.txtCredits.LeadingIcon = null;
            this.txtCredits.Location = new System.Drawing.Point(20, 140);
            this.txtCredits.MaxLength = 32767;
            this.txtCredits.MouseState = MaterialSkin.MouseState.OUT;
            this.txtCredits.Name = "txtCredits";
            this.txtCredits.PasswordChar = '\0';
            this.txtCredits.PrefixSuffixText = null;
            this.txtCredits.ReadOnly = false;
            this.txtCredits.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.txtCredits.SelectedText = "";
            this.txtCredits.SelectionLength = 0;
            this.txtCredits.SelectionStart = 0;
            this.txtCredits.ShortcutsEnabled = true;
            this.txtCredits.Size = new System.Drawing.Size(280, 48);
            this.txtCredits.TabIndex = 2;
            this.txtCredits.TabStop = false;
            this.txtCredits.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.txtCredits.TrailingIcon = null;
            this.txtCredits.UseSystemPasswordChar = false;
            // 
            // txtCourseName
            // 
            this.txtCourseName.AnimateReadOnly = false;
            this.txtCourseName.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.txtCourseName.CharacterCasing = System.Windows.Forms.CharacterCasing.Normal;
            this.txtCourseName.Depth = 0;
            this.txtCourseName.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.txtCourseName.HideSelection = true;
            this.txtCourseName.Hint = "Course Name";
            this.txtCourseName.LeadingIcon = null;
            this.txtCourseName.Location = new System.Drawing.Point(20, 80);
            this.txtCourseName.MaxLength = 32767;
            this.txtCourseName.MouseState = MaterialSkin.MouseState.OUT;
            this.txtCourseName.Name = "txtCourseName";
            this.txtCourseName.PasswordChar = '\0';
            this.txtCourseName.PrefixSuffixText = null;
            this.txtCourseName.ReadOnly = false;
            this.txtCourseName.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.txtCourseName.SelectedText = "";
            this.txtCourseName.SelectionLength = 0;
            this.txtCourseName.SelectionStart = 0;
            this.txtCourseName.ShortcutsEnabled = true;
            this.txtCourseName.Size = new System.Drawing.Size(280, 48);
            this.txtCourseName.TabIndex = 1;
            this.txtCourseName.TabStop = false;
            this.txtCourseName.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.txtCourseName.TrailingIcon = null;
            this.txtCourseName.UseSystemPasswordChar = false;
            // 
            // txtCourseCode
            // 
            this.txtCourseCode.AnimateReadOnly = false;
            this.txtCourseCode.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.txtCourseCode.CharacterCasing = System.Windows.Forms.CharacterCasing.Normal;
            this.txtCourseCode.Depth = 0;
            this.txtCourseCode.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.txtCourseCode.HideSelection = true;
            this.txtCourseCode.Hint = "Course Code";
            this.txtCourseCode.LeadingIcon = null;
            this.txtCourseCode.Location = new System.Drawing.Point(20, 20);
            this.txtCourseCode.MaxLength = 32767;
            this.txtCourseCode.MouseState = MaterialSkin.MouseState.OUT;
            this.txtCourseCode.Name = "txtCourseCode";
            this.txtCourseCode.PasswordChar = '\0';
            this.txtCourseCode.PrefixSuffixText = null;
            this.txtCourseCode.ReadOnly = false;
            this.txtCourseCode.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.txtCourseCode.SelectedText = "";
            this.txtCourseCode.SelectionLength = 0;
            this.txtCourseCode.SelectionStart = 0;
            this.txtCourseCode.ShortcutsEnabled = true;
            this.txtCourseCode.Size = new System.Drawing.Size(280, 48);
            this.txtCourseCode.TabIndex = 0;
            this.txtCourseCode.TabStop = false;
            this.txtCourseCode.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.txtCourseCode.TrailingIcon = null;
            this.txtCourseCode.UseSystemPasswordChar = false;
            // 
            // pageEnrollment
            // 
            this.pageEnrollment.Controls.Add(this.gridEnrollments);
            this.pageEnrollment.Controls.Add(this.txtEnrollSearch);
            this.pageEnrollment.Controls.Add(this.btnUnenroll);
            this.pageEnrollment.Controls.Add(this.btnEnroll);
            this.pageEnrollment.Controls.Add(this.cmbCourse);
            this.pageEnrollment.Controls.Add(this.cmbStudent);
            this.pageEnrollment.Location = new System.Drawing.Point(4, 22);
            this.pageEnrollment.Name = "pageEnrollment";
            this.pageEnrollment.Padding = new System.Windows.Forms.Padding(3);
            this.pageEnrollment.Size = new System.Drawing.Size(986, 509);
            this.pageEnrollment.TabIndex = 2;
            this.pageEnrollment.Text = "Enrollment";
            this.pageEnrollment.UseVisualStyleBackColor = true;
            // 
            // pageReports
            // 
            this.pageReports.Controls.Add(this.gridReport);
            this.pageReports.Controls.Add(this.lblReportInfo);
            this.pageReports.Controls.Add(this.btnExportReport);
            this.pageReports.Controls.Add(this.btnShowReport);
            this.pageReports.Controls.Add(this.cmbReportItem);
            this.pageReports.Controls.Add(this.cmbReportType);
            this.pageReports.Location = new System.Drawing.Point(4, 22);
            this.pageReports.Name = "pageReports";
            this.pageReports.Size = new System.Drawing.Size(986, 509);
            this.pageReports.TabIndex = 0;
            this.pageReports.Text = "Reports";
            this.pageReports.UseVisualStyleBackColor = true;
            // 
            // materialTextBox21
            // 
            this.materialTextBox21.AnimateReadOnly = false;
            this.materialTextBox21.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.materialTextBox21.CharacterCasing = System.Windows.Forms.CharacterCasing.Normal;
            this.materialTextBox21.Depth = 0;
            this.materialTextBox21.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.materialTextBox21.HideSelection = true;
            this.materialTextBox21.LeadingIcon = null;
            this.materialTextBox21.Location = new System.Drawing.Point(254, 146);
            this.materialTextBox21.MaxLength = 32767;
            this.materialTextBox21.MouseState = MaterialSkin.MouseState.OUT;
            this.materialTextBox21.Name = "materialTextBox21";
            this.materialTextBox21.PasswordChar = '\0';
            this.materialTextBox21.PrefixSuffixText = null;
            this.materialTextBox21.ReadOnly = false;
            this.materialTextBox21.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.materialTextBox21.SelectedText = "";
            this.materialTextBox21.SelectionLength = 0;
            this.materialTextBox21.SelectionStart = 0;
            this.materialTextBox21.ShortcutsEnabled = true;
            this.materialTextBox21.Size = new System.Drawing.Size(250, 48);
            this.materialTextBox21.TabIndex = 0;
            this.materialTextBox21.TabStop = false;
            this.materialTextBox21.Text = "materialTextBox21";
            this.materialTextBox21.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.materialTextBox21.TrailingIcon = null;
            this.materialTextBox21.UseSystemPasswordChar = false;
            // 
            // txtCourseSearch
            // 
            this.txtCourseSearch.AnimateReadOnly = false;
            this.txtCourseSearch.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.txtCourseSearch.CharacterCasing = System.Windows.Forms.CharacterCasing.Normal;
            this.txtCourseSearch.Depth = 0;
            this.txtCourseSearch.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.txtCourseSearch.HideSelection = true;
            this.txtCourseSearch.Hint = "Search by code or name";
            this.txtCourseSearch.LeadingIcon = null;
            this.txtCourseSearch.Location = new System.Drawing.Point(330, 20);
            this.txtCourseSearch.MaxLength = 32767;
            this.txtCourseSearch.MouseState = MaterialSkin.MouseState.OUT;
            this.txtCourseSearch.Name = "txtCourseSearch";
            this.txtCourseSearch.PasswordChar = '\0';
            this.txtCourseSearch.PrefixSuffixText = null;
            this.txtCourseSearch.ReadOnly = false;
            this.txtCourseSearch.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.txtCourseSearch.SelectedText = "";
            this.txtCourseSearch.SelectionLength = 0;
            this.txtCourseSearch.SelectionStart = 0;
            this.txtCourseSearch.ShortcutsEnabled = true;
            this.txtCourseSearch.Size = new System.Drawing.Size(640, 48);
            this.txtCourseSearch.TabIndex = 14;
            this.txtCourseSearch.TabStop = false;
            this.txtCourseSearch.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.txtCourseSearch.TrailingIcon = null;
            this.txtCourseSearch.UseSystemPasswordChar = false;
            // 
            // dataGridView1
            // 
            this.dataGridView1.Location = new System.Drawing.Point(-22, -149);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(240, 150);
            this.dataGridView1.TabIndex = 0;
            // 
            // gridCourses
            // 
            this.gridCourses.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridCourses.Location = new System.Drawing.Point(330, 80);
            this.gridCourses.Name = "gridCourses";
            this.gridCourses.Size = new System.Drawing.Size(640, 450);
            this.gridCourses.TabIndex = 15;
            // 
            // cmbStudent
            // 
            this.cmbStudent.AutoResize = false;
            this.cmbStudent.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.cmbStudent.Depth = 0;
            this.cmbStudent.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawVariable;
            this.cmbStudent.DropDownHeight = 174;
            this.cmbStudent.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStudent.DropDownWidth = 121;
            this.cmbStudent.Font = new System.Drawing.Font("Roboto Medium", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.cmbStudent.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.cmbStudent.FormattingEnabled = true;
            this.cmbStudent.Hint = "Select Student";
            this.cmbStudent.IntegralHeight = false;
            this.cmbStudent.ItemHeight = 43;
            this.cmbStudent.Location = new System.Drawing.Point(20, 20);
            this.cmbStudent.MaxDropDownItems = 4;
            this.cmbStudent.MouseState = MaterialSkin.MouseState.OUT;
            this.cmbStudent.Name = "cmbStudent";
            this.cmbStudent.Size = new System.Drawing.Size(280, 49);
            this.cmbStudent.StartIndex = 0;
            this.cmbStudent.TabIndex = 0;
            // 
            // cmbCourse
            // 
            this.cmbCourse.AutoResize = false;
            this.cmbCourse.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.cmbCourse.Depth = 0;
            this.cmbCourse.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawVariable;
            this.cmbCourse.DropDownHeight = 174;
            this.cmbCourse.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCourse.DropDownWidth = 121;
            this.cmbCourse.Font = new System.Drawing.Font("Roboto Medium", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.cmbCourse.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.cmbCourse.FormattingEnabled = true;
            this.cmbCourse.Hint = "Select Course";
            this.cmbCourse.IntegralHeight = false;
            this.cmbCourse.ItemHeight = 43;
            this.cmbCourse.Location = new System.Drawing.Point(20, 85);
            this.cmbCourse.MaxDropDownItems = 4;
            this.cmbCourse.MouseState = MaterialSkin.MouseState.OUT;
            this.cmbCourse.Name = "cmbCourse";
            this.cmbCourse.Size = new System.Drawing.Size(280, 49);
            this.cmbCourse.StartIndex = 0;
            this.cmbCourse.TabIndex = 1;
            // 
            // btnEnroll
            // 
            this.btnEnroll.AutoSize = false;
            this.btnEnroll.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnEnroll.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnEnroll.Depth = 0;
            this.btnEnroll.HighEmphasis = true;
            this.btnEnroll.Icon = null;
            this.btnEnroll.Location = new System.Drawing.Point(165, 160);
            this.btnEnroll.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnEnroll.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnEnroll.Name = "btnEnroll";
            this.btnEnroll.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnEnroll.Size = new System.Drawing.Size(135, 36);
            this.btnEnroll.TabIndex = 2;
            this.btnEnroll.Text = "Enroll";
            this.btnEnroll.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnEnroll.UseAccentColor = false;
            this.btnEnroll.UseVisualStyleBackColor = true;
            // 
            // btnUnenroll
            // 
            this.btnUnenroll.AutoSize = false;
            this.btnUnenroll.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnUnenroll.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnUnenroll.Depth = 0;
            this.btnUnenroll.HighEmphasis = true;
            this.btnUnenroll.Icon = null;
            this.btnUnenroll.Location = new System.Drawing.Point(20, 160);
            this.btnUnenroll.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnUnenroll.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnUnenroll.Name = "btnUnenroll";
            this.btnUnenroll.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnUnenroll.Size = new System.Drawing.Size(135, 36);
            this.btnUnenroll.TabIndex = 3;
            this.btnUnenroll.Text = "Remove";
            this.btnUnenroll.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnUnenroll.UseAccentColor = false;
            this.btnUnenroll.UseVisualStyleBackColor = true;
            // 
            // txtEnrollSearch
            // 
            this.txtEnrollSearch.AnimateReadOnly = false;
            this.txtEnrollSearch.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.txtEnrollSearch.CharacterCasing = System.Windows.Forms.CharacterCasing.Normal;
            this.txtEnrollSearch.Depth = 0;
            this.txtEnrollSearch.Font = new System.Drawing.Font("Roboto", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.txtEnrollSearch.HideSelection = true;
            this.txtEnrollSearch.Hint = "Search by student or course";
            this.txtEnrollSearch.LeadingIcon = null;
            this.txtEnrollSearch.Location = new System.Drawing.Point(330, 20);
            this.txtEnrollSearch.MaxLength = 32767;
            this.txtEnrollSearch.MouseState = MaterialSkin.MouseState.OUT;
            this.txtEnrollSearch.Name = "txtEnrollSearch";
            this.txtEnrollSearch.PasswordChar = '\0';
            this.txtEnrollSearch.PrefixSuffixText = null;
            this.txtEnrollSearch.ReadOnly = false;
            this.txtEnrollSearch.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.txtEnrollSearch.SelectedText = "";
            this.txtEnrollSearch.SelectionLength = 0;
            this.txtEnrollSearch.SelectionStart = 0;
            this.txtEnrollSearch.ShortcutsEnabled = true;
            this.txtEnrollSearch.Size = new System.Drawing.Size(640, 48);
            this.txtEnrollSearch.TabIndex = 4;
            this.txtEnrollSearch.TabStop = false;
            this.txtEnrollSearch.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.txtEnrollSearch.TrailingIcon = null;
            this.txtEnrollSearch.UseSystemPasswordChar = false;
            // 
            // gridEnrollments
            // 
            this.gridEnrollments.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridEnrollments.Location = new System.Drawing.Point(330, 80);
            this.gridEnrollments.Name = "gridEnrollments";
            this.gridEnrollments.Size = new System.Drawing.Size(640, 450);
            this.gridEnrollments.TabIndex = 5;
            // 
            // cmbReportType
            // 
            this.cmbReportType.AutoResize = false;
            this.cmbReportType.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.cmbReportType.Depth = 0;
            this.cmbReportType.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawVariable;
            this.cmbReportType.DropDownHeight = 174;
            this.cmbReportType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbReportType.DropDownWidth = 121;
            this.cmbReportType.Font = new System.Drawing.Font("Roboto Medium", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.cmbReportType.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.cmbReportType.FormattingEnabled = true;
            this.cmbReportType.Hint = "Select Report";
            this.cmbReportType.IntegralHeight = false;
            this.cmbReportType.ItemHeight = 43;
            this.cmbReportType.Location = new System.Drawing.Point(20, 20);
            this.cmbReportType.MaxDropDownItems = 4;
            this.cmbReportType.MouseState = MaterialSkin.MouseState.OUT;
            this.cmbReportType.Name = "cmbReportType";
            this.cmbReportType.Size = new System.Drawing.Size(280, 49);
            this.cmbReportType.StartIndex = 0;
            this.cmbReportType.TabIndex = 0;
            // 
            // cmbReportItem
            // 
            this.cmbReportItem.AutoResize = false;
            this.cmbReportItem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.cmbReportItem.Depth = 0;
            this.cmbReportItem.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawVariable;
            this.cmbReportItem.DropDownHeight = 174;
            this.cmbReportItem.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbReportItem.DropDownWidth = 121;
            this.cmbReportItem.Font = new System.Drawing.Font("Roboto Medium", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.cmbReportItem.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.cmbReportItem.FormattingEnabled = true;
            this.cmbReportItem.Hint = "Select Student or Course";
            this.cmbReportItem.IntegralHeight = false;
            this.cmbReportItem.ItemHeight = 43;
            this.cmbReportItem.Location = new System.Drawing.Point(20, 85);
            this.cmbReportItem.MaxDropDownItems = 4;
            this.cmbReportItem.MouseState = MaterialSkin.MouseState.OUT;
            this.cmbReportItem.Name = "cmbReportItem";
            this.cmbReportItem.Size = new System.Drawing.Size(280, 49);
            this.cmbReportItem.StartIndex = 0;
            this.cmbReportItem.TabIndex = 1;
            // 
            // btnShowReport
            // 
            this.btnShowReport.AutoSize = false;
            this.btnShowReport.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnShowReport.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnShowReport.Depth = 0;
            this.btnShowReport.HighEmphasis = true;
            this.btnShowReport.Icon = null;
            this.btnShowReport.Location = new System.Drawing.Point(20, 160);
            this.btnShowReport.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnShowReport.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnShowReport.Name = "btnShowReport";
            this.btnShowReport.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnShowReport.Size = new System.Drawing.Size(280, 36);
            this.btnShowReport.TabIndex = 2;
            this.btnShowReport.Text = "Show Report";
            this.btnShowReport.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnShowReport.UseAccentColor = false;
            this.btnShowReport.UseVisualStyleBackColor = true;
            // 
            // btnExportReport
            // 
            this.btnExportReport.AutoSize = false;
            this.btnExportReport.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnExportReport.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.btnExportReport.Depth = 0;
            this.btnExportReport.HighEmphasis = true;
            this.btnExportReport.Icon = null;
            this.btnExportReport.Location = new System.Drawing.Point(20, 210);
            this.btnExportReport.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnExportReport.MouseState = MaterialSkin.MouseState.HOVER;
            this.btnExportReport.Name = "btnExportReport";
            this.btnExportReport.NoAccentTextColor = System.Drawing.Color.Empty;
            this.btnExportReport.Size = new System.Drawing.Size(280, 36);
            this.btnExportReport.TabIndex = 3;
            this.btnExportReport.Text = "Export CSV";
            this.btnExportReport.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.btnExportReport.UseAccentColor = false;
            this.btnExportReport.UseVisualStyleBackColor = true;
            // 
            // lblReportInfo
            // 
            this.lblReportInfo.AutoSize = true;
            this.lblReportInfo.Depth = 0;
            this.lblReportInfo.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblReportInfo.Location = new System.Drawing.Point(330, 20);
            this.lblReportInfo.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblReportInfo.Name = "lblReportInfo";
            this.lblReportInfo.Size = new System.Drawing.Size(142, 19);
            this.lblReportInfo.TabIndex = 4;
            this.lblReportInfo.Text = "No report shown yet";
            // 
            // gridReport
            // 
            this.gridReport.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridReport.Location = new System.Drawing.Point(330, 20);
            this.gridReport.Name = "gridReport";
            this.gridReport.Size = new System.Drawing.Size(640, 510);
            this.gridReport.TabIndex = 5;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1000, 650);
            this.Controls.Add(this.TabMain);
            this.Controls.Add(this.TabSelector);
            this.Name = "Form1";
            this.Text = "Form1";
            this.TabMain.ResumeLayout(false);
            this.pageStudents.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridStudents)).EndInit();
            this.pageCourses.ResumeLayout(false);
            this.pageEnrollment.ResumeLayout(false);
            this.pageReports.ResumeLayout(false);
            this.pageReports.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridCourses)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridEnrollments)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridReport)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private MaterialSkin.Controls.MaterialTabSelector TabSelector;
        private MaterialSkin.Controls.MaterialTabControl TabMain;
        private System.Windows.Forms.TabPage pageStudents;
        private System.Windows.Forms.TabPage pageCourses;
        private System.Windows.Forms.TabPage pageEnrollment;
        private System.Windows.Forms.TabPage pageReports;
        private MaterialSkin.Controls.MaterialTextBox2 txtEmail;
        private MaterialSkin.Controls.MaterialTextBox2 txtPhone;
        private MaterialSkin.Controls.MaterialTextBox2 txtDepartment;
        private MaterialSkin.Controls.MaterialTextBox2 txtLastName;
        private MaterialSkin.Controls.MaterialTextBox2 txtFirstName;
        private MaterialSkin.Controls.MaterialTextBox2 txtNumber;
        private MaterialSkin.Controls.MaterialButton btnClear;
        private MaterialSkin.Controls.MaterialButton btnDelete;
        private MaterialSkin.Controls.MaterialButton btnUpdate;
        private MaterialSkin.Controls.MaterialButton btnAdd;
        private System.Windows.Forms.DataGridView gridStudents;
        private MaterialSkin.Controls.MaterialTextBox2 txtSearch;
        private MaterialSkin.Controls.MaterialTextBox2 txtCourseCode;
        private MaterialSkin.Controls.MaterialTextBox2 materialTextBox21;
        private MaterialSkin.Controls.MaterialButton btnCourseClear;
        private MaterialSkin.Controls.MaterialButton btnCourseDelete;
        private MaterialSkin.Controls.MaterialButton btnCourseUpdate;
        private MaterialSkin.Controls.MaterialButton btnCourseAdd;
        private MaterialSkin.Controls.MaterialTextBox2 txtSemester;
        private MaterialSkin.Controls.MaterialTextBox2 txtCredits;
        private MaterialSkin.Controls.MaterialTextBox2 txtCourseName;
        private System.Windows.Forms.DataGridView gridCourses;
        private System.Windows.Forms.DataGridView dataGridView1;
        private MaterialSkin.Controls.MaterialTextBox2 txtCourseSearch;
        private MaterialSkin.Controls.MaterialComboBox cmbCourse;
        private MaterialSkin.Controls.MaterialComboBox cmbStudent;
        private MaterialSkin.Controls.MaterialTextBox2 txtEnrollSearch;
        private MaterialSkin.Controls.MaterialButton btnUnenroll;
        private MaterialSkin.Controls.MaterialButton btnEnroll;
        private System.Windows.Forms.DataGridView gridEnrollments;
        private System.Windows.Forms.DataGridView gridReport;
        private MaterialSkin.Controls.MaterialLabel lblReportInfo;
        private MaterialSkin.Controls.MaterialButton btnExportReport;
        private MaterialSkin.Controls.MaterialButton btnShowReport;
        private MaterialSkin.Controls.MaterialComboBox cmbReportItem;
        private MaterialSkin.Controls.MaterialComboBox cmbReportType;
    }
}

