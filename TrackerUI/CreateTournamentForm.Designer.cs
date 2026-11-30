namespace TrackerUI
{
    partial class CreateTournamentForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CreateTournamentForm));
            headerLabel = new Label();
            tournamentNameValue = new TextBox();
            tournamentNameLable = new Label();
            entreeFeeValue = new TextBox();
            entreeFeeLable = new Label();
            selectTeamDropdown = new ComboBox();
            selectTeamLable = new Label();
            createNewTeam = new LinkLabel();
            addTeamButton = new Button();
            createPrizeButton = new Button();
            tournamentPlayersListBox = new ListBox();
            tournamentPlayersLabel = new Label();
            deleteSelectedPlayersButton = new Button();
            prizesLabel = new Label();
            prizesListBox = new ListBox();
            deleteSelectedPrizeButton = new Button();
            createTournamentButton = new Button();
            SuspendLayout();
            // 
            // headerLabel
            // 
            headerLabel.AutoSize = true;
            headerLabel.Font = new Font("Segoe UI Light", 28.2F, FontStyle.Regular, GraphicsUnit.Point);
            headerLabel.ForeColor = Color.FromArgb(51, 153, 255);
            headerLabel.Location = new Point(56, 30);
            headerLabel.Name = "headerLabel";
            headerLabel.Size = new Size(403, 62);
            headerLabel.TabIndex = 1;
            headerLabel.Text = "Create Tournament";
            // 
            // tournamentNameValue
            // 
            tournamentNameValue.Location = new Point(56, 180);
            tournamentNameValue.Name = "tournamentNameValue";
            tournamentNameValue.Size = new Size(349, 43);
            tournamentNameValue.TabIndex = 7;
            // 
            // tournamentNameLable
            // 
            tournamentNameLable.AutoSize = true;
            tournamentNameLable.Font = new Font("Segoe UI Light", 19.8000011F, FontStyle.Regular, GraphicsUnit.Point);
            tournamentNameLable.ForeColor = Color.FromArgb(51, 153, 255);
            tournamentNameLable.Location = new Point(56, 119);
            tournamentNameLable.Name = "tournamentNameLable";
            tournamentNameLable.Size = new Size(283, 46);
            tournamentNameLable.TabIndex = 6;
            tournamentNameLable.Text = "Tournament Name";
            // 
            // entreeFeeValue
            // 
            entreeFeeValue.Location = new Point(247, 244);
            entreeFeeValue.Name = "entreeFeeValue";
            entreeFeeValue.Size = new Size(158, 43);
            entreeFeeValue.TabIndex = 9;
            entreeFeeValue.Text = "0";
            // 
            // entreeFeeLable
            // 
            entreeFeeLable.AutoSize = true;
            entreeFeeLable.Font = new Font("Segoe UI Light", 19.8000011F, FontStyle.Regular, GraphicsUnit.Point);
            entreeFeeLable.ForeColor = Color.FromArgb(51, 153, 255);
            entreeFeeLable.Location = new Point(56, 241);
            entreeFeeLable.Name = "entreeFeeLable";
            entreeFeeLable.Size = new Size(168, 46);
            entreeFeeLable.TabIndex = 8;
            entreeFeeLable.Text = "Entree Fee";
            // 
            // selectTeamDropdown
            // 
            selectTeamDropdown.FormattingEnabled = true;
            selectTeamDropdown.Location = new Point(56, 379);
            selectTeamDropdown.Name = "selectTeamDropdown";
            selectTeamDropdown.Size = new Size(349, 45);
            selectTeamDropdown.TabIndex = 11;
            // 
            // selectTeamLable
            // 
            selectTeamLable.AutoSize = true;
            selectTeamLable.Font = new Font("Segoe UI Light", 19.8000011F, FontStyle.Regular, GraphicsUnit.Point);
            selectTeamLable.ForeColor = Color.FromArgb(51, 153, 255);
            selectTeamLable.Location = new Point(56, 315);
            selectTeamLable.Name = "selectTeamLable";
            selectTeamLable.Size = new Size(186, 46);
            selectTeamLable.TabIndex = 10;
            selectTeamLable.Text = "Select Team";
            // 
            // createNewTeam
            // 
            createNewTeam.AutoSize = true;
            createNewTeam.Location = new Point(264, 321);
            createNewTeam.Name = "createNewTeam";
            createNewTeam.Size = new Size(152, 38);
            createNewTeam.TabIndex = 12;
            createNewTeam.TabStop = true;
            createNewTeam.Text = "create new";
            // 
            // addTeamButton
            // 
            addTeamButton.FlatAppearance.BorderColor = Color.Silver;
            addTeamButton.FlatAppearance.MouseDownBackColor = Color.FromArgb(102, 102, 102);
            addTeamButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(242, 242, 242);
            addTeamButton.FlatStyle = FlatStyle.Flat;
            addTeamButton.Font = new Font("Segoe UI Semibold", 16.2F, FontStyle.Bold, GraphicsUnit.Point);
            addTeamButton.ForeColor = Color.FromArgb(51, 153, 255);
            addTeamButton.Location = new Point(152, 446);
            addTeamButton.Name = "addTeamButton";
            addTeamButton.Size = new Size(187, 46);
            addTeamButton.TabIndex = 13;
            addTeamButton.Text = "Add Team";
            addTeamButton.UseVisualStyleBackColor = true;
            // 
            // createPrizeButton
            // 
            createPrizeButton.FlatAppearance.BorderColor = Color.Silver;
            createPrizeButton.FlatAppearance.MouseDownBackColor = Color.FromArgb(102, 102, 102);
            createPrizeButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(242, 242, 242);
            createPrizeButton.FlatStyle = FlatStyle.Flat;
            createPrizeButton.Font = new Font("Segoe UI Semibold", 16.2F, FontStyle.Bold, GraphicsUnit.Point);
            createPrizeButton.ForeColor = Color.FromArgb(51, 153, 255);
            createPrizeButton.Location = new Point(152, 527);
            createPrizeButton.Name = "createPrizeButton";
            createPrizeButton.Size = new Size(187, 46);
            createPrizeButton.TabIndex = 14;
            createPrizeButton.Text = "Create Prize";
            createPrizeButton.UseVisualStyleBackColor = true;
            // 
            // tournamentPlayersListBox
            // 
            tournamentPlayersListBox.BorderStyle = BorderStyle.FixedSingle;
            tournamentPlayersListBox.FormattingEnabled = true;
            tournamentPlayersListBox.ItemHeight = 37;
            tournamentPlayersListBox.Location = new Point(557, 90);
            tournamentPlayersListBox.Name = "tournamentPlayersListBox";
            tournamentPlayersListBox.Size = new Size(493, 224);
            tournamentPlayersListBox.TabIndex = 15;
            // 
            // tournamentPlayersLabel
            // 
            tournamentPlayersLabel.AutoSize = true;
            tournamentPlayersLabel.Font = new Font("Segoe UI Light", 19.8000011F, FontStyle.Regular, GraphicsUnit.Point);
            tournamentPlayersLabel.ForeColor = Color.FromArgb(51, 153, 255);
            tournamentPlayersLabel.Location = new Point(557, 29);
            tournamentPlayersLabel.Name = "tournamentPlayersLabel";
            tournamentPlayersLabel.Size = new Size(235, 46);
            tournamentPlayersLabel.TabIndex = 6;
            tournamentPlayersLabel.Text = "Teams / Players";
            // 
            // deleteSelectedPlayersButton
            // 
            deleteSelectedPlayersButton.FlatAppearance.BorderColor = Color.Silver;
            deleteSelectedPlayersButton.FlatAppearance.MouseDownBackColor = Color.FromArgb(102, 102, 102);
            deleteSelectedPlayersButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(242, 242, 242);
            deleteSelectedPlayersButton.FlatStyle = FlatStyle.Flat;
            deleteSelectedPlayersButton.Font = new Font("Segoe UI Semibold", 16.2F, FontStyle.Bold, GraphicsUnit.Point);
            deleteSelectedPlayersButton.ForeColor = Color.FromArgb(51, 153, 255);
            deleteSelectedPlayersButton.Location = new Point(1079, 154);
            deleteSelectedPlayersButton.Name = "deleteSelectedPlayersButton";
            deleteSelectedPlayersButton.Size = new Size(163, 97);
            deleteSelectedPlayersButton.TabIndex = 16;
            deleteSelectedPlayersButton.Text = "Deleted Selected";
            deleteSelectedPlayersButton.UseVisualStyleBackColor = true;
            // 
            // prizesLabel
            // 
            prizesLabel.AutoSize = true;
            prizesLabel.Font = new Font("Segoe UI Light", 19.8000011F, FontStyle.Regular, GraphicsUnit.Point);
            prizesLabel.ForeColor = Color.FromArgb(51, 153, 255);
            prizesLabel.Location = new Point(557, 352);
            prizesLabel.Name = "prizesLabel";
            prizesLabel.Size = new Size(235, 46);
            prizesLabel.TabIndex = 6;
            prizesLabel.Text = "Teams / Players";
            // 
            // prizesListBox
            // 
            prizesListBox.BorderStyle = BorderStyle.FixedSingle;
            prizesListBox.FormattingEnabled = true;
            prizesListBox.ItemHeight = 37;
            prizesListBox.Location = new Point(557, 413);
            prizesListBox.Name = "prizesListBox";
            prizesListBox.Size = new Size(493, 224);
            prizesListBox.TabIndex = 15;
            // 
            // deleteSelectedPrizeButton
            // 
            deleteSelectedPrizeButton.FlatAppearance.BorderColor = Color.Silver;
            deleteSelectedPrizeButton.FlatAppearance.MouseDownBackColor = Color.FromArgb(102, 102, 102);
            deleteSelectedPrizeButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(242, 242, 242);
            deleteSelectedPrizeButton.FlatStyle = FlatStyle.Flat;
            deleteSelectedPrizeButton.Font = new Font("Segoe UI Semibold", 16.2F, FontStyle.Bold, GraphicsUnit.Point);
            deleteSelectedPrizeButton.ForeColor = Color.FromArgb(51, 153, 255);
            deleteSelectedPrizeButton.Location = new Point(1079, 478);
            deleteSelectedPrizeButton.Name = "deleteSelectedPrizeButton";
            deleteSelectedPrizeButton.Size = new Size(163, 95);
            deleteSelectedPrizeButton.TabIndex = 16;
            deleteSelectedPrizeButton.Text = "Delete Selected";
            deleteSelectedPrizeButton.UseVisualStyleBackColor = true;
            // 
            // createTournamentButton
            // 
            createTournamentButton.FlatAppearance.BorderColor = Color.Silver;
            createTournamentButton.FlatAppearance.MouseDownBackColor = Color.FromArgb(102, 102, 102);
            createTournamentButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(242, 242, 242);
            createTournamentButton.FlatStyle = FlatStyle.Flat;
            createTournamentButton.Font = new Font("Segoe UI Semibold", 16.2F, FontStyle.Bold, GraphicsUnit.Point);
            createTournamentButton.ForeColor = Color.FromArgb(51, 153, 255);
            createTournamentButton.Location = new Point(435, 717);
            createTournamentButton.Name = "createTournamentButton";
            createTournamentButton.Size = new Size(357, 46);
            createTournamentButton.TabIndex = 14;
            createTournamentButton.Text = "Create Tournament";
            createTournamentButton.UseVisualStyleBackColor = true;
            // 
            // CreateTournamentForm
            // 
            AutoScaleDimensions = new SizeF(15F, 37F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1282, 853);
            Controls.Add(deleteSelectedPrizeButton);
            Controls.Add(deleteSelectedPlayersButton);
            Controls.Add(prizesListBox);
            Controls.Add(tournamentPlayersListBox);
            Controls.Add(createTournamentButton);
            Controls.Add(createPrizeButton);
            Controls.Add(addTeamButton);
            Controls.Add(createNewTeam);
            Controls.Add(selectTeamDropdown);
            Controls.Add(selectTeamLable);
            Controls.Add(entreeFeeValue);
            Controls.Add(entreeFeeLable);
            Controls.Add(prizesLabel);
            Controls.Add(tournamentNameValue);
            Controls.Add(tournamentPlayersLabel);
            Controls.Add(tournamentNameLable);
            Controls.Add(headerLabel);
            Font = new Font("Segoe UI", 16.2F, FontStyle.Regular, GraphicsUnit.Point);
            ForeColor = Color.White;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(6, 6, 6, 6);
            Name = "CreateTournamentForm";
            Text = "Create Tournament";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label headerLabel;
        private TextBox tournamentNameValue;
        private Label tournamentNameLable;
        private TextBox entreeFeeValue;
        private Label entreeFeeLable;
        private ComboBox selectTeamDropdown;
        private Label selectTeamLable;
        private LinkLabel createNewTeam;
        private Button addTeamButton;
        private Button createPrizeButton;
        private ListBox tournamentPlayersListBox;
        private Label tournamentPlayersLabel;
        private Button deleteSelectedPlayersButton;
        private Label prizesLabel;
        private ListBox prizesListBox;
        private Button deleteSelectedPrizeButton;
        private Button createTournamentButton;
    }
}