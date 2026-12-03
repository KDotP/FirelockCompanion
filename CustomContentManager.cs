using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FirelockCompanion
{
    public partial class CustomContentManager : Form
    {
        private class ModList
        {
            public List<string> enabled { get; set; } = new List<string>();
            public List<string> disabled { get; set; } = new List<string>();
        }

        private ModList loadedMods;
        private bool modifiedModsList = false;

        public CustomContentManager()
        {
            InitializeComponent();
            pizzaDogImage.Image?.RotateFlip(RotateFlipType.Rotate180FlipY); // Why is there no option for this in the editor??
            ReloadModsList();
        }

        // Additional to do: change the text color of selected mod in each field since highlights vanish when focus is lost
        // Maybe only change text when tree is deselected using treeview.leave

        private async void ReloadModsList()
        {
            enabledModsTree.Nodes.Clear();
            disabledModsTree.Nodes.Clear();
            // Check for errors here due to loading delay
            await Task.Delay(25); // I found that in testing, no delay made the design look unresponsive. This way, it's clear a reload was preformed
            LoadModManifest();
            LoadUnloadedMods();
            PopulateCustomContent();
        }

        private void LoadModManifest()
        {
            // Load mods.manifest.json from \Custom Content
            // Bind info to ModList loadedMods
            // To do: verify all listed mods exist in the folder, removing ones that do not exist
            string manifestPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Custom Content/mods.manifest.json");
            if (!File.Exists(manifestPath))
            {
                MessageBox.Show($"mods.manifest.json file not found", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            string json = File.ReadAllText(manifestPath);
            loadedMods = JsonSerializer.Deserialize<ModList>(json);
        }

        private void PopulateCustomContent()
        {
            // Display the names of enabled mods in enabledModsTree and disabled mods in disabledModsTree
            modifiedModsList = false; // Change this when user changes 
            if (loadedMods == null) return;

            foreach (var mod in loadedMods.enabled)
            {
                enabledModsTree.Nodes.Add(mod);
            }
            foreach (var mod in loadedMods.disabled)
            {
                disabledModsTree.Nodes.Add(mod);
            }
        }

        private void UpdateModManifest()
        {
            // Before restarting app, update the mods.manifest.json file to reflect changes
            // To do: add "Apply & Restart" button and "Quit" button
        }

        private void ToggleMod()
        {
            // Pass in a mod (string?) and move it to whichever ModList category it's not currently in
            // Maybe keep enable and disable seperate? Since there are two different buttons
            // Maybe pass true/false instead and update to that
        }

        public void LoadUnloadedMods()
        {
            // Get all .json files in \Custom Content with the exception of mods.manifest.json
            // Create a list, check if each mod is contained in the enabled or disabled lists of loadedMods
            // For any mods not in loadedMods, add to disabled
            string contentPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Custom Content");

            if (!Directory.Exists(contentPath))
            {
                MessageBox.Show($"Custom Content folder not found", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // This basically gets all the json files except the manifest file
            var modFiles = Directory.GetFiles(contentPath, "*.json")
                .Where(file => !Path.GetFileName(file) 
                .Equals("mods.manifest.json", StringComparison.OrdinalIgnoreCase))
                .Select(Path.GetFileNameWithoutExtension)
                .ToList();

            // Check each mod against the loaded manifest
            foreach (string mod in modFiles)
            {
                if (!loadedMods.enabled.Contains(mod) && !loadedMods.disabled.Contains(mod))
                {
                   loadedMods.disabled.Add(mod);
                }
            }
        }

        private void enableButton_Click(object sender, EventArgs e)
        {
            // Get currently selected mod in disabledModsTree and move it to enabled
            // Ensure not null
            TreeNode? node = disabledModsTree.SelectedNode;
            if (node == null) return;

            disabledModsTree.Nodes.Remove(node);
            enabledModsTree.Nodes.Add(node);
            enabledModsTree.SelectedNode = node;
        }

        private void disableButton_Click(object sender, EventArgs e)
        {
            // See able but disable
            TreeNode? node = enabledModsTree.SelectedNode;
            if (node == null) return;

            enabledModsTree.Nodes.Remove(node);
            disabledModsTree.Nodes.Add(node);
            disabledModsTree.SelectedNode = node;
        }

        private void refreshButton_Click(object sender, EventArgs e)
        {
            // Warn if modifiedModList is true
            ReloadModsList();
        }
    }
}
