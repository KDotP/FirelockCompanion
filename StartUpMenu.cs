using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Text;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FirelockCompanion
{
    public partial class StartUpMenu : Form
    {
        private PrivateFontCollection customFonts = new PrivateFontCollection();
        private Font titleFont;
        private bool versionControlEnabled = true;
        private string version = "0.0.0";
        private string availableVersion = "0.0.0";
        private bool useClasses = true;

        private enum VersionResult
        {
            UpToDate,
            Outdated,
            Failed
        }

        public StartUpMenu()
        {
            InitializeComponent();
            LoadConfig();
            LoadManifest();
            LoadModManifest();
            if (!versionControlEnabled)
            {
                versionLabel.Visible = false;
                versionControlLinkLabel.Visible = false;
            }
            else
            {
                VersionResult result = CheckVersion();
                SetVersionControlLink(result);
            }
            LoadTitleFont();
        }

        private void newArmyButton_Click(object sender, EventArgs e)
        {
            using (NewMenu popup = new NewMenu())
            {
                if (popup.ShowDialog() == DialogResult.OK)
                {
                    ArmyBuilder armyBuilder = new ArmyBuilder();
                    armyBuilder.Verbose = verboseCheckbox.Checked;
                    armyBuilder.SelectFaction(popup.SelectedFaction, popup.ArmyName, popup.SelectedPoints);
                    armyBuilder.useClasses = useClasses;

                    // Close if window closed, show menu if back is used
                    armyBuilder.FormClosed += (s, args) =>
                    {
                        if (armyBuilder.ReturnToMenu)
                        {
                            this.Show();
                        }
                        else
                        {
                            this.Close();
                        }
                    };
                    armyBuilder.Show(); // No idea why this is needed, but it's only needed for this call
                    this.Hide();
                }
            }
        }

        private void LoadTitleFont()
        {
            string fontPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources", "Bombardier-Regular.ttf");
            customFonts.AddFontFile(fontPath);
            titleFont = new Font(customFonts.Families[0], 36, FontStyle.Regular);
            titleLabel.Font = titleFont;
        }

        private void loadEditButton_Click(object sender, EventArgs e)
        {
            using (LoadAndEdit loadDialog = new LoadAndEdit())
            {
                if (loadDialog.ShowDialog() == DialogResult.OK)
                {
                    string fileToLoad = loadDialog.SelectedFilePath;

                    // Create the ArmyBuilder window
                    ArmyBuilder builderForm = new ArmyBuilder();

                    builderForm.Verbose = verboseCheckbox.Checked;

                    // Ensure all UI elements are shown
                    builderForm.Show();

                    // Push the data into the builder
                    builderForm.LoadArmyFromFile(fileToLoad);
                    builderForm.useClasses = useClasses;

                    this.Hide();
                    builderForm.FormClosed += (s, args) =>
                    {
                        if (builderForm.ReturnToMenu)
                        {
                            this.Show();
                        }
                        else
                        {
                            this.Close();
                        }
                    };
                }
            }
        }

        private void loadPlayButton_Click(object sender, EventArgs e)
        {
            using (LoadAndPlay loadDialog = new LoadAndPlay())
            {
                if (loadDialog.ShowDialog() == DialogResult.OK)
                {
                    string fileToLoad = loadDialog.SelectedFilePath;

                    // Create the PlayScreen window
                    PlayScreen playScreen = new PlayScreen();

                    playScreen.Verbose = verboseCheckbox.Checked;

                    // Ensure all UI elements are shown
                    playScreen.Show();

                    // Push the data into the builder
                    playScreen.LoadArmyFromFile(fileToLoad);

                    this.Hide();
                    playScreen.FormClosed += (s, args) =>
                    {
                        if (playScreen.ReturnToMenu)
                        {
                            this.Show();
                        }
                        else
                        {
                            this.Close();
                        }
                    };
                }
            }
        }

        private void LoadConfig()
        {
            string configPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources/config.json");
            if (File.Exists(configPath))
            {
                try
                {
                    string jsonContent = File.ReadAllText(configPath);
                    var configData = System.Text.Json.JsonSerializer.Deserialize<Dictionary<string, object>>(jsonContent);
                    if (configData == null) return;

                    versionControlEnabled = bool.Parse(configData["enable_version_control"].ToString()); // I imagine there's a better way to do this

                    // What if I were to also load other settings and pass them down to armybuilder and claim the app is loosely coupled?
                    // Delightfully devilish seymour
                    useClasses = bool.Parse(configData["use_official_roles"].ToString());
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error reading configuration: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void LoadManifest()
        {
            string manifestPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources/manifest.json");
            if (File.Exists(manifestPath))
            {
                try
                {
                    string jsonContent = File.ReadAllText(manifestPath);
                    var manifestData = System.Text.Json.JsonSerializer.Deserialize<Dictionary<string, object>>(jsonContent);
                    if (manifestData == null) return; // Did I really need this?
                    if (manifestData.ContainsKey("version"))
                    {
                        version = manifestData["version"].ToString();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error reading manifest: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            
        }

        private void LoadModManifest()
        {
            string modManifestPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Custom Content/mods.manifest.json");
            if (File.Exists(modManifestPath))
            {
                try
                {
                    string jsonContent = File.ReadAllText(modManifestPath);
                    var modManifestData = JsonDocument.Parse(jsonContent);
                    int modsLoaded = modManifestData.RootElement.GetProperty("enabled").GetArrayLength();
                    modManagerButton.Text = $"Mod Manager ({modsLoaded} Loaded)";
                }
                catch
                {
                    modManagerButton.Text = "Mod Manager (Error)";
                }
            }
            else
            {
                modManagerButton.Text = "Mod Manager (No Manifest)";
            }
        }

        private VersionResult CheckVersion()
        {
            try
            {
                string url = "https://api.github.com/repos/KDotP/FirelockCompanion/releases/latest";
                // I miss you WebClient, but you also sucked
                using var client = new HttpClient();
                client.DefaultRequestHeaders.Add("User-Agent", "FirelockCompanion");

                string jsonResponse = client.GetStringAsync(url).GetAwaiter().GetResult();

                using JsonDocument doc = JsonDocument.Parse(jsonResponse);

                string? latestVersion = doc.RootElement.GetProperty("tag_name").GetString();
                if (latestVersion == null)
                {
                    Console.WriteLine("Failed to retrieve the latest version from GitHub API.");
                    return VersionResult.Failed;
                }
                if (latestVersion == version)
                {
                    return VersionResult.UpToDate;
                }
                availableVersion = latestVersion;
                return VersionResult.Outdated;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
                return VersionResult.Failed;
            }
        }

        private void SetVersionControlLink(VersionResult result)
        {
            switch (result)
            {
                case VersionResult.UpToDate:
                    versionControlLinkLabel.Text = "Up to Date!";
                    versionControlLinkLabel.ForeColor = Color.Green;
                    break;
                case VersionResult.Outdated:
                    versionControlLinkLabel.Text = $"{availableVersion} Available!";
                    versionControlLinkLabel.ForeColor = Color.Red;
                    versionControlLinkLabel.Font = new Font(versionControlLinkLabel.Font, FontStyle.Underline);
                    versionControlLinkLabel.Click += VersionControlLinkLabel_Click;
                    break;
                case VersionResult.Failed:
                    versionControlLinkLabel.Text = "Check Failed";
                    versionControlLinkLabel.ForeColor = Color.Gray;
                    break;
            }
        }

        private void VersionControlLinkLabel_Click(object? sender, EventArgs e)
        {
            // Opens link in default browser
            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
            {
                FileName = "https://github.com/KDotP/FirelockCompanion/releases/latest",
                UseShellExecute = true
            });
        }

        private void modManagerButton_Click(object sender, EventArgs e)
        {
            CustomContentManager manager = new CustomContentManager();
            manager.Show();
            manager.FormClosed += (s, args) =>
            {
                LoadModManifest(); // Refresh the mod manifest when the manager closes
            };
        }
    }
}
