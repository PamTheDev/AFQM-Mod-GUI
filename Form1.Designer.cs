namespace AFQM_GUI;

partial class Form1
{
    /// <summary>
    ///  Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;
    private System.Windows.Forms.Button buttonRun;
    private System.Windows.Forms.DataGridView dataGridViewModFolders;
    private System.Windows.Forms.Button buttonSelectModsFolder;
    private System.Windows.Forms.TextBox textBoxModsFolder;
    private System.Windows.Forms.Button buttonImportMods;
    private System.Windows.Forms.MenuStrip menuStrip1;
    private System.Windows.Forms.ToolStripMenuItem settingsToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem toggleDarkModeToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem toggleDebugModeToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem selectGameFolderToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem rerollAnimationToolStripMenuItem;
    private System.Windows.Forms.Label labelModDetails;
    private System.Windows.Forms.Label labelLoopText;
    private System.Windows.Forms.PictureBox pictureBoxPreview;

    /// <summary>
    ///  Clean up any resources being used.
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
    ///  Required method for Designer support - do not modify
    ///  the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
    this.components = new System.ComponentModel.Container();
    this.buttonRun = new System.Windows.Forms.Button();
    this.buttonSelectModsFolder = new System.Windows.Forms.Button();
    this.dataGridViewModFolders = new System.Windows.Forms.DataGridView();
    this.textBoxModsFolder = new System.Windows.Forms.TextBox();
    this.buttonImportMods = new System.Windows.Forms.Button();
    this.menuStrip1 = new System.Windows.Forms.MenuStrip();
    this.settingsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
    this.toggleDarkModeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
    this.toggleDebugModeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
    this.selectGameFolderToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
    this.rerollAnimationToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
    this.labelModDetails = new System.Windows.Forms.Label();
    this.labelLoopText = new System.Windows.Forms.Label();
    this.pictureBoxPreview = new System.Windows.Forms.PictureBox();
        // 
    // buttonRun
    // 
    this.buttonRun.Location = new System.Drawing.Point(20, 28);
    this.buttonRun.Name = "buttonRun";
    this.buttonRun.Size = new System.Drawing.Size(75, 23);
    this.buttonRun.TabIndex = 0;
    this.buttonRun.Text = "Run";
    this.buttonRun.UseVisualStyleBackColor = true;

    // buttonSelectModsFolder
    // 
    this.buttonSelectModsFolder.Location = new System.Drawing.Point(20, 350);
    this.buttonSelectModsFolder.Name = "buttonSelectModsFolder";
    this.buttonSelectModsFolder.Size = new System.Drawing.Size(150, 23);
    this.buttonSelectModsFolder.TabIndex = 1;
    this.buttonSelectModsFolder.Text = "Select Mods Folder";
    this.buttonSelectModsFolder.UseVisualStyleBackColor = true;

    // textBoxModsFolder
    // 
    this.textBoxModsFolder.Location = new System.Drawing.Point(175, 350);
    this.textBoxModsFolder.Name = "textBoxModsFolder";
    this.textBoxModsFolder.Size = new System.Drawing.Size(250, 23);
    this.textBoxModsFolder.TabIndex = 2;
    this.textBoxModsFolder.ReadOnly = true;

    // buttonImportMods
    // 
    this.buttonImportMods.Location = new System.Drawing.Point(100, 28);
    this.buttonImportMods.Name = "buttonImportMods";
    this.buttonImportMods.Size = new System.Drawing.Size(150, 23);
    this.buttonImportMods.TabIndex = 3;
    this.buttonImportMods.Text = "Import Mods";
    this.buttonImportMods.UseVisualStyleBackColor = true;

    // dataGridViewModFolders
    //
    this.dataGridViewModFolders.Location = new System.Drawing.Point(20, 60);
    this.dataGridViewModFolders.Name = "dataGridViewModFolders";
    this.dataGridViewModFolders.Size = new System.Drawing.Size(400, 290);
    this.dataGridViewModFolders.TabIndex = 4;
    this.dataGridViewModFolders.AllowUserToAddRows = false;
    this.dataGridViewModFolders.AllowUserToDeleteRows = false;
    this.dataGridViewModFolders.BorderStyle = System.Windows.Forms.BorderStyle.None;
    this.dataGridViewModFolders.RowHeadersVisible = false;
    this.dataGridViewModFolders.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
    this.dataGridViewModFolders.MultiSelect = false;
    this.dataGridViewModFolders.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
    var colCheck = new System.Windows.Forms.DataGridViewCheckBoxColumn();
    colCheck.HeaderText = "Enabled";
    colCheck.Name = "Enabled";
    colCheck.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
    colCheck.Width = 75;
    this.dataGridViewModFolders.Columns.Add(colCheck);
    var colName = new System.Windows.Forms.DataGridViewTextBoxColumn();
    colName.HeaderText = "Folder Name";
    colName.Name = "FolderName";
    colName.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
    this.dataGridViewModFolders.Columns.Add(colName);
    var colButton = new System.Windows.Forms.DataGridViewButtonColumn();
    colButton.HeaderText = "Action";
    colButton.Name = "Action";
    colButton.Text = "Info";
    colButton.UseColumnTextForButtonValue = true;
    colButton.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
    colButton.Width = 75;
    this.dataGridViewModFolders.Columns.Add(colButton);

