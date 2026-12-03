namespace FirelockCompanion
{
    partial class CustomContentManager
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CustomContentManager));
            hotDogImage = new PictureBox();
            enabledModsTree = new TreeView();
            disabledModsTree = new TreeView();
            enableButton = new Button();
            disableButton = new Button();
            splitContainer1 = new SplitContainer();
            titleTextbox = new TextBox();
            button3 = new Button();
            label2 = new Label();
            label1 = new Label();
            pizzaDogImage = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)hotDogImage).BeginInit();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
            splitContainer1.Panel1.SuspendLayout();
            splitContainer1.Panel2.SuspendLayout();
            splitContainer1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pizzaDogImage).BeginInit();
            SuspendLayout();
            // 
            // hotDogImage
            // 
            hotDogImage.Image = (Image)resources.GetObject("hotDogImage.Image");
            hotDogImage.Location = new Point(12, 167);
            hotDogImage.Name = "hotDogImage";
            hotDogImage.Size = new Size(69, 71);
            hotDogImage.SizeMode = PictureBoxSizeMode.Zoom;
            hotDogImage.TabIndex = 0;
            hotDogImage.TabStop = false;
            // 
            // enabledModsTree
            // 
            enabledModsTree.Location = new Point(12, 24);
            enabledModsTree.Name = "enabledModsTree";
            enabledModsTree.Size = new Size(523, 144);
            enabledModsTree.TabIndex = 1;
            // 
            // disabledModsTree
            // 
            disabledModsTree.Location = new Point(12, 217);
            disabledModsTree.Name = "disabledModsTree";
            disabledModsTree.Size = new Size(523, 168);
            disabledModsTree.TabIndex = 2;
            // 
            // enableButton
            // 
            enableButton.AutoSize = true;
            enableButton.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            enableButton.Location = new Point(169, 172);
            enableButton.Name = "enableButton";
            enableButton.Size = new Size(37, 40);
            enableButton.TabIndex = 3;
            enableButton.Text = " ↑";
            enableButton.TextAlign = ContentAlignment.TopCenter;
            enableButton.UseVisualStyleBackColor = true;
            enableButton.Click += enableButton_Click;
            // 
            // disableButton
            // 
            disableButton.AutoSize = true;
            disableButton.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            disableButton.Location = new Point(343, 172);
            disableButton.Name = "disableButton";
            disableButton.Size = new Size(37, 40);
            disableButton.TabIndex = 4;
            disableButton.Text = " ↓";
            disableButton.TextAlign = ContentAlignment.TopCenter;
            disableButton.UseVisualStyleBackColor = true;
            disableButton.Click += disableButton_Click;
            // 
            // splitContainer1
            // 
            splitContainer1.BorderStyle = BorderStyle.Fixed3D;
            splitContainer1.Dock = DockStyle.Fill;
            splitContainer1.Location = new Point(0, 0);
            splitContainer1.Name = "splitContainer1";
            splitContainer1.Orientation = Orientation.Horizontal;
            // 
            // splitContainer1.Panel1
            // 
            splitContainer1.Panel1.Controls.Add(titleTextbox);
            splitContainer1.Panel1.Controls.Add(button3);
            // 
            // splitContainer1.Panel2
            // 
            splitContainer1.Panel2.Controls.Add(label2);
            splitContainer1.Panel2.Controls.Add(label1);
            splitContainer1.Panel2.Controls.Add(enabledModsTree);
            splitContainer1.Panel2.Controls.Add(disableButton);
            splitContainer1.Panel2.Controls.Add(disabledModsTree);
            splitContainer1.Panel2.Controls.Add(enableButton);
            splitContainer1.Panel2.Controls.Add(hotDogImage);
            splitContainer1.Panel2.Controls.Add(pizzaDogImage);
            splitContainer1.Size = new Size(547, 424);
            splitContainer1.SplitterDistance = 25;
            splitContainer1.TabIndex = 5;
            // 
            // titleTextbox
            // 
            titleTextbox.Anchor = AnchorStyles.Top;
            titleTextbox.BackColor = SystemColors.Control;
            titleTextbox.BorderStyle = BorderStyle.None;
            titleTextbox.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            titleTextbox.Location = new Point(167, 0);
            titleTextbox.Name = "titleTextbox";
            titleTextbox.Size = new Size(211, 22);
            titleTextbox.TabIndex = 1;
            titleTextbox.Text = "Custom Content Manager";
            titleTextbox.TextAlign = HorizontalAlignment.Center;
            // 
            // button3
            // 
            button3.Location = new Point(469, -1);
            button3.Name = "button3";
            button3.Size = new Size(75, 23);
            button3.TabIndex = 0;
            button3.Text = "↻ Refresh";
            button3.UseVisualStyleBackColor = true;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Underline, GraphicsUnit.Point, 0);
            label2.Location = new Point(236, 199);
            label2.Name = "label2";
            label2.Size = new Size(70, 21);
            label2.TabIndex = 5;
            label2.Text = "Disabled";
            label2.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Underline, GraphicsUnit.Point, 0);
            label1.Location = new Point(239, 6);
            label1.Name = "label1";
            label1.Size = new Size(65, 21);
            label1.TabIndex = 5;
            label1.Text = "Enabled";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pizzaDogImage
            // 
            pizzaDogImage.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pizzaDogImage.Image = (Image)resources.GetObject("pizzaDogImage.Image");
            pizzaDogImage.Location = new Point(460, 164);
            pizzaDogImage.Name = "pizzaDogImage";
            pizzaDogImage.Size = new Size(75, 71);
            pizzaDogImage.SizeMode = PictureBoxSizeMode.Zoom;
            pizzaDogImage.TabIndex = 0;
            pizzaDogImage.TabStop = false;
            // 
            // CustomContentManager
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(547, 424);
            Controls.Add(splitContainer1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "CustomContentManager";
            Text = "CustomContentManager";
            ((System.ComponentModel.ISupportInitialize)hotDogImage).EndInit();
            splitContainer1.Panel1.ResumeLayout(false);
            splitContainer1.Panel1.PerformLayout();
            splitContainer1.Panel2.ResumeLayout(false);
            splitContainer1.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
            splitContainer1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pizzaDogImage).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private PictureBox hotDogImage;
        private TreeView enabledModsTree;
        private TreeView disabledModsTree;
        private Button enableButton;
        private Button disableButton;
        private SplitContainer splitContainer1;
        private TextBox titleTextbox;
        private Button button3;
        private Label label1;
        private Label label2;
        private PictureBox pizzaDogImage;
    }
}