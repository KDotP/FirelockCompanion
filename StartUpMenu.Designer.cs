namespace FirelockCompanion
{
    partial class StartUpMenu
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(StartUpMenu));
            titleLabel = new Label();
            newArmyButton = new Button();
            loadEditButton = new Button();
            loadPlayButton = new Button();
            label1 = new Label();
            verboseCheckbox = new CheckBox();
            label2 = new Label();
            versionLabel = new Label();
            versionControlLinkLabel = new Label();
            modManagerButton = new Button();
            pictureBox1 = new PictureBox();
            button1 = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // titleLabel
            // 
            titleLabel.Anchor = AnchorStyles.None;
            titleLabel.Font = new Font("Bombardier", 35.9999962F, FontStyle.Regular, GraphicsUnit.Point, 0);
            titleLabel.Location = new Point(35, 9);
            titleLabel.Name = "titleLabel";
            titleLabel.Size = new Size(396, 51);
            titleLabel.TabIndex = 0;
            titleLabel.Text = "Firelock Companion";
            // 
            // newArmyButton
            // 
            newArmyButton.Anchor = AnchorStyles.None;
            newArmyButton.Location = new Point(29, 61);
            newArmyButton.Name = "newArmyButton";
            newArmyButton.Size = new Size(110, 31);
            newArmyButton.TabIndex = 1;
            newArmyButton.Text = "New Army";
            newArmyButton.UseVisualStyleBackColor = true;
            newArmyButton.Click += newArmyButton_Click;
            // 
            // loadEditButton
            // 
            loadEditButton.Anchor = AnchorStyles.None;
            loadEditButton.Location = new Point(176, 61);
            loadEditButton.Name = "loadEditButton";
            loadEditButton.Size = new Size(110, 31);
            loadEditButton.TabIndex = 2;
            loadEditButton.Text = "Load and Edit";
            loadEditButton.UseVisualStyleBackColor = true;
            loadEditButton.Click += loadEditButton_Click;
            // 
            // loadPlayButton
            // 
            loadPlayButton.Anchor = AnchorStyles.None;
            loadPlayButton.Location = new Point(323, 61);
            loadPlayButton.Name = "loadPlayButton";
            loadPlayButton.Size = new Size(110, 31);
            loadPlayButton.TabIndex = 3;
            loadPlayButton.Text = "Load and Play";
            loadPlayButton.UseVisualStyleBackColor = true;
            loadPlayButton.Click += loadPlayButton_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe UI", 9.75F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.Location = new Point(3, 261);
            label1.Name = "label1";
            label1.Size = new Size(112, 34);
            label1.TabIndex = 5;
            label1.Text = "Firelock 198X\r\nby Drekfort M.D.C.";
            // 
            // verboseCheckbox
            // 
            verboseCheckbox.AutoSize = true;
            verboseCheckbox.Location = new Point(401, 279);
            verboseCheckbox.Name = "verboseCheckbox";
            verboseCheckbox.Size = new Size(15, 14);
            verboseCheckbox.TabIndex = 6;
            verboseCheckbox.UseVisualStyleBackColor = true;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(360, 261);
            label2.Name = "label2";
            label2.Size = new Size(88, 15);
            label2.TabIndex = 7;
            label2.Text = "Beginner Mode";
            // 
            // versionLabel
            // 
            versionLabel.Location = new Point(360, 210);
            versionLabel.Name = "versionLabel";
            versionLabel.Size = new Size(88, 18);
            versionLabel.TabIndex = 8;
            versionLabel.Text = "Version Check";
            versionLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // versionControlLinkLabel
            // 
            versionControlLinkLabel.Location = new Point(346, 226);
            versionControlLinkLabel.Name = "versionControlLinkLabel";
            versionControlLinkLabel.Size = new Size(114, 18);
            versionControlLinkLabel.TabIndex = 9;
            versionControlLinkLabel.Text = "Checking...";
            versionControlLinkLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // modManagerButton
            // 
            modManagerButton.Anchor = AnchorStyles.Bottom;
            modManagerButton.AutoSize = true;
            modManagerButton.BackColor = Color.Transparent;
            modManagerButton.Location = new Point(148, 279);
            modManagerButton.Name = "modManagerButton";
            modManagerButton.Size = new Size(162, 25);
            modManagerButton.TabIndex = 10;
            modManagerButton.Text = "Mod Manager (NA Loaded)";
            modManagerButton.UseVisualStyleBackColor = false;
            modManagerButton.Click += modManagerButton_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.BackgroundImageLayout = ImageLayout.None;
            pictureBox1.Image = Properties.Resources.thatdog;
            pictureBox1.InitialImage = (Image)resources.GetObject("pictureBox1.InitialImage");
            pictureBox1.Location = new Point(26, 92);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(369, 223);
            pictureBox1.TabIndex = 4;
            pictureBox1.TabStop = false;
            // 
            // button1
            // 
            button1.BackColor = SystemColors.ActiveCaption;
            button1.Location = new Point(437, 2);
            button1.Name = "button1";
            button1.Size = new Size(20, 23);
            button1.TabIndex = 11;
            button1.Text = "?";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // StartUpMenu
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(460, 304);
            Controls.Add(button1);
            Controls.Add(modManagerButton);
            Controls.Add(versionControlLinkLabel);
            Controls.Add(versionLabel);
            Controls.Add(label2);
            Controls.Add(verboseCheckbox);
            Controls.Add(label1);
            Controls.Add(pictureBox1);
            Controls.Add(loadPlayButton);
            Controls.Add(loadEditButton);
            Controls.Add(newArmyButton);
            Controls.Add(titleLabel);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            Name = "StartUpMenu";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Firelock Companion Menu";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label titleLabel;
        private Button newArmyButton;
        private Button loadEditButton;
        private Button loadPlayButton;
        private Label label1;
        private CheckBox verboseCheckbox;
        private Label label2;
        private Label versionLabel;
        private Label versionControlLinkLabel;
        private Button modManagerButton;
        private PictureBox pictureBox1;
        private Button button1;
    }
}