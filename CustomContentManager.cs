using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Media;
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
        private bool missingContentWarned = false;
        private string manifestPath;

        public CustomContentManager()
        {
            InitializeComponent();
            pizzaDogImage.Image?.RotateFlip(RotateFlipType.Rotate180FlipY); // Why is there no option for this in the editor??
            manifestPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Custom Content/mods.manifest.json");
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
            ModList newModList = new ModList();
            foreach (TreeNode node in enabledModsTree.Nodes)
            {
                newModList.enabled.Add(node.Text);
            }
            foreach (TreeNode node in disabledModsTree.Nodes)
            {
                newModList.disabled.Add(node.Text);
            }

            string modsJson = JsonSerializer.Serialize(newModList);
            File.WriteAllText(manifestPath, modsJson);

            modifiedModsList = false;
            MessageBox.Show("Mods manifest successfully saved!", "Manifest Save", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void EnableNode(TreeNode node)
        {
            modifiedModsList = true;

            disabledModsTree.Nodes.Remove(node);
            disabledModsTree.SelectedNode = null; // To prevent multi-clicking
            enabledModsTree.Nodes.Add(node);
            enabledModsTree.SelectedNode = node;
        }

        private void DisableNode(TreeNode node)
        {
            modifiedModsList = true;

            enabledModsTree.Nodes.Remove(node);
            enabledModsTree.SelectedNode = null; // To prevent multi-clicking
            disabledModsTree.Nodes.Add(node);
            disabledModsTree.SelectedNode = node;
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

            if (loadedMods == null) return;

            // This basically gets all the json files except the manifest file
            var modFiles = Directory.GetFiles(contentPath, "*.json")
                .Where(file => !Path.GetFileName(file)
                .Equals("mods.manifest.json", StringComparison.OrdinalIgnoreCase))
                .Select(Path.GetFileNameWithoutExtension)
                .ToList();

            // Add mods not currently in the manifest
            foreach (string mod in modFiles)
            {
                if (!loadedMods.enabled.Contains(mod) && !loadedMods.disabled.Contains(mod))
                {
                    loadedMods.disabled.Add(mod);
                }
            }

            var removedMods = loadedMods.enabled
                .Concat(loadedMods.disabled)
                .Where(mod => !modFiles.Contains(mod))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();

            // Delete mods that are in the manifest, but not the folder
            loadedMods.enabled.RemoveAll(mod => !modFiles.Contains(mod));
            loadedMods.disabled.RemoveAll(mod => !modFiles.Contains(mod));

            if (removedMods.Count > 0 && !missingContentWarned)
            {
                modifiedModsList = true; // Removing missing files should request a save when exiting
                missingContentWarned = true; // Supress warnings when reloading
                MessageBox.Show($"The following custom content was removed from the manifest because their files could not be found:\n\n{string.Join(", ", removedMods)}", "Missing Content", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
        }

        private void enableButton_Click(object sender, EventArgs e)
        {
            TreeNode? node = disabledModsTree.SelectedNode;
            if (node == null)
            {
                SystemSounds.Exclamation.Play();
                return;
            }

            EnableNode(node);
        }

        private void disableButton_Click(object sender, EventArgs e)
        {
            TreeNode? node = enabledModsTree.SelectedNode;
            if (node == null)
            {
                SystemSounds.Exclamation.Play();
                return;
            }

            DisableNode(node);
        }

        private void refreshButton_Click(object sender, EventArgs e)
        {
            // Warn if modifiedModList is true
            ReloadModsList();
        }

        private void enabledModsTree_NodeMouseDoubleClick(object sender, TreeNodeMouseClickEventArgs e)
        {
            TreeNode? node = enabledModsTree.SelectedNode;
            DisableNode(node); // "But... but... but couldn't this be null??" asks the compiler. NO. How would you double click on a node that doesn't exist??
        }

        private void disabledModsTree_NodeMouseDoubleClick(object sender, TreeNodeMouseClickEventArgs e)
        {
            TreeNode? node = disabledModsTree.SelectedNode;
            EnableNode(node);
        }

        private void exitButton_Click(object sender, EventArgs e)
        {
            if (modifiedModsList)
            {
                DialogResult modifiedWarn = MessageBox.Show("You have unsaved changes to your mod manifest.\nSave before exiting?", "Exiting Editor", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Warning);
                if (modifiedWarn == DialogResult.Yes)
                {
                    UpdateModManifest();
                }
                else if (modifiedWarn == DialogResult.Cancel)
                {
                    return;
                }
            }

            Close();
        }

        private void saveButton_Click(object sender, EventArgs e) => UpdateModManifest();
    }
}
