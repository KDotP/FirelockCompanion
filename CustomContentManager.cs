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
        // For those reading the git changes for some reason:
        // Congrats! You get to see the process!
        // I try to make new commits at least weekly so there's a clear heartbeat to the project
        // That said, I'm hoping to get this done tonight
        // So multiple commits in one night looks better, right?

        private class ModList
        {
            public List<string> enabled { get; set; } = new List<string>();
            public List<string> disabled { get; set; } = new List<string>();
        }

        private ModList loadedMods;

        public CustomContentManager()
        {
            InitializeComponent();
            pizzaDogImage.Image?.RotateFlip(RotateFlipType.Rotate180FlipX); // Why is there no option for this in the editor??
        }

        // Additional to do: change the text color of selected mod in each field since highlights vanish when focus is lost
        // Maybe only change text when tree is deselected using treeview.leave

        private void PopulateCustomContent()
        {
            // Display the names of enabled mods in enabledModsTree and disabled mods in disabledModsTree
        }

        private void LoadModManifest()
        {
            // Load mods.manifest.json from \Custom Content
            // Bind info to ModList loadedMods
        }

        private void UpdateModManifest()
        {
            // Whenever a mod is enabled or disabled, update the mods.manifest.json file to reflect changes
        }

        private void ToggleMod()
        {
            // Pass in a mod (string?) and move it to whichever ModList category it's not currently in
            // Maybe keep enable and disable seperate? Since there are two different buttons
            // Maybe pass true/false instead and update to that
        }

        public static void LoadUnloadedMods()
        {
            // Get all .json files in \Custom Content with the exception of mods.manifest.json
            // Create a list, check if each mod is contained in the enabled or disabled lists of loadedMods
            // For any mods not in loadedMods, add to disabled
        }

        private void enableButton_Click(object sender, EventArgs e)
        {
            // Get currently selected mod in disabledModsTree and move it to enabled
            // Ensure not null
        }

        private void disableButton_Click(object sender, EventArgs e)
        {
            // See able but disable
        }
    }
}
