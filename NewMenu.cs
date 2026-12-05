using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FirelockCompanion
{
    public partial class NewMenu : Form
    {
        // These throw errors, so I just disabled the errors :)
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string SelectedFaction { get; private set; }
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string ArmyName { get; private set; }
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int SelectedPoints { get; private set; }

        // Needs both to properly compile I think idk I'm tired
        private class CustomFactions
        {
            public List<string> enabled { get; set; } = new List<string>();
            public List<string> disabled { get; set; } = new List<string>();
        }

        public NewMenu()
        {
            InitializeComponent();

            factionBox.DropDownStyle = ComboBoxStyle.DropDownList;

            PopulateComboBox();
        }

        private void PopulateComboBox()
        {
            try
            {
                string jsonString = System.IO.File.ReadAllText("Data.json");
                GameData data = System.Text.Json.JsonSerializer.Deserialize<GameData>(jsonString);

                // Custom content loader
                try
                {
                    string modManifestPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Custom Content/mods.manifest.json");
                    string json = File.ReadAllText(modManifestPath);
                    List<string> loadedMods = JsonSerializer.Deserialize<CustomFactions>(json).enabled;
                    foreach(string mod in loadedMods)
                    {
                        string modPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, $"Custom Content/{mod}.json");
                        string customString = System.IO.File.ReadAllText(modPath) ?? "null";
                        if (customString != "null")
                        {
                            GameData customData = System.Text.Json.JsonSerializer.Deserialize<GameData>(customString);
                            data.Merge(customData);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error loading custom content. Check Mod Manager.\n{ex.Message}", "Custom Content Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

                factionBox.Items.Clear();

                factionBox.Items.Add("Select a faction...");
                factionBox.SelectedIndex = 0;

                foreach (string factionName in data.factions.Keys)
                {
                    factionBox.Items.Add(factionName);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading factions: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void createButton_Click(object sender, EventArgs e)
        {
            string selectedFaction = factionBox.SelectedItem as string;
            if (string.IsNullOrEmpty(selectedFaction) || selectedFaction == "Select a faction...")
            {
                MessageBox.Show("Please select a faction before creating a new army.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (string.IsNullOrWhiteSpace(armyTextbox.Text))
            {
                MessageBox.Show("Give your army a name before creating it.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Save data as public
            SelectedFaction = selectedFaction;
            ArmyName = armyTextbox.Text.Trim();
            try
            {
                SelectedPoints = int.Parse(pointsBox.Text);
                if (SelectedPoints % 100 != 0)
                {
                    MessageBox.Show($"Army points must be a multiple of 100.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }
            catch
            {
                MessageBox.Show($"Army points cannot contain non-integers.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Mark the dialog as successful and close the popup
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void cancelButton_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}