namespace TrackerUI
{
    partial class CreateTeamForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CreateTeamForm));
            teamNameValue = new TextBox();
            teamNameLable = new Label();
            headerLabel = new Label();
            addTeamButton = new Button();
            selectTeamDropdown = new ComboBox();
            selectTeamMemberLable = new Label();
            addNewMembersGroupBox = new GroupBox();
            PhoneNoTextBox = new TextBox();
            createMemberButton = new Button();
            lastNameValue = new TextBox();
            emailTextBox = new TextBox();
            firstNameValue = new TextBox();
            phoneNoLabel = new Label();
            emailLabel = new Label();
            lastNameLabel = new Label();
            firstNameLable = new Label();
            teamMembersListBox = new ListBox();
            deleteSelectedMemberButton = new Button();
            createTeamButton = new Button();
            addNewMembersGroupBox.SuspendLayout();
            SuspendLayout();
            // 
            // teamNameValue
            // 
            teamNameValue.Location = new Point(25, 152);
            teamNameValue.Name = "teamNameValue";
            teamNameValue.Size = new Size(506, 43);
            teamNameValue.TabIndex = 10;
            // 
            // teamNameLable
            // 
            teamNameLable.AutoSize = true;
            teamNameLable.Font = new Font("Segoe UI Light", 19.8000011F, FontStyle.Regular, GraphicsUnit.Point);
            teamNameLable.ForeColor = Color.FromArgb(51, 153, 255);
            teamNameLable.Location = new Point(25, 91);
            teamNameLable.Name = "teamNameLable";
            teamNameLable.Size = new Size(189, 46);
            teamNameLable.TabIndex = 9;
            teamNameLable.Text = "Team Name";
            // 
            // headerLabel
            // 
            headerLabel.AutoSize = true;
            headerLabel.Font = new Font("Segoe UI Light", 28.2F, FontStyle.Regular, GraphicsUnit.Point);
            headerLabel.ForeColor = Color.FromArgb(51, 153, 255);
            headerLabel.Location = new Point(25, 9);
            headerLabel.Name = "headerLabel";
            headerLabel.Size = new Size(272, 62);
            headerLabel.TabIndex = 8;
            headerLabel.Text = "Create Team";
            // 
            // addTeamButton
            // 
            addTeamButton.FlatAppearance.BorderColor = Color.Silver;
            addTeamButton.FlatAppearance.MouseDownBackColor = Color.FromArgb(102, 102, 102);
            addTeamButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(242, 242, 242);
            addTeamButton.FlatStyle = FlatStyle.Flat;
            addTeamButton.Font = new Font("Segoe UI Semibold", 16.2F, FontStyle.Bold, GraphicsUnit.Point);
            addTeamButton.ForeColor = Color.FromArgb(51, 153, 255);
            addTeamButton.Location = new Point(134, 366);
            addTeamButton.Name = "addTeamButton";
            addTeamButton.Size = new Size(209, 51);
            addTeamButton.TabIndex = 18;
            addTeamButton.Text = "Add Team";
            addTeamButton.UseVisualStyleBackColor = true;
            // 
            // selectTeamDropdown
            // 
            selectTeamDropdown.FormattingEnabled = true;
            selectTeamDropdown.Location = new Point(28, 291);
            selectTeamDropdown.Name = "selectTeamDropdown";
            selectTeamDropdown.Size = new Size(506, 45);
            selectTeamDropdown.TabIndex = 16;
            // 
            // selectTeamMemberLable
            // 
            selectTeamMemberLable.AutoSize = true;
            selectTeamMemberLable.Font = new Font("Segoe UI Light", 19.8000011F, FontStyle.Regular, GraphicsUnit.Point);
            selectTeamMemberLable.ForeColor = Color.FromArgb(51, 153, 255);
            selectTeamMemberLable.Location = new Point(28, 224);
            selectTeamMemberLable.Name = "selectTeamMemberLable";
            selectTeamMemberLable.Size = new Size(315, 46);
            selectTeamMemberLable.TabIndex = 15;
            selectTeamMemberLable.Text = "Select Team Member";
            // 
            // addNewMembersGroupBox
            // 
            addNewMembersGroupBox.Controls.Add(PhoneNoTextBox);
            addNewMembersGroupBox.Controls.Add(createMemberButton);
            addNewMembersGroupBox.Controls.Add(lastNameValue);
            addNewMembersGroupBox.Controls.Add(emailTextBox);
            addNewMembersGroupBox.Controls.Add(firstNameValue);
            addNewMembersGroupBox.Controls.Add(phoneNoLabel);
            addNewMembersGroupBox.Controls.Add(emailLabel);
            addNewMembersGroupBox.Controls.Add(lastNameLabel);
            addNewMembersGroupBox.Controls.Add(firstNameLable);
            addNewMembersGroupBox.ForeColor = Color.FromArgb(51, 153, 255);
            addNewMembersGroupBox.Location = new Point(25, 460);
            addNewMembersGroupBox.Name = "addNewMembersGroupBox";
            addNewMembersGroupBox.Size = new Size(766, 410);
            addNewMembersGroupBox.TabIndex = 19;
            addNewMembersGroupBox.TabStop = false;
            addNewMembersGroupBox.Text = "Add New Members";
            // 
            // PhoneNoTextBox
            // 
            PhoneNoTextBox.Location = new Point(212, 266);
            PhoneNoTextBox.Name = "PhoneNoTextBox";
            PhoneNoTextBox.Size = new Size(294, 43);
            PhoneNoTextBox.TabIndex = 7;
            // 
            // createMemberButton
            // 
            createMemberButton.FlatAppearance.BorderColor = Color.Silver;
            createMemberButton.FlatAppearance.MouseDownBackColor = Color.FromArgb(102, 102, 102);
            createMemberButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(242, 242, 242);
            createMemberButton.FlatStyle = FlatStyle.Flat;
            createMemberButton.Font = new Font("Segoe UI Semibold", 16.2F, FontStyle.Bold, GraphicsUnit.Point);
            createMemberButton.ForeColor = Color.FromArgb(51, 153, 255);
            createMemberButton.Location = new Point(212, 346);
            createMemberButton.Name = "createMemberButton";
            createMemberButton.Size = new Size(294, 51);
            createMemberButton.TabIndex = 18;
            createMemberButton.Text = "Create Member";
            createMemberButton.UseVisualStyleBackColor = true;
            // 
            // lastNameValue
            // 
            lastNameValue.Location = new Point(212, 132);
            lastNameValue.Name = "lastNameValue";
            lastNameValue.Size = new Size(294, 43);
            lastNameValue.TabIndex = 7;
            // 
            // emailTextBox
            // 
            emailTextBox.Location = new Point(212, 202);
            emailTextBox.Name = "emailTextBox";
            emailTextBox.Size = new Size(294, 43);
            emailTextBox.TabIndex = 7;
            // 
            // firstNameValue
            // 
            firstNameValue.Location = new Point(212, 68);
            firstNameValue.Name = "firstNameValue";
            firstNameValue.Size = new Size(294, 43);
            firstNameValue.TabIndex = 7;
            // 
            // phoneNoLabel
            // 
            phoneNoLabel.AutoSize = true;
            phoneNoLabel.Font = new Font("Segoe UI Light", 19.8000011F, FontStyle.Regular, GraphicsUnit.Point);
            phoneNoLabel.ForeColor = Color.FromArgb(51, 153, 255);
            phoneNoLabel.Location = new Point(34, 263);
            phoneNoLabel.Name = "phoneNoLabel";
            phoneNoLabel.Size = new Size(110, 46);
            phoneNoLabel.TabIndex = 6;
            phoneNoLabel.Text = "Phone";
            // 
            // emailLabel
            // 
            emailLabel.AutoSize = true;
            emailLabel.Font = new Font("Segoe UI Light", 19.8000011F, FontStyle.Regular, GraphicsUnit.Point);
            emailLabel.ForeColor = Color.FromArgb(51, 153, 255);
            emailLabel.Location = new Point(34, 199);
            emailLabel.Name = "emailLabel";
            emailLabel.Size = new Size(96, 46);
            emailLabel.TabIndex = 6;
            emailLabel.Text = "Email";
            // 
            // lastNameLabel
            // 
            lastNameLabel.AutoSize = true;
            lastNameLabel.Font = new Font("Segoe UI Light", 19.8000011F, FontStyle.Regular, GraphicsUnit.Point);
            lastNameLabel.ForeColor = Color.FromArgb(51, 153, 255);
            lastNameLabel.Location = new Point(34, 129);
            lastNameLabel.Name = "lastNameLabel";
            lastNameLabel.Size = new Size(171, 46);
            lastNameLabel.TabIndex = 6;
            lastNameLabel.Text = "Last Name";
            // 
            // firstNameLable
            // 
            firstNameLable.AutoSize = true;
            firstNameLable.Font = new Font("Segoe UI Light", 19.8000011F, FontStyle.Regular, GraphicsUnit.Point);
            firstNameLable.ForeColor = Color.FromArgb(51, 153, 255);
            firstNameLable.Location = new Point(34, 65);
            firstNameLable.Name = "firstNameLable";
            firstNameLable.Size = new Size(172, 46);
            firstNameLable.TabIndex = 6;
            firstNameLable.Text = "First Name";
            // 
            // teamMembersListBox
            // 
            teamMembersListBox.BorderStyle = BorderStyle.FixedSingle;
            teamMembersListBox.FormattingEnabled = true;
            teamMembersListBox.ItemHeight = 37;
            teamMembersListBox.Location = new Point(860, 91);
            teamMembersListBox.Name = "teamMembersListBox";
            teamMembersListBox.Size = new Size(507, 779);
            teamMembersListBox.TabIndex = 20;
            // 
            // deleteSelectedMemberButton
            // 
            deleteSelectedMemberButton.FlatAppearance.BorderColor = Color.Silver;
            deleteSelectedMemberButton.FlatAppearance.MouseDownBackColor = Color.FromArgb(102, 102, 102);
            deleteSelectedMemberButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(242, 242, 242);
            deleteSelectedMemberButton.FlatStyle = FlatStyle.Flat;
            deleteSelectedMemberButton.Font = new Font("Segoe UI Semibold", 16.2F, FontStyle.Bold, GraphicsUnit.Point);
            deleteSelectedMemberButton.ForeColor = Color.FromArgb(51, 153, 255);
            deleteSelectedMemberButton.Location = new Point(1390, 427);
            deleteSelectedMemberButton.Name = "deleteSelectedMemberButton";
            deleteSelectedMemberButton.Size = new Size(163, 97);
            deleteSelectedMemberButton.TabIndex = 21;
            deleteSelectedMemberButton.Text = "Deleted Member";
            deleteSelectedMemberButton.UseVisualStyleBackColor = true;
            deleteSelectedMemberButton.Click += deleteSelectedMemberButton_Click;
            // 
            // createTeamButton
            // 
            createTeamButton.FlatAppearance.BorderColor = Color.Silver;
            createTeamButton.FlatAppearance.MouseDownBackColor = Color.FromArgb(102, 102, 102);
            createTeamButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(242, 242, 242);
            createTeamButton.FlatStyle = FlatStyle.Flat;
            createTeamButton.Font = new Font("Segoe UI Semibold", 16.2F, FontStyle.Bold, GraphicsUnit.Point);
            createTeamButton.ForeColor = Color.FromArgb(51, 153, 255);
            createTeamButton.Location = new Point(610, 929);
            createTeamButton.Name = "createTeamButton";
            createTeamButton.Size = new Size(294, 51);
            createTeamButton.TabIndex = 18;
            createTeamButton.Text = "Create Team";
            createTeamButton.UseVisualStyleBackColor = true;
            // 
            // CreateTeamForm
            // 
            AutoScaleDimensions = new SizeF(15F, 37F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1582, 1046);
            Controls.Add(deleteSelectedMemberButton);
            Controls.Add(createTeamButton);
            Controls.Add(teamMembersListBox);
            Controls.Add(addNewMembersGroupBox);
            Controls.Add(addTeamButton);
            Controls.Add(selectTeamDropdown);
            Controls.Add(selectTeamMemberLable);
            Controls.Add(teamNameValue);
            Controls.Add(teamNameLable);
            Controls.Add(headerLabel);
            Font = new Font("Segoe UI", 16.2F, FontStyle.Regular, GraphicsUnit.Point);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(6);
            Name = "CreateTeamForm";
            Text = "Create Team ";
            addNewMembersGroupBox.ResumeLayout(false);
            addNewMembersGroupBox.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox teamNameValue;
        private Label teamNameLable;
        private Label headerLabel;
        private Button createPrizeButton;
        private Button addTeamButton;
        private LinkLabel createNewTeam;
        private ComboBox selectTeamDropdown;
        private Label selectTeamMemberLable;
        private GroupBox addNewMembersGroupBox;
        private TextBox PhoneNoTextBox;
        private TextBox lastNameValue;
        private TextBox emailTextBox;
        private TextBox firstNameValue;
        private Label phoneNoLabel;
        private Label emailLabel;
        private Label lastNameLabel;
        private Label firstNameLable;
        private Button createMemberButton;
        private ListBox teamMembersListBox;
        private Button deleteSelectedMemberButton;
        private Button createTeamButton;
    }
}