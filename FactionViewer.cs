using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FirelockCompanion
{
    public partial class FactionViewer : Form
    {
        public FactionViewer()
        {
            InitializeComponent();
            PopulateFactionComboBox();
            factionArmyTree.Nodes.Add("Select a faction.");
        }

        private void PopulateFactionComboBox()
        {
            factionSelectComboBox.Items.Clear();
            factionSelectComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            if (SharedData.gameData != null)
            {
                foreach (string factionName in SharedData.gameData.factions.Keys)
                {
                    factionSelectComboBox.Items.Add(factionName);
                }
            }
        }

        private void factionSelectComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (factionSelectComboBox.SelectedItem == null)
            {
                factionArmyTree.Nodes.Clear();
                detailsTextBox.Clear();
                return;
            }

            ArmyBuilder.PopulateAvailableUnits((string) factionSelectComboBox.SelectedItem, factionArmyTree);
            factionArmyTree.SelectedNode = factionArmyTree.Nodes[0]; // Scroll it up
            detailsTextBox.Text = "Unit/Keyword info will show up here!";
        }

        private void factionArmyTree_AfterSelect(object sender, TreeViewEventArgs e)
        {
            ArmyBuilder.ShowNodeDetails(e.Node, detailsTextBox); // I hope this works :)
        }
    }
}