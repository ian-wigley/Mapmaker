using System.ComponentModel;
using System.Windows.Forms;

namespace mapmaker
{
    partial class MapMaker
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private IContainer components = null;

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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MapMaker));
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.fileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.NewMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.ClearMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.OpenMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.SaveMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.exitToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.aboutToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.TilesLabel = new System.Windows.Forms.Label();
            this.TileQuantityLabel = new System.Windows.Forms.Label();
            this.RectangleListLabel = new System.Windows.Forms.Label();
            this.RectangleListQuantityLabel = new System.Windows.Forms.Label();
            this.EdibleWallLable = new System.Windows.Forms.Label();
            this.EdibleWallQuantityLable = new System.Windows.Forms.Label();
            this.EditScreenNameButton = new System.Windows.Forms.Button();
            this.ScreenNameLabel = new System.Windows.Forms.Label();
            this.ScreenName = new System.Windows.Forms.Label();
            this.LevelButton = new System.Windows.Forms.Button();
            this.screenNumbers = new System.Windows.Forms.ComboBox();
            this.ScreensUp = new System.Windows.Forms.Button();
            this.ScreensDown = new System.Windows.Forms.Button();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.LevelLabel = new System.Windows.Forms.Label();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.RectangleDrawing = new System.Windows.Forms.RadioButton();
            this.radioButton2 = new System.Windows.Forms.RadioButton();
            this.radioButton1 = new System.Windows.Forms.RadioButton();
            this.label8 = new System.Windows.Forms.Label();
            this.AlchiemListLabel = new System.Windows.Forms.Label();
            this.menuStrip1.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label1.Location = new System.Drawing.Point(30, 23);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(32, 13);
            this.label1.TabIndex = 2;
            this.label1.Text = "x-pos";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label2.Location = new System.Drawing.Point(92, 23);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(32, 13);
            this.label2.TabIndex = 3;
            this.label2.Text = "y-pos";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.SystemColors.MenuText;
            this.label3.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label3.Location = new System.Drawing.Point(27, 43);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(35, 13);
            this.label3.TabIndex = 4;
            this.label3.Text = "label3";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.SystemColors.MenuText;
            this.label4.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label4.Location = new System.Drawing.Point(89, 43);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(35, 13);
            this.label4.TabIndex = 5;
            this.label4.Text = "label4";
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.fileToolStripMenuItem,
            this.aboutToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1184, 24);
            this.menuStrip1.TabIndex = 6;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // fileToolStripMenuItem
            // 
            this.fileToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.NewMenuItem,
            this.ClearMenuItem,
            this.OpenMenuItem,
            this.SaveMenuItem,
            this.exitToolStripMenuItem});
            this.fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            this.fileToolStripMenuItem.Size = new System.Drawing.Size(37, 20);
            this.fileToolStripMenuItem.Text = "File";
            // 
            // NewMenuItem
            // 
            this.NewMenuItem.Name = "NewMenuItem";
            this.NewMenuItem.Size = new System.Drawing.Size(103, 22);
            this.NewMenuItem.Text = "New";
            this.NewMenuItem.Click += new System.EventHandler(this.NewMenuItem_Click);
            // 
            // ClearMenuItem
            // 
            this.ClearMenuItem.Name = "ClearMenuItem";
            this.ClearMenuItem.Size = new System.Drawing.Size(103, 22);
            this.ClearMenuItem.Text = "Close";
            this.ClearMenuItem.Click += new System.EventHandler(this.ClearMenuItem_Click);
            // 
            // OpenMenuItem
            // 
            this.OpenMenuItem.Name = "OpenMenuItem";
            this.OpenMenuItem.Size = new System.Drawing.Size(103, 22);
            this.OpenMenuItem.Text = "Open";
            this.OpenMenuItem.Click += new System.EventHandler(this.OpenMenuItem_Click);
            // 
            // SaveMenuItem
            // 
            this.SaveMenuItem.Name = "SaveMenuItem";
            this.SaveMenuItem.Size = new System.Drawing.Size(103, 22);
            this.SaveMenuItem.Text = "Save";
            this.SaveMenuItem.Click += new System.EventHandler(this.SaveMenuItem_Click);
            // 
            // exitToolStripMenuItem
            // 
            this.exitToolStripMenuItem.Name = "exitToolStripMenuItem";
            this.exitToolStripMenuItem.Size = new System.Drawing.Size(103, 22);
            this.exitToolStripMenuItem.Text = "Exit";
            this.exitToolStripMenuItem.Click += new System.EventHandler(this.exitToolStripMenuItem_Click_1);
            // 
            // aboutToolStripMenuItem
            // 
            this.aboutToolStripMenuItem.Name = "aboutToolStripMenuItem";
            this.aboutToolStripMenuItem.Size = new System.Drawing.Size(12, 20);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.groupBox1.Location = new System.Drawing.Point(820, 36);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(280, 68);
            this.groupBox1.TabIndex = 7;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Mouse";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.label8);
            this.groupBox2.Controls.Add(this.AlchiemListLabel);
            this.groupBox2.Controls.Add(this.TilesLabel);
            this.groupBox2.Controls.Add(this.TileQuantityLabel);
            this.groupBox2.Controls.Add(this.RectangleListLabel);
            this.groupBox2.Controls.Add(this.RectangleListQuantityLabel);
            this.groupBox2.Controls.Add(this.EdibleWallLable);
            this.groupBox2.Controls.Add(this.EdibleWallQuantityLable);
            this.groupBox2.Controls.Add(this.EditScreenNameButton);
            this.groupBox2.Controls.Add(this.ScreenNameLabel);
            this.groupBox2.Controls.Add(this.ScreenName);
            this.groupBox2.Controls.Add(this.LevelButton);
            this.groupBox2.Controls.Add(this.screenNumbers);
            this.groupBox2.Controls.Add(this.ScreensUp);
            this.groupBox2.Controls.Add(this.ScreensDown);
            this.groupBox2.Controls.Add(this.label5);
            this.groupBox2.Controls.Add(this.label6);
            this.groupBox2.Controls.Add(this.label7);
            this.groupBox2.Controls.Add(this.LevelLabel);
            this.groupBox2.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.groupBox2.Location = new System.Drawing.Point(820, 193);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(280, 289);
            this.groupBox2.TabIndex = 8;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Screen";
            // 
            // TilesLabel
            // 
            this.TilesLabel.AutoSize = true;
            this.TilesLabel.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.TilesLabel.Location = new System.Drawing.Point(5, 137);
            this.TilesLabel.Name = "TilesLabel";
            this.TilesLabel.Size = new System.Drawing.Size(29, 13);
            this.TilesLabel.TabIndex = 32;
            this.TilesLabel.Text = "Tiles";
            // 
            // TileQuantityLabel
            // 
            this.TileQuantityLabel.AutoSize = true;
            this.TileQuantityLabel.BackColor = System.Drawing.SystemColors.MenuText;
            this.TileQuantityLabel.Location = new System.Drawing.Point(78, 137);
            this.TileQuantityLabel.Name = "TileQuantityLabel";
            this.TileQuantityLabel.Size = new System.Drawing.Size(13, 13);
            this.TileQuantityLabel.TabIndex = 31;
            this.TileQuantityLabel.Text = "..";
            // 
            // RectangleListLabel
            // 
            this.RectangleListLabel.AutoSize = true;
            this.RectangleListLabel.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.RectangleListLabel.Location = new System.Drawing.Point(5, 123);
            this.RectangleListLabel.Name = "RectangleListLabel";
            this.RectangleListLabel.Size = new System.Drawing.Size(75, 13);
            this.RectangleListLabel.TabIndex = 30;
            this.RectangleListLabel.Text = "Rectangle List";
            // 
            // RectangleListQuantityLabel
            // 
            this.RectangleListQuantityLabel.AutoSize = true;
            this.RectangleListQuantityLabel.BackColor = System.Drawing.SystemColors.MenuText;
            this.RectangleListQuantityLabel.Location = new System.Drawing.Point(78, 123);
            this.RectangleListQuantityLabel.Name = "RectangleListQuantityLabel";
            this.RectangleListQuantityLabel.Size = new System.Drawing.Size(13, 13);
            this.RectangleListQuantityLabel.TabIndex = 29;
            this.RectangleListQuantityLabel.Text = "..";
            // 
            // EdibleWallLable
            // 
            this.EdibleWallLable.AutoSize = true;
            this.EdibleWallLable.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.EdibleWallLable.Location = new System.Drawing.Point(5, 110);
            this.EdibleWallLable.Name = "EdibleWallLable";
            this.EdibleWallLable.Size = new System.Drawing.Size(65, 13);
            this.EdibleWallLable.TabIndex = 28;
            this.EdibleWallLable.Text = "Edible Walls";
            // 
            // EdibleWallQuantityLable
            // 
            this.EdibleWallQuantityLable.AutoSize = true;
            this.EdibleWallQuantityLable.BackColor = System.Drawing.SystemColors.MenuText;
            this.EdibleWallQuantityLable.Location = new System.Drawing.Point(78, 110);
            this.EdibleWallQuantityLable.Name = "EdibleWallQuantityLable";
            this.EdibleWallQuantityLable.Size = new System.Drawing.Size(13, 13);
            this.EdibleWallQuantityLable.TabIndex = 27;
            this.EdibleWallQuantityLable.Text = "..";
            // 
            // EditScreenNameButton
            // 
            this.EditScreenNameButton.BackColor = System.Drawing.SystemColors.HighlightText;
            this.EditScreenNameButton.ForeColor = System.Drawing.SystemColors.ControlText;
            this.EditScreenNameButton.Location = new System.Drawing.Point(221, 95);
            this.EditScreenNameButton.Name = "EditScreenNameButton";
            this.EditScreenNameButton.Size = new System.Drawing.Size(53, 21);
            this.EditScreenNameButton.TabIndex = 26;
            this.EditScreenNameButton.Text = "Edit";
            this.EditScreenNameButton.UseVisualStyleBackColor = false;
            this.EditScreenNameButton.Click += new System.EventHandler(this.EditScreenNameButton_Click);
            // 
            // ScreenNameLabel
            // 
            this.ScreenNameLabel.AutoSize = true;
            this.ScreenNameLabel.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.ScreenNameLabel.Location = new System.Drawing.Point(5, 95);
            this.ScreenNameLabel.Name = "ScreenNameLabel";
            this.ScreenNameLabel.Size = new System.Drawing.Size(72, 13);
            this.ScreenNameLabel.TabIndex = 25;
            this.ScreenNameLabel.Text = "Screen Name";
            // 
            // ScreenName
            // 
            this.ScreenName.AutoSize = true;
            this.ScreenName.BackColor = System.Drawing.SystemColors.MenuText;
            this.ScreenName.Location = new System.Drawing.Point(78, 96);
            this.ScreenName.Name = "ScreenName";
            this.ScreenName.Size = new System.Drawing.Size(13, 13);
            this.ScreenName.TabIndex = 24;
            this.ScreenName.Text = "..";
            // 
            // LevelButton
            // 
            this.LevelButton.BackColor = System.Drawing.SystemColors.HighlightText;
            this.LevelButton.ForeColor = System.Drawing.SystemColors.ControlText;
            this.LevelButton.Location = new System.Drawing.Point(58, 14);
            this.LevelButton.Name = "LevelButton";
            this.LevelButton.Size = new System.Drawing.Size(53, 21);
            this.LevelButton.TabIndex = 9;
            this.LevelButton.Text = "Go";
            this.LevelButton.UseVisualStyleBackColor = false;
            this.LevelButton.Click += new System.EventHandler(this.LevelButton_Click);
            // 
            // screenNumbers
            // 
            this.screenNumbers.FormattingEnabled = true;
            this.screenNumbers.Location = new System.Drawing.Point(8, 14);
            this.screenNumbers.Name = "screenNumbers";
            this.screenNumbers.Size = new System.Drawing.Size(42, 21);
            this.screenNumbers.TabIndex = 8;
            // 
            // ScreensUp
            // 
            this.ScreensUp.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("ScreensUp.BackgroundImage")));
            this.ScreensUp.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.ScreensUp.FlatAppearance.BorderSize = 0;
            this.ScreensUp.ForeColor = System.Drawing.SystemColors.ActiveCaption;
            this.ScreensUp.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.ScreensUp.Location = new System.Drawing.Point(48, 42);
            this.ScreensUp.Name = "ScreensUp";
            this.ScreensUp.Size = new System.Drawing.Size(34, 33);
            this.ScreensUp.TabIndex = 7;
            this.ScreensUp.UseVisualStyleBackColor = true;
            this.ScreensUp.Click += new System.EventHandler(this.LevelUp);
            // 
            // ScreensDown
            // 
            this.ScreensDown.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("ScreensDown.BackgroundImage")));
            this.ScreensDown.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.ScreensDown.FlatAppearance.BorderSize = 0;
            this.ScreensDown.ForeColor = System.Drawing.SystemColors.ControlLight;
            this.ScreensDown.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.ScreensDown.Location = new System.Drawing.Point(8, 42);
            this.ScreensDown.Margin = new System.Windows.Forms.Padding(1);
            this.ScreensDown.Name = "ScreensDown";
            this.ScreensDown.Size = new System.Drawing.Size(34, 33);
            this.ScreensDown.TabIndex = 6;
            this.ScreensDown.UseVisualStyleBackColor = true;
            this.ScreensDown.Click += new System.EventHandler(this.LevelDown);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BackColor = System.Drawing.SystemColors.MenuText;
            this.label5.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label5.Location = new System.Drawing.Point(64, 213);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(13, 13);
            this.label5.TabIndex = 5;
            this.label5.Text = "..";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label6.Location = new System.Drawing.Point(5, 81);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(58, 13);
            this.label6.TabIndex = 2;
            this.label6.Text = "Screen No";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.BackColor = System.Drawing.SystemColors.MenuText;
            this.label7.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label7.Location = new System.Drawing.Point(5, 212);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(58, 13);
            this.label7.TabIndex = 4;
            this.label7.Text = "Square No";
            // 
            // LevelLabel
            // 
            this.LevelLabel.AutoSize = true;
            this.LevelLabel.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.LevelLabel.Location = new System.Drawing.Point(78, 80);
            this.LevelLabel.Name = "LevelLabel";
            this.LevelLabel.Size = new System.Drawing.Size(13, 13);
            this.LevelLabel.TabIndex = 3;
            this.LevelLabel.Text = "..";
            // 
            // statusStrip1
            // 
            this.statusStrip1.Location = new System.Drawing.Point(0, 700);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(1184, 22);
            this.statusStrip1.TabIndex = 23;
            this.statusStrip1.Text = "statusStrip1";
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.RectangleDrawing);
            this.groupBox3.Controls.Add(this.radioButton2);
            this.groupBox3.Controls.Add(this.radioButton1);
            this.groupBox3.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.groupBox3.Location = new System.Drawing.Point(820, 111);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(280, 75);
            this.groupBox3.TabIndex = 10;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Graphics";
            // 
            // RectangleDrawing
            // 
            this.RectangleDrawing.AutoSize = true;
            this.RectangleDrawing.Location = new System.Drawing.Point(6, 35);
            this.RectangleDrawing.Name = "RectangleDrawing";
            this.RectangleDrawing.Size = new System.Drawing.Size(148, 17);
            this.RectangleDrawing.TabIndex = 2;
            this.RectangleDrawing.TabStop = true;
            this.RectangleDrawing.Text = "Draw Collision Rectangles";
            this.RectangleDrawing.UseVisualStyleBackColor = true;
            this.RectangleDrawing.CheckedChanged += new System.EventHandler(this.RectangleDrawing_CheckedChanged);
            // 
            // radioButton2
            // 
            this.radioButton2.AutoSize = true;
            this.radioButton2.Location = new System.Drawing.Point(6, 53);
            this.radioButton2.Name = "radioButton2";
            this.radioButton2.Size = new System.Drawing.Size(87, 17);
            this.radioButton2.TabIndex = 1;
            this.radioButton2.TabStop = true;
            this.radioButton2.Text = "Add Enemies";
            this.radioButton2.UseVisualStyleBackColor = true;
            this.radioButton2.CheckedChanged += new System.EventHandler(this.radioButton2_CheckedChanged);
            // 
            // radioButton1
            // 
            this.radioButton1.AutoSize = true;
            this.radioButton1.Location = new System.Drawing.Point(6, 17);
            this.radioButton1.Name = "radioButton1";
            this.radioButton1.Size = new System.Drawing.Size(90, 17);
            this.radioButton1.TabIndex = 0;
            this.radioButton1.TabStop = true;
            this.radioButton1.Text = "Add Platforms";
            this.radioButton1.UseVisualStyleBackColor = true;
            this.radioButton1.CheckedChanged += new System.EventHandler(this.radioButton1_CheckedChanged);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label8.Location = new System.Drawing.Point(6, 151);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(63, 13);
            this.label8.TabIndex = 34;
            this.label8.Text = "Alchiem List";
            // 
            // AlchiemListLabel
            // 
            this.AlchiemListLabel.AutoSize = true;
            this.AlchiemListLabel.BackColor = System.Drawing.SystemColors.MenuText;
            this.AlchiemListLabel.Location = new System.Drawing.Point(79, 151);
            this.AlchiemListLabel.Name = "AlchiemListLabel";
            this.AlchiemListLabel.Size = new System.Drawing.Size(13, 13);
            this.AlchiemListLabel.TabIndex = 33;
            this.AlchiemListLabel.Text = "..";
            // 
            // MapMaker
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.MenuText;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.ClientSize = new System.Drawing.Size(1184, 722);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.menuStrip1);
            this.DoubleBuffered = true;
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "MapMaker";
            this.Text = "Map Maker";
            this.Paint += new System.Windows.Forms.PaintEventHandler(this.MapMaker_Paint);
            this.MouseDown += new System.Windows.Forms.MouseEventHandler(this.MapMaker_Down);
            this.MouseMove += new System.Windows.Forms.MouseEventHandler(this.MapMaker_MouseMove);
            this.MouseUp += new System.Windows.Forms.MouseEventHandler(this.MapMaker_MouseUp);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private MenuStrip menuStrip1;
        private GroupBox groupBox1;
        private ToolStripMenuItem fileToolStripMenuItem;
        private ToolStripMenuItem aboutToolStripMenuItem;
        private GroupBox groupBox2;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label LevelLabel;
        private Button ScreensDown;
        private ToolStripMenuItem NewMenuItem;
        private ToolStripMenuItem OpenMenuItem;
        private ToolStripMenuItem SaveMenuItem;
        private Button ScreensUp;
        private StatusStrip statusStrip1;
        private Button LevelButton;
        private ComboBox screenNumbers;
        private ToolStripMenuItem ClearMenuItem;
        private GroupBox groupBox3;
        private RadioButton radioButton2;
        private RadioButton radioButton1;
        private ToolStripMenuItem exitToolStripMenuItem;
        private RadioButton RectangleDrawing;
        private Label ScreenName;
        private Label ScreenNameLabel;
        private Label EdibleWallLable;
        private Label EdibleWallQuantityLable;
        private Button EditScreenNameButton;
        private Label RectangleListLabel;
        private Label RectangleListQuantityLabel;
        private Label TilesLabel;
        private Label TileQuantityLabel;
        private Label label8;
        private Label AlchiemListLabel;
    }
}

