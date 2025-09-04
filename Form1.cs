using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Text;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Tomlyn;
using Tomlyn.Model;

namespace AFQM_GUI;

public partial class Form1 : Form
{
    private bool debugMode = false;
    private string? lastManifestPath = null;
    private string modsFolderPath = string.Empty;
    private HashSet<string> disabledModFolders = new HashSet<string>();

    private bool darkMode = false;
    private static PrivateFontCollection _privateFonts = new();
    private static Font? _xylomyloFont;
    private bool sessionPreviewLoaded = false;
    // Simplified top label (no marquee / rotation, static text only)
    private string marqueeBase = "a few quick mods"; // base phrase (loaded dynamically if file present)
    private string currentLTtext = "default"; // key used to select text from looptext.toml
    private System.Windows.Forms.Timer? marqueeTimer;
    private int marqueeSpeed = 2; // normal target speed
    private int marqueeFastSpeed = 35; // initial sweep target speed
    private bool marqueeDoingStartupSweep = true;
    private double marqueeVelocity = 0.01; // smoothed velocity
    private double marqueeFrictionFactor = 0.1; // easing factor (0..1)
    // Spacer between repeated marquee phrases (reduced to 3 spaces to fix large gap issue)
    private const string marqueeSpacer = "   //   ";
    private System.Windows.Forms.Timer? gameProcessTimer; // monitors external exe
    private bool gameWasRunning = false;

    static Form1()
    {
        try
        {
            var fontPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Xylomylo Free.ttf");
            if (File.Exists(fontPath))
            {
                _privateFonts.AddFontFile(fontPath);
                var fam = _privateFonts.Families.FirstOrDefault();
                if (fam != null)
                {
                    _xylomyloFont = new Font(fam, 9f, FontStyle.Regular, GraphicsUnit.Point);
                }
            }
        }
        catch { /* ignore font load errors */ }
    }

