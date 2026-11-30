namespace TrackerUI
{
    partial class CreatePrizeForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CreatePrizeForm));
            createPrizeLabel = new Label();
            placeNumberValue = new TextBox();
            placeNumberLable = new Label();
            placeNameLabel = new Label();
            placeNameValue = new TextBox();
            prizeAmountLabel = new Label();
            prizeAmountValue = new TextBox();
            prizePercentangeLabel = new Label();
            prizePercentangeValue = new TextBox();
            orLabel = new Label();
            createPrizeButton = new Button();
            SuspendLayout();
            // 
            // createPrizeLabel
            // 
            createPrizeLabel.AutoSize = true;
            createPrizeLabel.Font = new Font("Segoe UI Light", 28.2F, FontStyle.Regular, GraphicsUnit.Point);
            createPrizeLabel.ForeColor = Color.FromArgb(51, 153, 255);
            createPrizeLabel.Location = new Point(28, 18);
            createPrizeLabel.Name = "createPrizeLabel";
            createPrizeLabel.Size = new Size(267, 62);
            createPrizeLabel.TabIndex = 9;
            createPrizeLabel.Text = "Create Prize";
            // 
            // placeNumberValue
            // 
            placeNumberValue.Location = new Point(274, 105);
            placeNumberValue.Name = "placeNumberValue";
            placeNumberValue.Size = new Size(294, 43);
            placeNumberValue.TabIndex = 11;
            // 
            // placeNumberLable
            // 
            placeNumberLable.AutoSize = true;
            placeNumberLable.Font = new Font("Segoe UI Light", 19.8000011F, FontStyle.Regular, GraphicsUnit.Point);
            placeNumberLable.ForeColor = Color.FromArgb(51, 153, 255);
            placeNumberLable.Location = new Point(48, 102);
            placeNumberLable.Name = "placeNumberLable";
            placeNumberLable.Size = new Size(220, 46);
            placeNumberLable.TabIndex = 10;
            placeNumberLable.Text = "Place Number";
            // 
            // placeNameLabel
            // 
            placeNameLabel.AutoSize = true;
            placeNameLabel.Font = new Font("Segoe UI Light", 19.8000011F, FontStyle.Regular, GraphicsUnit.Point);
            placeNameLabel.ForeColor = Color.FromArgb(51, 153, 255);
            placeNameLabel.Location = new Point(48, 175);
            placeNameLabel.Name = "placeNameLabel";
            placeNameLabel.Size = new Size(189, 46);
            placeNameLabel.TabIndex = 10;
            placeNameLabel.Text = "Place Name";
            // 
            // placeNameValue
            // 
            placeNameValue.Location = new Point(274, 178);
            placeNameValue.Name = "placeNameValue";
            placeNameValue.Size = new Size(294, 43);
            placeNameValue.TabIndex = 11;
            // 
            // prizeAmountLabel
            // 
            prizeAmountLabel.AutoSize = true;
            prizeAmountLabel.Font = new Font("Segoe UI Light", 19.8000011F, FontStyle.Regular, GraphicsUnit.Point);
            prizeAmountLabel.ForeColor = Color.FromArgb(51, 153, 255);
            prizeAmountLabel.Location = new Point(48, 248);
            prizeAmountLabel.Name = "prizeAmountLabel";
            prizeAmountLabel.Size = new Size(212, 46);
            prizeAmountLabel.TabIndex = 10;
            prizeAmountLabel.Text = "Prize Amount";
            // 
            // prizeAmountValue
            // 
            prizeAmountValue.Location = new Point(274, 251);
            prizeAmountValue.Name = "prizeAmountValue";
            prizeAmountValue.Size = new Size(294, 43);
            prizeAmountValue.TabIndex = 11;
            prizeAmountValue.Text = "0";
            // 
            // prizePercentangeLabel
            // 
            prizePercentangeLabel.AutoSize = true;
            prizePercentangeLabel.Font = new Font("Segoe UI Light", 19.8000011F, FontStyle.Regular, GraphicsUnit.Point);
            prizePercentangeLabel.ForeColor = Color.FromArgb(51, 153, 255);
            prizePercentangeLabel.Location = new Point(48, 414);
            prizePercentangeLabel.Name = "prizePercentangeLabel";
            prizePercentangeLabel.Size = new Size(201, 46);
            prizePercentangeLabel.TabIndex = 10;
            prizePercentangeLabel.Text = "Prize Percent";
            // 
            // prizePercentangeValue
            // 
            prizePercentangeValue.Location = new Point(274, 417);
            prizePercentangeValue.Name = "prizePercentangeValue";
            prizePercentangeValue.Size = new Size(294, 43);
            prizePercentangeValue.TabIndex = 11;
            prizePercentangeValue.Text = "0";
            // 
            // orLabel
            // 
            orLabel.AutoSize = true;
            orLabel.Font = new Font("Segoe UI Light", 19.8000011F, FontStyle.Regular, GraphicsUnit.Point);
            orLabel.ForeColor = Color.FromArgb(51, 153, 255);
            orLabel.Location = new Point(176, 331);
            orLabel.Name = "orLabel";
            orLabel.Size = new Size(75, 46);
            orLabel.TabIndex = 10;
            orLabel.Text = "-or-";
            // 
            // createPrizeButton
            // 
            createPrizeButton.FlatAppearance.BorderColor = Color.Silver;
            createPrizeButton.FlatAppearance.MouseDownBackColor = Color.FromArgb(102, 102, 102);
            createPrizeButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(242, 242, 242);
            createPrizeButton.FlatStyle = FlatStyle.Flat;
            createPrizeButton.Font = new Font("Segoe UI Semibold", 16.2F, FontStyle.Bold, GraphicsUnit.Point);
            createPrizeButton.ForeColor = Color.FromArgb(51, 153, 255);
            createPrizeButton.Location = new Point(176, 523);
            createPrizeButton.Name = "createPrizeButton";
            createPrizeButton.Size = new Size(300, 81);
            createPrizeButton.TabIndex = 19;
            createPrizeButton.Text = "Create Prize";
            createPrizeButton.UseVisualStyleBackColor = true;
            createPrizeButton.Click += createPrizeButton_Click;
            // 
            // CreatePrizeForm
            // 
            AutoScaleDimensions = new SizeF(15F, 37F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(677, 815);
            Controls.Add(createPrizeButton);
            Controls.Add(prizePercentangeValue);
            Controls.Add(orLabel);
            Controls.Add(prizePercentangeLabel);
            Controls.Add(prizeAmountValue);
            Controls.Add(prizeAmountLabel);
            Controls.Add(placeNameValue);
            Controls.Add(placeNameLabel);
            Controls.Add(placeNumberValue);
            Controls.Add(placeNumberLable);
            Controls.Add(createPrizeLabel);
            Font = new Font("Segoe UI", 16.2F, FontStyle.Regular, GraphicsUnit.Point);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(6);
            Name = "CreatePrizeForm";
            Text = "Create Prize";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label createPrizeLabel;
        private TextBox placeNumberValue;
        private Label placeNumberLable;
        private Label placeNameLabel;
        private TextBox placeNameValue;
        private Label prizeAmountLabel;
        private TextBox prizeAmountValue;
        private Label prizePercentangeLabel;
        private TextBox prizePercentangeValue;
        private Label orLabel;
        private Button createPrizeButton;
    }
}