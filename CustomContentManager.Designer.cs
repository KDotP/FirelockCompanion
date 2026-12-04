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
            saveButton = new Button();
            exitButton = new Button();
            label3 = new Label();
            label2 = new Label();
            refreshButton = new Button();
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
            enabledModsTree.NodeMouseDoubleClick += enabledModsTree_NodeMouseDoubleClick;
            // 
            // disabledModsTree
            // 
            disabledModsTree.Location = new Point(12, 217);
            disabledModsTree.Name = "disabledModsTree";
            disabledModsTree.Size = new Size(523, 168);
            disabledModsTree.TabIndex = 2;
            disabledModsTree.NodeMouseDoubleClick += disabledModsTree_NodeMouseDoubleClick;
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
            splitContainer1.Panel1.Controls.Add(saveButton);
            splitContainer1.Panel1.Controls.Add(exitButton);
            splitContainer1.Panel1.Controls.Add(label3);
            // 
            // splitContainer1.Panel2
            // 
            splitContainer1.Panel2.Controls.Add(label2);
            splitContainer1.Panel2.Controls.Add(refreshButton);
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
            // saveButton
            // 
            saveButton.Location = new Point(469, -1);
            saveButton.Name = "saveButton";
            saveButton.Size = new Size(75, 23);
            saveButton.TabIndex = 4;
            saveButton.Text = "🖫 Save";
            saveButton.UseVisualStyleBackColor = true;
            saveButton.Click += saveButton_Click;
            // 
            // exitButton
            // 
            exitButton.Location = new Point(-1, -1);
            exitButton.Name = "exitButton";
            exitButton.Size = new Size(68, 23);
            exitButton.TabIndex = 3;
            exitButton.Text = "🢠 Exit";
            exitButton.UseVisualStyleBackColor = true;
            exitButton.Click += exitButton_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            label3.Location = new Point(181, -1);
            label3.Name = "label3";
            label3.Size = new Size(198, 21);
            label3.TabIndex = 2;
            label3.Text = "Custom Content Manager";
            label3.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Underline, GraphicsUnit.Point, 0);
            label2.Location = new Point(237, 199);
            label2.Name = "label2";
            label2.Size = new Size(70, 21);
            label2.TabIndex = 5;
            label2.Text = "Disabled";
            label2.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // refreshButton
            // 
            refreshButton.Location = new Point(235, 168);
            refreshButton.Name = "refreshButton";
            refreshButton.Size = new Size(75, 23);
            refreshButton.TabIndex = 0;
            refreshButton.Text = "↻ Refresh";
            refreshButton.UseVisualStyleBackColor = true;
            refreshButton.Click += refreshButton_Click;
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
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Custom Content Manager";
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
        private Button refreshButton;
        private Label label1;
        private Label label2;
        private PictureBox pizzaDogImage;
        private Label label3;
        private Button exitButton;
        private Button saveButton;
    }
}