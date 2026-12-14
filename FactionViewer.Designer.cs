namespace FirelockCompanion
{
    partial class FactionViewer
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FactionViewer));
            splitContainer1 = new SplitContainer();
            factionSelectComboBox = new ComboBox();
            splitContainer2 = new SplitContainer();
            factionArmyTree = new TreeView();
            detailsTextBox = new RichTextBox();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
            splitContainer1.Panel1.SuspendLayout();
            splitContainer1.Panel2.SuspendLayout();
            splitContainer1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer2).BeginInit();
            splitContainer2.Panel1.SuspendLayout();
            splitContainer2.Panel2.SuspendLayout();
            splitContainer2.SuspendLayout();
            SuspendLayout();
            // 
            // splitContainer1
            // 
            splitContainer1.Dock = DockStyle.Fill;
            splitContainer1.FixedPanel = FixedPanel.Panel1;
            splitContainer1.IsSplitterFixed = true;
            splitContainer1.Location = new Point(0, 0);
            splitContainer1.Name = "splitContainer1";
            splitContainer1.Orientation = Orientation.Horizontal;
            // 
            // splitContainer1.Panel1
            // 
            splitContainer1.Panel1.Controls.Add(factionSelectComboBox);
            splitContainer1.Panel1MinSize = 23;
            // 
            // splitContainer1.Panel2
            // 
            splitContainer1.Panel2.Controls.Add(splitContainer2);
            splitContainer1.Size = new Size(488, 637);
            splitContainer1.SplitterDistance = 25;
            splitContainer1.TabIndex = 0;
            // 
            // factionSelectComboBox
            // 
            factionSelectComboBox.Dock = DockStyle.Fill;
            factionSelectComboBox.FormattingEnabled = true;
            factionSelectComboBox.Location = new Point(0, 0);
            factionSelectComboBox.Name = "factionSelectComboBox";
            factionSelectComboBox.Size = new Size(488, 23);
            factionSelectComboBox.TabIndex = 0;
            factionSelectComboBox.SelectedIndexChanged += factionSelectComboBox_SelectedIndexChanged;
            // 
            // splitContainer2
            // 
            splitContainer2.Dock = DockStyle.Fill;
            splitContainer2.Location = new Point(0, 0);
            splitContainer2.Name = "splitContainer2";
            splitContainer2.Orientation = Orientation.Horizontal;
            // 
            // splitContainer2.Panel1
            // 
            splitContainer2.Panel1.Controls.Add(factionArmyTree);
            // 
            // splitContainer2.Panel2
            // 
            splitContainer2.Panel2.Controls.Add(detailsTextBox);
            splitContainer2.Size = new Size(488, 608);
            splitContainer2.SplitterDistance = 291;
            splitContainer2.TabIndex = 0;
            // 
            // factionArmyTree
            // 
            factionArmyTree.BackColor = SystemColors.Control;
            factionArmyTree.Dock = DockStyle.Fill;
            factionArmyTree.Location = new Point(0, 0);
            factionArmyTree.Name = "factionArmyTree";
            factionArmyTree.Size = new Size(488, 291);
            factionArmyTree.TabIndex = 1;
            factionArmyTree.AfterSelect += factionArmyTree_AfterSelect;
            // 
            // detailsTextBox
            // 
            detailsTextBox.BackColor = SystemColors.ControlLight;
            detailsTextBox.BorderStyle = BorderStyle.FixedSingle;
            detailsTextBox.Dock = DockStyle.Fill;
            detailsTextBox.Location = new Point(0, 0);
            detailsTextBox.Name = "detailsTextBox";
            detailsTextBox.ReadOnly = true;
            detailsTextBox.ScrollBars = RichTextBoxScrollBars.Vertical;
            detailsTextBox.Size = new Size(488, 313);
            detailsTextBox.TabIndex = 1;
            detailsTextBox.Text = "Unit/Keyword info will show up here!";
            // 
            // FactionViewer
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(488, 637);
            Controls.Add(splitContainer1);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FactionViewer";
            ShowInTaskbar = false;
            Text = "Unit Browser";
            splitContainer1.Panel1.ResumeLayout(false);
            splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
            splitContainer1.ResumeLayout(false);
            splitContainer2.Panel1.ResumeLayout(false);
            splitContainer2.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer2).EndInit();
            splitContainer2.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private SplitContainer splitContainer1;
        private SplitContainer splitContainer2;
        private ComboBox factionSelectComboBox;
        private TreeView factionArmyTree;
        private RichTextBox detailsTextBox;
    }
}