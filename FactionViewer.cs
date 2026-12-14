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
        private bool Verbose = false;
        private GameData? gameData;
        private static readonly Regex ParamPattern = new(@"\s*\(.*\)\s*$");

        // All this work being redone, I feel like I should work on serializing more functions, but this already uses like 0 ram so eh
        private Dictionary<string, string> normalizedKeywords = new Dictionary<string, string>();
        private record KeywordInfo(string Keyword, string Description);

        public FactionViewer(GameData importData, bool verbose)
        {
            InitializeComponent();
            Verbose = verbose;
            gameData = importData;
            PopulateFactionComboBox();
        }

        private void PopulateFactionComboBox()
        {
            factionSelectComboBox.Items.Clear();
            factionSelectComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            if (gameData != null)
            {
                foreach (string factionName in gameData.factions.Keys)
                {
                    factionSelectComboBox.Items.Add(factionName);
                }
            }
        }

        private void factionSelectComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            
        }

        private void factionArmyTree_AfterSelect(object sender, TreeViewEventArgs e)
        {

        }
    }
}