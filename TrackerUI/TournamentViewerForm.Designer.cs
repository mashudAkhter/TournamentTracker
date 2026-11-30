namespace TrackerUI
{
    partial class TournamentViewerForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(TournamentViewerForm));
            headerLabel = new Label();
            tournamentName = new Label();
            roundLable = new Label();
            roundDropdown = new ComboBox();
            unplayedOnlyCheckbox = new CheckBox();
            matchupListBox = new ListBox();
            teamOneNameLable = new Label();
            teamOneScoreLable = new Label();
            teamOneScoreValue = new TextBox();
            teamTwoNameLable = new Label();
            teamTwoScoreLable = new Label();
            teamTwoScoreValue = new TextBox();
            versusLable = new Label();
            scoreButton = new Button();
            SuspendLayout();
            // 
            // headerLabel
            // 
            headerLabel.AutoSize = true;
            headerLabel.Font = new Font("Segoe UI Light", 28.2F, FontStyle.Regular, GraphicsUnit.Point);
            headerLabel.ForeColor = Color.FromArgb(51, 153, 255);
            headerLabel.Location = new Point(36, 23);
            headerLabel.Name = "headerLabel";
            headerLabel.Size = new Size(271, 62);
            headerLabel.TabIndex = 0;
            headerLabel.Text = "Tournament:";
            // 
            // tournamentName
            // 
            tournamentName.AutoSize = true;
            tournamentName.Font = new Font("Segoe UI Light", 28.2F, FontStyle.Regular, GraphicsUnit.Point);
            tournamentName.ForeColor = Color.FromArgb(51, 153, 255);
            tournamentName.Location = new Point(313, 23);
            tournamentName.Name = "tournamentName";
            tournamentName.Size = new Size(189, 62);
            tournamentName.TabIndex = 0;
            tournamentName.Text = "<none>";
            // 
            // roundLable
            // 
            roundLable.AutoSize = true;
            roundLable.Font = new Font("Segoe UI Light", 19.8000011F, FontStyle.Regular, GraphicsUnit.Point);
            roundLable.ForeColor = Color.FromArgb(51, 153, 255);
            roundLable.Location = new Point(36, 123);
            roundLable.Name = "roundLable";
            roundLable.Size = new Size(113, 46);
            roundLable.TabIndex = 1;
            roundLable.Text = "Round";
            // 
            // roundDropdown
            // 
            roundDropdown.FormattingEnabled = true;
            roundDropdown.Location = new Point(166, 126);
            roundDropdown.Name = "roundDropdown";
            roundDropdown.Size = new Size(363, 45);
            roundDropdown.TabIndex = 2;
            // 
            // unplayedOnlyCheckbox
            // 
            unplayedOnlyCheckbox.AutoSize = true;
            unplayedOnlyCheckbox.FlatStyle = FlatStyle.Flat;
            unplayedOnlyCheckbox.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Regular, GraphicsUnit.Point);
            unplayedOnlyCheckbox.ForeColor = Color.FromArgb(51, 153, 255);
            unplayedOnlyCheckbox.Location = new Point(166, 222);
            unplayedOnlyCheckbox.Name = "unplayedOnlyCheckbox";
            unplayedOnlyCheckbox.Size = new Size(257, 50);
            unplayedOnlyCheckbox.TabIndex = 3;
            unplayedOnlyCheckbox.Text = "Unplayed Only";
            unplayedOnlyCheckbox.UseVisualStyleBackColor = true;
            // 
            // matchupListBox
            // 
            matchupListBox.BorderStyle = BorderStyle.FixedSingle;
            matchupListBox.FormattingEnabled = true;
            matchupListBox.ItemHeight = 37;
            matchupListBox.Location = new Point(36, 339);
            matchupListBox.Name = "matchupListBox";
            matchupListBox.Size = new Size(493, 224);
            matchupListBox.TabIndex = 4;
            // 
            // teamOneNameLable
            // 
            teamOneNameLable.AutoSize = true;
            teamOneNameLable.Font = new Font("Segoe UI Light", 19.8000011F, FontStyle.Regular, GraphicsUnit.Point);
            teamOneNameLable.ForeColor = Color.FromArgb(51, 153, 255);
            teamOneNameLable.Location = new Point(671, 244);
            teamOneNameLable.Name = "teamOneNameLable";
            teamOneNameLable.Size = new Size(208, 46);
            teamOneNameLable.TabIndex = 1;
            teamOneNameLable.Text = "<Team One>";
            // 
            // teamOneScoreLable
            // 
            teamOneScoreLable.AutoSize = true;
            teamOneScoreLable.Font = new Font("Segoe UI Light", 19.8000011F, FontStyle.Regular, GraphicsUnit.Point);
            teamOneScoreLable.ForeColor = Color.FromArgb(51, 153, 255);
            teamOneScoreLable.Location = new Point(671, 309);
            teamOneScoreLable.Name = "teamOneScoreLable";
            teamOneScoreLable.Size = new Size(98, 46);
            teamOneScoreLable.TabIndex = 1;
            teamOneScoreLable.Text = "Score";
            // 
            // teamOneScoreValue
            // 
            teamOneScoreValue.Location = new Point(775, 312);
            teamOneScoreValue.Name = "teamOneScoreValue";
            teamOneScoreValue.Size = new Size(252, 43);
            teamOneScoreValue.TabIndex = 5;
            // 
            // teamTwoNameLable
            // 
            teamTwoNameLable.AutoSize = true;
            teamTwoNameLable.Font = new Font("Segoe UI Light", 19.8000011F, FontStyle.Regular, GraphicsUnit.Point);
            teamTwoNameLable.ForeColor = Color.FromArgb(51, 153, 255);
            teamTwoNameLable.Location = new Point(671, 441);
            teamTwoNameLable.Name = "teamTwoNameLable";
            teamTwoNameLable.Size = new Size(203, 46);
            teamTwoNameLable.TabIndex = 1;
            teamTwoNameLable.Text = "<Team Two>";
            // 
            // teamTwoScoreLable
            // 
            teamTwoScoreLable.AutoSize = true;
            teamTwoScoreLable.Font = new Font("Segoe UI Light", 19.8000011F, FontStyle.Regular, GraphicsUnit.Point);
            teamTwoScoreLable.ForeColor = Color.FromArgb(51, 153, 255);
            teamTwoScoreLable.Location = new Point(671, 506);
            teamTwoScoreLable.Name = "teamTwoScoreLable";
            teamTwoScoreLable.Size = new Size(98, 46);
            teamTwoScoreLable.TabIndex = 1;
            teamTwoScoreLable.Text = "Score";
            // 
            // teamTwoScoreValue
            // 
            teamTwoScoreValue.Location = new Point(775, 509);
            teamTwoScoreValue.Name = "teamTwoScoreValue";
            teamTwoScoreValue.Size = new Size(252, 43);
            teamTwoScoreValue.TabIndex = 5;
            // 
            // versusLable
            // 
            versusLable.AutoSize = true;
            versusLable.Font = new Font("Segoe UI Light", 19.8000011F, FontStyle.Regular, GraphicsUnit.Point);
            versusLable.ForeColor = Color.FromArgb(51, 153, 255);
            versusLable.Location = new Point(766, 378);
            versusLable.Name = "versusLable";
            versusLable.Size = new Size(85, 46);
            versusLable.TabIndex = 6;
            versusLable.Text = "-VS-";
            // 
            // scoreButton
            // 
            scoreButton.FlatAppearance.BorderColor = Color.Silver;
            scoreButton.FlatAppearance.MouseDownBackColor = Color.FromArgb(102, 102, 102);
            scoreButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(242, 242, 242);
            scoreButton.FlatStyle = FlatStyle.Flat;
            scoreButton.Font = new Font("Segoe UI Semibold", 16.2F, FontStyle.Bold, GraphicsUnit.Point);
            scoreButton.ForeColor = Color.FromArgb(51, 153, 255);
            scoreButton.Location = new Point(1071, 378);
            scoreButton.Name = "scoreButton";
            scoreButton.Size = new Size(163, 46);
            scoreButton.TabIndex = 7;
            scoreButton.Text = "Score";
            scoreButton.UseVisualStyleBackColor = true;
            // 
            // TournamentViewerForm
            // 
            AutoScaleDimensions = new SizeF(15F, 37F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1282, 853);
            Controls.Add(scoreButton);
            Controls.Add(versusLable);
            Controls.Add(teamTwoScoreValue);
            Controls.Add(teamOneScoreValue);
            Controls.Add(matchupListBox);
            Controls.Add(unplayedOnlyCheckbox);
            Controls.Add(teamTwoScoreLable);
            Controls.Add(roundDropdown);
            Controls.Add(teamTwoNameLable);
            Controls.Add(teamOneScoreLable);
            Controls.Add(teamOneNameLable);
            Controls.Add(roundLable);
            Controls.Add(tournamentName);
            Controls.Add(headerLabel);
            Font = new Font("Segoe UI", 16.2F, FontStyle.Regular, GraphicsUnit.Point);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(6);
            Name = "TournamentViewerForm";
            Text = "Tournament Viewer";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label headerLabel;
        private Label tournamentName;
        private Label roundLable;
        private ComboBox roundDropdown;
        private CheckBox unplayedOnlyCheckbox;
        private ListBox matchupListBox;
        private Label teamOneNameLable;
        private Label teamOneScoreLable;
        private TextBox teamOneScoreValue;
        private Label teamTwoNameLable;
        private Label teamTwoScoreLable;
        private TextBox teamTwoScoreValue;
        private Label versusLable;
        private Button scoreButton;
    }
}