    public Form1()
    {
        InitializeComponent();
        buttonRun.Click += ButtonRun_Click;
        buttonSelectModsFolder.Click += ButtonSelectModsFolder_Click;
        buttonImportMods.Click += ButtonImportMods_Click;
    toggleDarkModeToolStripMenuItem.Click += ButtonToggleDarkMode_Click;
    selectGameFolderToolStripMenuItem.Click += SelectGameFolderToolStripMenuItem_Click;
    rerollAnimationToolStripMenuItem.Click += RerollAnimationToolStripMenuItem_Click;

    // Enable drag & drop for importing folders directly
    this.AllowDrop = true;
    this.DragEnter += Form1_DragEnter;
    this.DragDrop += Form1_DragDrop;
    dataGridViewModFolders.AllowDrop = true;
    dataGridViewModFolders.DragEnter += Form1_DragEnter;
    dataGridViewModFolders.DragDrop += Form1_DragDrop;
        // Ensure taskbar/window icon uses the same .ico as the executable.
        try
        {
            var iconPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "AFQMM.ico");
            if (File.Exists(iconPath))
            {
                using var tempIcon = new Icon(iconPath);
                this.Icon = (Icon)tempIcon.Clone(); // clone so we can dispose file handle
            }
            else
            {
                // Fallback: extract from exe (ApplicationIcon in .csproj)
                this.Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath) ?? this.Icon;
            }
        }
        catch { /* ignore and keep default */ }

        // Load dark mode from settings
        darkMode = Properties.Settings.Default.DarkModeEnabled;
        ApplyTheme();
        // Apply custom font (if loaded) across controls
        if (_xylomyloFont != null)
        {
            ApplyFontRecursive(this, _xylomyloFont);
        }
        // Override font size for manifest details label to 15pt
        try
        {
            if (_xylomyloFont != null)
            {
                labelModDetails.Font = new Font(_xylomyloFont.FontFamily, 15f, FontStyle.Regular, GraphicsUnit.Point);
            }
            else
            {
                labelModDetails.Font = new Font(labelModDetails.Font.FontFamily, 15f, labelModDetails.Font.Style, GraphicsUnit.Point);
            }
        }
        catch { /* ignore font assignment issues */ }

    // Choose a session preview GIF (knocktmm.gif or rendmm.gif)
    InitializeSessionPreview();
    // Set static title text at top
    if (labelLoopText != null)
        labelLoopText.Text = marqueeBase; // temporary until we build repeated string
    InitializeMovingTitle();
    InitializeGameProcessMonitor();

    // Load mods folder path from settings
        modsFolderPath = Properties.Settings.Default.ModsFolderPath;
    // Load game folder path (optional)
    gameFolderPath = Properties.Settings.Default.GameFolderPath;
        if (!string.IsNullOrEmpty(modsFolderPath))
            textBoxModsFolder.Text = GetShortenedPath(modsFolderPath);
        else
            textBoxModsFolder.Text = "No folder selected";

        // Load disabled folders from settings
        string disabled = Properties.Settings.Default.DisabledModFolders;
        if (!string.IsNullOrEmpty(disabled))
            disabledModFolders = new HashSet<string>(disabled.Split('|'));
        UpdateModFolderList();
        dataGridViewModFolders.CellContentClick += DataGridViewModFolders_CellContentClick;
        dataGridViewModFolders.CellValueChanged += DataGridViewModFolders_CellValueChanged;
        dataGridViewModFolders.CurrentCellDirtyStateChanged += DataGridViewModFolders_CurrentCellDirtyStateChanged;
    dataGridViewModFolders.SelectionChanged += dataGridViewModFolders_SelectionChanged;
    toggleDebugModeToolStripMenuItem.Click += ButtonToggleDebug_Click;
    }

    // Removed legacy marquee / rotation code – static label only now.

    private void InitializeMovingTitle()
    {
        if (labelLoopText != null)
        {
            try
            {
                // Double the current font size for visibility
                var f = labelLoopText.Font;
                labelLoopText.Font = new Font(f.FontFamily, f.Size * 2f, f.Style, f.Unit);
                labelLoopText.AutoSize = true; // allow width measurement
                LoadMarqueeBaseFromToml();
                //LogMarqueeDebug(marqueeBase); // debug log of loaded text
                BuildMarqueeRepeatedText();
                // Initial position: start just beyond right edge, aligned to bottom
                int bottomY = this.ClientSize.Height - labelLoopText.Height - 4; // 4px padding
                labelLoopText.Location = new Point(this.ClientSize.Width, bottomY);
            }
            catch { }
        }
        marqueeTimer = new System.Windows.Forms.Timer(this.components)
        {
            Interval = 30 // smoother motion
        };
    marqueeTimer.Tick += (s, e) => MoveMarquee();
        marqueeTimer.Start();
        this.Resize += (s, e) =>
        {
            if (labelLoopText != null)
            {
                int bottomY = this.ClientSize.Height - labelLoopText.Height - 4;
                labelLoopText.Top = bottomY;
            }
            ResetMarqueeIfNeeded();
        };
    }

    private void InitializeGameProcessMonitor()
    {
        gameProcessTimer = new System.Windows.Forms.Timer(this.components)
        {
            Interval = 1500 // poll every 1.5 seconds
        };
        gameProcessTimer.Tick += (s, e) => CheckGameProcess();
        gameProcessTimer.Start();
    }

    private void CheckGameProcess()
    {
        try
        {
            const string procBaseName = "A Few Quick Matches"; // without .exe
            bool isRunning = Process.GetProcessesByName(procBaseName).Length > 0;
            if (isRunning && !gameWasRunning)
            {
                gameWasRunning = true;
                currentLTtext = "statusRunning"; // expect key in looptext.toml
                LoadMarqueeBaseFromToml();
                BuildMarqueeRepeatedText();
                LogMarqueeDebug("Process started -> statusRunning: " + marqueeBase);
            }
            else if (!isRunning && gameWasRunning)
            {
                gameWasRunning = false;
                currentLTtext = "default";
                LoadMarqueeBaseFromToml();
                BuildMarqueeRepeatedText();
                LogMarqueeDebug("Process stopped -> default: " + marqueeBase);
            }
        }
        catch (Exception ex)
        {
            LogMarqueeDebug("Process check error: " + ex.Message);
        }
    }

    private void BuildMarqueeRepeatedText()
    {
        if (labelLoopText == null) return;
        // Build a long string repeating the phrase with spacer so that it spans at least 2x window width for smooth wrap.
        var sb = new StringBuilder();
        while (true)
        {
            if (sb.Length > 0) sb.Append(marqueeSpacer);
            sb.Append(marqueeBase);
            // Measure current width
            int txtWidth = TextRenderer.MeasureText(labelLoopText.CreateGraphics(), sb.ToString(), labelLoopText.Font, new Size(int.MaxValue, int.MaxValue), TextFormatFlags.NoPadding).Width;
            if (txtWidth > this.ClientSize.Width * 2) break;
            if (sb.Length > 5000) break; // safety cap
        }
        labelLoopText.Text = sb.ToString();
    }

    private void LoadMarqueeBaseFromToml()
    {
        try
        {
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            string[] candidateNames = new[] { "looptext.toml", "looptext.tmol" };
            string? loopFile = candidateNames.Select(n => Path.Combine(baseDir, n)).FirstOrDefault(File.Exists);
            if (loopFile == null) return; // keep existing marqueeBase
            string tomlText = File.ReadAllText(loopFile);
            TomlTable table = Toml.Parse(tomlText).ToModel();
            // Case-insensitive lookup for currentLTtext
            string? matchKey = table.Keys.OfType<string>().FirstOrDefault(k => string.Equals(k, currentLTtext, StringComparison.OrdinalIgnoreCase));
            if (matchKey == null)
            {
                // fallback to 'default'
                matchKey = table.Keys.OfType<string>().FirstOrDefault(k => string.Equals(k, "default", StringComparison.OrdinalIgnoreCase));
            }
            if (matchKey != null)
            {
                string? val = table[matchKey]?.ToString();
                if (!string.IsNullOrWhiteSpace(val))
                {
                    marqueeBase = val.Trim();
                }
            }
        }
        catch { /* ignore errors, keep existing base */ }
    }
    private void LogMarqueeDebug(string text)
    {
        try
        {
            string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "errors.log");
            File.AppendAllText(path, $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] MarqueeBase='" + text.Replace('\n',' ').Replace('\r',' ') + "'\r\n");
        }
        catch { }
    }
    // Public helper to allow changing the marquee key at runtime (if needed in future UI changes)
    public void SetMarqueeKey(string key)
    {
        if (string.IsNullOrWhiteSpace(key)) return;
        currentLTtext = key;
        LoadMarqueeBaseFromToml();
    // Reset position and rebuild to eliminate any legacy spacing artifacts
    labelLoopText.Left = this.ClientSize.Width;
    BuildMarqueeRepeatedText();
    }

    private void MoveMarquee()
    {
        if (labelLoopText == null) return;
        // Determine target speed for current phase
        double target = marqueeDoingStartupSweep ? marqueeFastSpeed : marqueeSpeed;
        // Ease velocity toward target (exponential smoothing)
        marqueeVelocity += (target - marqueeVelocity) * marqueeFrictionFactor;
        // Minimum movement so it never stalls
        if (marqueeVelocity < 0.5) marqueeVelocity = 0.5;
        int pixels = (int)Math.Round(marqueeVelocity);
        if (pixels < 1) pixels = 1;
        labelLoopText.Left -= pixels;
        // Transition out of startup sweep once left edge reaches margin
        if (marqueeDoingStartupSweep && labelLoopText.Left <= 10)
        {
            marqueeDoingStartupSweep = false; // velocity will smoothly decay toward normal target
        }
        // Wrap logic
        if (labelLoopText.Right < 0)
        {
            BuildMarqueeRepeatedText();
            labelLoopText.Left = this.ClientSize.Width;
            // Reset velocity to re-accelerate smoothly
            marqueeVelocity = marqueeSpeed; // start near normal speed after wrap
        }
    }

    private void ResetMarqueeIfNeeded()
    {
        if (labelLoopText == null) return;
    BuildMarqueeRepeatedText();
        if (labelLoopText.Left > this.ClientSize.Width)
        {
            labelLoopText.Left = this.ClientSize.Width - labelLoopText.Width; // keep in bounds if resize shrinks
        }
    }

    private void ApplyFontRecursive(Control root, Font f)
    {
        try { root.Font = f; } catch { }
        foreach (Control c in root.Controls)
        {
            ApplyFontRecursive(c, f);
        }
        if (root is DataGridView dgv)
        {
            try
            {
                dgv.ColumnHeadersDefaultCellStyle.Font = f;
                dgv.DefaultCellStyle.Font = f;
            }
            catch { }
        }
        if (root is MenuStrip ms)
        {
            foreach (ToolStripMenuItem item in ms.Items)
            {
                try { item.Font = f; } catch { }
                foreach (ToolStripItem sub in item.DropDownItems)
                {
                    try { sub.Font = f; } catch { }
                }
            }
        }
    }

    // Rotation removed.

    /// Reads the manifest.toml for the given folder and updates the labelModDetails.
    /// <param name="folderName">The mod folder name.</param>
    private void ShowModManifestDetails(string? folderName)
    {
        if (string.IsNullOrEmpty(folderName) || string.IsNullOrEmpty(modsFolderPath))
        {
            labelModDetails.Text = "Mod name:\nMod Author:\nMod Version:";
            lastManifestPath = null;
            UpdateDebugDisplay();
            return;
        }
        string manifestPath = Path.Combine(modsFolderPath, folderName, "manifest.toml");
        lastManifestPath = manifestPath;
        if (!File.Exists(manifestPath))
        {
            labelModDetails.Text = "Mod name:\nMod Author:\nMod Version:";
            UpdateDebugDisplay();
            return;
        }
        try
        {
            string tomlText = File.ReadAllText(manifestPath);
            TomlTable toml = Toml.Parse(tomlText).ToModel();
            string name = toml.ContainsKey("name") ? toml["name"]?.ToString() ?? "" : "";
            string author = toml.ContainsKey("author") ? toml["author"]?.ToString() ?? "" : "";
            string version = toml.ContainsKey("version") ? toml["version"]?.ToString() ?? "" : "";
            labelModDetails.Text = $"Mod name: {name}\nMod Author: {author}\nMod Version: {version}";
        }
        catch (Exception ex)
        {
            labelModDetails.Text = "Mod name:\nMod Author:\nMod Version:";
            MessageBox.Show($"Failed to read manifest.toml: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        UpdateDebugDisplay();
    }

    private void ButtonToggleDebug_Click(object? sender, EventArgs e)
    {
        debugMode = !debugMode;
        UpdateDebugDisplay();
    }

    private void UpdateDebugDisplay()
    {
        if (debugMode && !string.IsNullOrEmpty(lastManifestPath))
        {
            labelModDetails.Text += $"\n\n[DEBUG] manifestPath: {lastManifestPath}";
        }
    }

    private void dataGridViewModFolders_SelectionChanged(object? sender, EventArgs e)
    {
        if (dataGridViewModFolders.SelectedRows.Count == 0 || string.IsNullOrEmpty(modsFolderPath))
        {
            labelModDetails.Text = "Mod name:\nMod Author:\nMod Version:";
            return;
        }
        var row = dataGridViewModFolders.SelectedRows[0];
        string? selectedFolderName = row.Cells["FolderName"].Value?.ToString();
        ShowModManifestDetails(selectedFolderName);
    }

    private void DataGridViewModFolders_CellContentClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0) return;
        if (dataGridViewModFolders.Columns[e.ColumnIndex].Name == "Action")
        {
            // Info button clicked: look for manifest.toml in the selected folder and show details
            DataGridViewRow row = dataGridViewModFolders.Rows[e.RowIndex];
            string? folderName = row.Cells["FolderName"].Value?.ToString();
            ShowModManifestDetails(folderName);
        }
    }

    private void DataGridViewModFolders_CellValueChanged(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0) return;
        if (dataGridViewModFolders.Columns[e.ColumnIndex].Name == "Enabled")
        {
            string? folder = dataGridViewModFolders.Rows[e.RowIndex].Cells["FolderName"].Value?.ToString();
            if (string.IsNullOrEmpty(folder)) return;
            var cellValue = dataGridViewModFolders.Rows[e.RowIndex].Cells["Enabled"].Value;
            bool enabled = cellValue != null && Convert.ToBoolean(cellValue);
            if (!enabled)
                disabledModFolders.Add(folder);
            else
                disabledModFolders.Remove(folder);
            Properties.Settings.Default.DisabledModFolders = string.Join("|", disabledModFolders);
            Properties.Settings.Default.Save();
        }
    }

    private void DataGridViewModFolders_CurrentCellDirtyStateChanged(object? sender, EventArgs e)
    {
        if (dataGridViewModFolders.IsCurrentCellDirty)
            dataGridViewModFolders.CommitEdit(DataGridViewDataErrorContexts.Commit);
    }

    private void ButtonToggleDarkMode_Click(object? sender, EventArgs e)
    {
        darkMode = !darkMode;
        Properties.Settings.Default.DarkModeEnabled = darkMode;
        Properties.Settings.Default.Save();
        ApplyTheme();
    }

    private void ApplyTheme()
    {
        if (darkMode)
        {
            // Base: #191336 (25,19,54)
            Color baseCol = Color.FromArgb(25, 19, 54);
            Color midCol1 = Color.FromArgb(35, 29, 74);   // +10 each channel approx
            Color midCol2 = Color.FromArgb(45, 39, 94);   // +20
            Color accentCol = Color.FromArgb(60, 54, 116); // accent / headers
            this.BackColor = baseCol;
            this.ForeColor = Color.White;
            foreach (Control ctrl in this.Controls)
            {
                switch (ctrl)
                {
                    case Button b:
                        b.BackColor = midCol1;
                        b.ForeColor = Color.Transparent;
                        break;
                    case TextBox tb:
                        tb.BackColor = midCol1;
                        tb.ForeColor = Color.Transparent;
                        break;
                    case DataGridView dgv:
                        dgv.BackgroundColor = midCol2;
                        dgv.GridColor = midCol2;
                        dgv.DefaultCellStyle.BackColor = midCol1;
                        dgv.DefaultCellStyle.ForeColor = Color.White;
                        dgv.DefaultCellStyle.SelectionBackColor = accentCol;
                        dgv.DefaultCellStyle.SelectionForeColor = Color.White;
                        dgv.ColumnHeadersDefaultCellStyle.BackColor = midCol2;
                        dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
                        dgv.EnableHeadersVisualStyles = false;
                        break;
                    case MenuStrip ms:
                        StyleMenuStrip(ms, true, baseCol, midCol1, midCol2);
                        break;
                    case Label lb:
                        // Give detail label a subtle panel background if it had no border
                        if (lb == labelModDetails)
                            lb.BackColor = midCol1;
                        else
                            lb.BackColor = Color.Transparent;
                        lb.ForeColor = Color.White;
                        break;
                    case PictureBox pb:
                        pb.BackColor = Color.Transparent;
                        break;
                }
            }
        }
        else
        {
            this.BackColor = SystemColors.Control;
            this.ForeColor = SystemColors.ControlText;
            foreach (Control ctrl in this.Controls)
            {
                switch (ctrl)
                {
                    case Button b:
                        b.BackColor = SystemColors.Control;
                        b.ForeColor = SystemColors.ControlText;
                        break;
                    case TextBox tb:
                        tb.BackColor = SystemColors.Window;
                        tb.ForeColor = SystemColors.WindowText;
                        break;
                    case DataGridView dgv:
                        dgv.BackgroundColor = SystemColors.Window;
                        dgv.GridColor = SystemColors.ControlDark;
                        dgv.DefaultCellStyle.BackColor = SystemColors.Window;
                        dgv.DefaultCellStyle.ForeColor = SystemColors.ControlText;
                        dgv.DefaultCellStyle.SelectionBackColor = SystemColors.Highlight;
                        dgv.DefaultCellStyle.SelectionForeColor = SystemColors.HighlightText;
                        dgv.ColumnHeadersDefaultCellStyle.BackColor = SystemColors.Control;
                        dgv.ColumnHeadersDefaultCellStyle.ForeColor = SystemColors.ControlText;
                        dgv.EnableHeadersVisualStyles = true;
                        break;
                    case MenuStrip ms:
                        StyleMenuStrip(ms, false, SystemColors.Control, SystemColors.Control, SystemColors.ControlDark);
                        break;
                    case Label lb:
                        lb.BackColor = SystemColors.Control;
                        lb.ForeColor = SystemColors.ControlText;
                        break;
                    case PictureBox pb:
                        pb.BackColor = Color.Transparent;
                        break;
                }
            }
        }
    }
    private void StyleMenuStrip(MenuStrip menu, bool dark, System.Drawing.Color baseColor, System.Drawing.Color alt, System.Drawing.Color alt2)
    {
        menu.BackColor = dark ? alt : baseColor;
        menu.ForeColor = dark ? System.Drawing.Color.White : System.Drawing.SystemColors.ControlText;
        foreach (ToolStripMenuItem top in menu.Items)
        {
            StyleToolStripItem(top, dark, alt, alt2);
        }
    }

    private void InitializeSessionPreview()
    {
        if (sessionPreviewLoaded) return;
        sessionPreviewLoaded = true;
        try
        {
            if (pictureBoxPreview == null) return;
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            string[] candidates = new[] { "knocktmm.gif", "rendmm.gif" };
            var existing = candidates
                .Select(f => Path.Combine(baseDir, f))
                .Where(File.Exists)
                .ToList();
            if (existing.Count == 0) return; // none available
            // Random choice each startup
            var rnd = new Random();
            string chosen = existing[rnd.Next(existing.Count)];
            // Use ImageLocation so PictureBox handles GIF animation automatically.
            pictureBoxPreview.Image = null;
            pictureBoxPreview.ImageLocation = chosen;
            pictureBoxPreview.Tag = Path.GetFileName(chosen); // store which one (if needed later)
            try { pictureBoxPreview.Load(); } catch { }
        }
        catch { }
    }

    private void RerollAnimationToolStripMenuItem_Click(object? sender, EventArgs e)
    {
        try
        {
            if (pictureBoxPreview == null) return;
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            string[] candidates = new[] { "knocktmm.gif", "rendmm.gif" };
            var existing = candidates.Select(f => Path.Combine(baseDir, f)).Where(File.Exists).ToList();
            if (existing.Count < 2)
            {
                MessageBox.Show("Need all GIF files present to re-roll.");
                return;
            }
            string? current = pictureBoxPreview.Tag as string;
            // Pick the other one
            var other = existing.FirstOrDefault(p => !string.Equals(Path.GetFileName(p), current, StringComparison.OrdinalIgnoreCase));
            if (other == null) return;
            pictureBoxPreview.Image = null; // reset
            pictureBoxPreview.ImageLocation = other;
            pictureBoxPreview.Tag = Path.GetFileName(other);
            try { pictureBoxPreview.Load(); } catch { }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Failed to re-roll animation: {ex.Message}");
        }
    }

    private void StyleToolStripItem(ToolStripMenuItem item, bool dark, System.Drawing.Color alt, System.Drawing.Color alt2)
    {
        item.BackColor = dark ? alt : System.Drawing.SystemColors.Control;
        item.ForeColor = dark ? System.Drawing.Color.White : System.Drawing.SystemColors.ControlText;
        foreach (ToolStripItem sub in item.DropDownItems)
        {
            if (sub is ToolStripMenuItem mi)
            {
                mi.BackColor = dark ? alt2 : System.Drawing.SystemColors.Control;
                mi.ForeColor = dark ? System.Drawing.Color.White : System.Drawing.SystemColors.ControlText;
            }
        }
    }


    private async void ButtonImportMods_Click(object? sender, EventArgs e)
    {
        currentLTtext = "statusImport";
        if (string.IsNullOrEmpty(modsFolderPath) || !Directory.Exists(modsFolderPath)) { MessageBox.Show("Please select a valid mods folder before importing."); return; }
        if (string.IsNullOrEmpty(gameFolderPath) || !Directory.Exists(gameFolderPath)) { MessageBox.Show("Please select the game folder first (Settings -> Select Game Folder).", "Game Folder Not Set", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
        string dataWinPath = Path.Combine(gameFolderPath, "data.win");
        if (!File.Exists(dataWinPath)) { MessageBox.Show($"Could not find data.win in the selected game folder: {gameFolderPath}"); return; }
        string cliPath = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\..\..\UTMT_CLI_v0.8.3.0-Windows\UndertaleModCLI.dll"));
        string scriptPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ImportCharacters.csx");
        if (!File.Exists(cliPath)) { MessageBox.Show($"Could not find UndertaleModCLI.dll at: {cliPath}"); return; }
        if (!File.Exists(scriptPath)) { MessageBox.Show($"Could not find ImportCharacters.csx at: {scriptPath}"); return; }
        // Create a one-time backup of the original before any modification
        try { var backup = dataWinPath + ".bak"; if (!File.Exists(backup)) File.Copy(dataWinPath, backup, false); } catch { }
        // We'll have the CLI write to a temp file and only replace the original on success to avoid corruption
        string tempOutput = dataWinPath + ".patched";
        try { if (File.Exists(tempOutput)) File.Delete(tempOutput); } catch { }
        var psi = new ProcessStartInfo { FileName = "dotnet", UseShellExecute = false, RedirectStandardOutput = true, RedirectStandardError = true, CreateNoWindow = true };
#if NET6_0_OR_GREATER
        psi.ArgumentList.Add(cliPath);
        psi.ArgumentList.Add("load");
        psi.ArgumentList.Add(dataWinPath);
        psi.ArgumentList.Add("-s");
        psi.ArgumentList.Add(scriptPath);
        psi.ArgumentList.Add("--output");
        psi.ArgumentList.Add(tempOutput);
        if (debugMode) psi.ArgumentList.Add("--verbose");
#else
        var parts = new List<string>{ Quote(cliPath), "load", Quote(dataWinPath), "-s", Quote(scriptPath), "-o", Quote(tempOutput) };
        if (debugMode) parts.Add("--verbose");
        psi.Arguments = string.Join(" ", parts);
#endif
        try { psi.Environment["AFQM_MODS_FOLDER"] = modsFolderPath; } catch { }
        if (sender is Control btn) btn.Enabled = false;
        string stdout = "", stderr = ""; int exit = -1;
        try
        {
            using var proc = Process.Start(psi);
            if (proc == null) { MessageBox.Show("Failed to start UndertaleModCLI process."); return; }
            stdout = await proc.StandardOutput.ReadToEndAsync();
            stderr = await proc.StandardError.ReadToEndAsync();
            await Task.Run(() => proc.WaitForExit());
            exit = proc.ExitCode;
        }
        catch (Exception ex)
        {
            stderr += "\nException: " + ex.Message;
        }
        finally
        {
            if (sender is Control btn2) btn2.Enabled = true;
            currentLTtext = "default";
        }
        if (exit == 0)
        {
            bool replaced = false;
            try
            {
                if (File.Exists(tempOutput))
                {
                    // Replace original atomically if possible (second backup optional)
                    string secondaryBackup = dataWinPath + ".bak2";
                    try { if (!File.Exists(secondaryBackup)) File.Copy(dataWinPath, secondaryBackup, false); } catch { }
                    File.Copy(tempOutput, dataWinPath, true);
                    replaced = true;
                }
            }
            catch (Exception rex)
            {
                stderr += "\nReplace failed: " + rex.Message;
            }
            finally { try { if (File.Exists(tempOutput)) File.Delete(tempOutput); } catch { } }
            if (replaced) MessageBox.Show("Mods imported and data.win updated successfully!\n" + Truncate(stdout, 4000));
            else MessageBox.Show("Mods imported but failed to replace original data.win. See log.\n" + Truncate(stdout + stderr, 4000));
        }
        else
        {
            try { if (File.Exists(tempOutput)) File.Delete(tempOutput); } catch { }
            MessageBox.Show($"Import failed (exit code {exit}).\n" + Truncate(string.IsNullOrWhiteSpace(stderr) ? stdout : stderr, 4000));
        }
    }

    private static string Quote(string s) => "\"" + s.Replace("\"", "\\\"") + "\"";
    private static string Truncate(string s, int max) => string.IsNullOrEmpty(s) || s.Length <= max ? s : s.Substring(0, max) + "...";

    private void ButtonSelectModsFolder_Click(object? sender, EventArgs e)
    {
        using var fbd = new FolderBrowserDialog { Description = "Select your mods folder" };
        if (fbd.ShowDialog(this) != DialogResult.OK) return;
        modsFolderPath = fbd.SelectedPath;
        Properties.Settings.Default.ModsFolderPath = modsFolderPath;
        Properties.Settings.Default.Save();
        textBoxModsFolder.Text = GetShortenedPath(modsFolderPath);
        UpdateModFolderList();
    }

    private void SelectGameFolderToolStripMenuItem_Click(object? sender, EventArgs e)
    {
        using var fbd = new FolderBrowserDialog { Description = "Select the game folder (contains data.win)" };
        if (fbd.ShowDialog(this) != DialogResult.OK) return;
        gameFolderPath = fbd.SelectedPath;
        Properties.Settings.Default.GameFolderPath = gameFolderPath;
        Properties.Settings.Default.Save();
    }

    private void UpdateModFolderList()
    {
        try
        {
            dataGridViewModFolders.SuspendLayout();
            // Ensure columns
            if (dataGridViewModFolders.Columns.Count == 0)
            {
                var enabledCol = new DataGridViewCheckBoxColumn { Name = "Enabled", HeaderText = "Enabled", Width = 60 };
                var folderCol = new DataGridViewTextBoxColumn { Name = "FolderName", HeaderText = "Folder", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill };
                var actionCol = new DataGridViewButtonColumn { Name = "Action", HeaderText = "Action", Text = "Info", UseColumnTextForButtonValue = true, Width = 60 };
                dataGridViewModFolders.Columns.AddRange(enabledCol, folderCol, actionCol);
            }
            dataGridViewModFolders.Rows.Clear();
            if (string.IsNullOrEmpty(modsFolderPath) || !Directory.Exists(modsFolderPath)) return;
            foreach (var dir in Directory.EnumerateDirectories(modsFolderPath))
            {
                string folderName = Path.GetFileName(dir);
                bool enabled = !disabledModFolders.Contains(folderName);
                dataGridViewModFolders.Rows.Add(enabled, folderName, "Info");
            }
        }
        catch { }
        finally { try { dataGridViewModFolders.ResumeLayout(); } catch { } }
    }

    private string? gameFolderPath;

    private void ButtonRun_Click(object? sender, EventArgs e)
    {
        currentLTtext = "statusBootingUp";
        try
        {
            if (string.IsNullOrEmpty(gameFolderPath) || !Directory.Exists(gameFolderPath))
            {
                MessageBox.Show("Please select the game folder first (Settings -> Select Game Folder).", "Game Folder Not Set", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string exePath = Path.Combine(gameFolderPath, "A Few Quick Matches.exe");
            if (!File.Exists(exePath))
            {
                MessageBox.Show($"Couldn't find 'A Few Quick Matches.exe' in: {gameFolderPath}");
                return;
            }
            System.Diagnostics.Process.Start(exePath);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Failed to launch the game: {ex.Message}");
        }
    }

    private void Form1_DragEnter(object? sender, DragEventArgs e)
    {
        if (e.Data?.GetDataPresent(DataFormats.FileDrop) == true) e.Effect = DragDropEffects.Copy; else e.Effect = DragDropEffects.None;
    }
    private void Form1_DragDrop(object? sender, DragEventArgs e)
    {
        if (e.Data?.GetDataPresent(DataFormats.FileDrop) != true) return;
        var obj = e.Data.GetData(DataFormats.FileDrop);
        if (obj is not string[] dropped) return;
        var folders = dropped.Where(d => !string.IsNullOrWhiteSpace(d) && Directory.Exists(d)).ToList();
        if (folders.Count == 0) return;
        int moved = 0, skipped = 0; var errors = new List<string>();
        foreach (var source in folders)
        {
            try
            {
                string name = Path.GetFileName(source.TrimEnd(Path.DirectorySeparatorChar));
                if (string.IsNullOrWhiteSpace(name)) { skipped++; continue; }
                string dest = Path.Combine(modsFolderPath, name);
                if (Directory.Exists(dest))
                {
                    var result = MessageBox.Show($"Folder '{name}' already exists in mods. Overwrite?", "Overwrite?", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
                    if (result == DialogResult.Cancel) { skipped++; break; }
                    if (result == DialogResult.No) { skipped++; continue; }
                    try { Directory.Delete(dest, true); } catch (Exception delEx) { errors.Add($"Failed to delete existing '{name}': {delEx.Message}"); skipped++; continue; }
                }
                Directory.Move(source, dest); moved++;
            }
            catch (Exception exMove) { errors.Add($"{Path.GetFileName(source)}: {exMove.Message}"); skipped++; }
        }
        UpdateModFolderList();
        if (errors.Count > 0) MessageBox.Show($"Moved {moved}, skipped {skipped}. Errors:\n" + string.Join("\n", errors.Take(10)) + (errors.Count > 10 ? "\n..." : ""), "Import Result");
        else MessageBox.Show($"Moved {moved} folder(s). Skipped {skipped}.", "Import Result");
    }

    // CheckedListBoxModFolders_ItemCheck removed (replaced by DataGridView logic)

    private string GetShortenedPath(string path)
    {
        if (string.IsNullOrEmpty(path)) return "";
        try
        {
            var drive = System.IO.Path.GetPathRoot(path)?.TrimEnd('\\');
            var parts = path.TrimEnd('\\').Split('\\');
            if (parts.Length <= 4) // drive + up to 3 subdirs
                return path;
            var last3 = string.Join("\\", parts[^3..]);
            return $"{drive}...\\{last3}";
        }
        catch
        {
            return path;
        }
    }
}