    // menuStrip1
    //
    this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
        this.settingsToolStripMenuItem
    });
    this.menuStrip1.Location = new System.Drawing.Point(0, 0);
    this.menuStrip1.Name = "menuStrip1";
    this.menuStrip1.Size = new System.Drawing.Size(800, 24);
    this.menuStrip1.TabIndex = 8;
    this.menuStrip1.Text = "menuStrip1";

    // settingsToolStripMenuItem
    //
    this.settingsToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
        this.toggleDarkModeToolStripMenuItem,
        this.toggleDebugModeToolStripMenuItem,
    this.selectGameFolderToolStripMenuItem,
    this.rerollAnimationToolStripMenuItem
    });
    this.settingsToolStripMenuItem.Name = "settingsToolStripMenuItem";
    this.settingsToolStripMenuItem.Size = new System.Drawing.Size(61, 20);
    this.settingsToolStripMenuItem.Text = "Settings";

    // toggleDarkModeToolStripMenuItem
    //
    this.toggleDarkModeToolStripMenuItem.Name = "toggleDarkModeToolStripMenuItem";
    this.toggleDarkModeToolStripMenuItem.Size = new System.Drawing.Size(190, 22);
    this.toggleDarkModeToolStripMenuItem.Text = "Toggle Dark Mode";

    // toggleDebugModeToolStripMenuItem
    //
    this.toggleDebugModeToolStripMenuItem.Name = "toggleDebugModeToolStripMenuItem";
    this.toggleDebugModeToolStripMenuItem.Size = new System.Drawing.Size(190, 22);
    this.toggleDebugModeToolStripMenuItem.Text = "Toggle Debug Mode";

    // selectGameFolderToolStripMenuItem
    //
    this.selectGameFolderToolStripMenuItem.Name = "selectGameFolderToolStripMenuItem";
    this.selectGameFolderToolStripMenuItem.Size = new System.Drawing.Size(190, 22);
    this.selectGameFolderToolStripMenuItem.Text = "Select Game Folder";

    // rerollAnimationToolStripMenuItem
    //
    this.rerollAnimationToolStripMenuItem.Name = "rerollAnimationToolStripMenuItem";
    this.rerollAnimationToolStripMenuItem.Size = new System.Drawing.Size(190, 22);
    this.rerollAnimationToolStripMenuItem.Text = "Re-roll Animation";

    // labelModDetails
    //
    this.labelModDetails.Location = new System.Drawing.Point(440, 60);
    this.labelModDetails.Name = "labelModDetails";
    this.labelModDetails.Size = new System.Drawing.Size(300, 120);
    this.labelModDetails.TabIndex = 6;
    this.labelModDetails.Text = "Mod name:\nMod Author:\nMod Version:";
    this.labelModDetails.AutoSize = false;
    this.labelModDetails.BorderStyle = System.Windows.Forms.BorderStyle.None;
    this.labelModDetails.BackColor = System.Drawing.Color.FromArgb(240,240,240);
    this.labelModDetails.Font = new System.Drawing.Font("Segoe UI", 10F);

    // pictureBoxPreview
    //
    this.pictureBoxPreview.Location = new System.Drawing.Point(300, 75);
    this.pictureBoxPreview.Name = "pictureBoxPreview";
    this.pictureBoxPreview.Size = new System.Drawing.Size(600, 320);
    this.pictureBoxPreview.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
    this.pictureBoxPreview.BorderStyle = System.Windows.Forms.BorderStyle.None;
    this.pictureBoxPreview.TabIndex = 9;
    this.pictureBoxPreview.TabStop = false;
    this.pictureBoxPreview.BackColor = System.Drawing.Color.Transparent;

    // labelLoopText
    //
    // Position will be overridden at runtime; initial placeholder
    this.labelLoopText.Location = new System.Drawing.Point(0, 430);
    this.labelLoopText.Name = "labelLoopText";
    this.labelLoopText.AutoSize = true;
    this.labelLoopText.TabIndex = 10;
    this.labelLoopText.Text = "a few quick mods";
    this.labelLoopText.BorderStyle = System.Windows.Forms.BorderStyle.None;
    this.labelLoopText.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
    this.labelLoopText.Anchor = (System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left);
    this.labelLoopText.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;


        // 
        // Form1
        // 
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.ClientSize = new System.Drawing.Size(800, 450);
    this.Controls.Add(this.buttonRun);
    this.Controls.Add(this.buttonSelectModsFolder);
    this.Controls.Add(this.textBoxModsFolder);
    this.Controls.Add(this.buttonImportMods);
    this.Controls.Add(this.dataGridViewModFolders);
    this.Controls.Add(this.menuStrip1);
    this.Controls.Add(this.labelModDetails);
    this.Controls.Add(this.pictureBoxPreview);
    this.Controls.Add(this.labelLoopText);
    this.MainMenuStrip = this.menuStrip1;
    this.Text = "A Few Quick Matches Mod Loader";
    }

    #endregion
}
