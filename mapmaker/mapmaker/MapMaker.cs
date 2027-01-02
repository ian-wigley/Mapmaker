//////////////////////////////////////////////////////////////
//                                                          //
// Map Maker                                                //
//                                                          //
// Written by Ian Wigley Dec 2009 - Dec 2020                //
//                                                          //
// Version 1.4                                              //
//                                                          //
//////////////////////////////////////////////////////////////

using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace mapmaker
{
    public partial class MapMaker : Form
    {
        private const int m_tileWidth = 62;
        private const int m_tileHeight = 49;
        private const int m_noOfScreens = 256 + 1;

        private const int m_numButtonsX = 19;
        private const int m_numButtonsY = 4;
        private const int m_numberOfEnemyButtons = 9;
        private const int m_numberOfLevelButtons = 76;
        private readonly Button[] m_enemyButton;
        private readonly List<Bitmap> m_enemyButtons = new List<Bitmap>();

        private readonly FileManager m_fileManager;
        private readonly Bitmap m_grid = new Bitmap(808, 640);

        private readonly Point m_gridPos = new Point(0, 0);

        private readonly Button[] m_levelButton;

        private readonly List<Bitmap> m_levelButtons = new List<Bitmap>();
        private readonly Rectangle m_redraw = new Rectangle(0, 30, 1808, 900);

        private readonly int m_screenDisplayX;
        private readonly List<Screen> m_screens = new List<Screen>();
        private readonly Bitmap m_smallEnemyButtonTiles = new Bitmap("enemy_tiles_small.png");
        private readonly Bitmap m_smallLevelButtonTiles = new Bitmap("underground_tiles.png");

        private readonly Bitmap m_standardEnemyTiles = new Bitmap("enemy_tiles.png");
        private readonly Bitmap m_standardLevelTiles = new Bitmap("underground_tiles_small.png");
        private readonly Random random = new Random();
        private Rectangle dragRect;

        private Point dragStart;
        private bool dragging;

        private bool m_areMoving;
        private int m_asciiCode;
        private Bitmap m_cloneBitmap;

        private Rectangle m_cloneRect = new Rectangle(0, 0, 62, 49);
        private bool m_drawRectangles;

        private int m_gridSquareNumber;
        private int m_level;
        private bool m_platforms = true;

        private int m_screenshotStartX;
        private int m_screenshotStartY;

        private TextBox editBox;
        private readonly ToolTip m_tileTip = new ToolTip();
        private readonly Timer m_hoverTimer = new Timer { Interval = 500 };
        private readonly ContextMenuStrip m_tileMenu = new ContextMenuStrip();
        private Point m_hoverPoint;
        private Tile m_menuTile;

        public MapMaker()
        {
            Rectangle buttonRect;
            //m_numButtonsX = 19;
            //m_numButtonsY = 4;

            CreateBitmapGrid();

            // Calculate the Width & Height of each tile for buttons.
            m_screenDisplayX = (m_smallLevelButtonTiles.Width - 20) / m_numButtonsX;
            var screenDisplayY = m_smallLevelButtonTiles.Height / m_numButtonsY;

            m_levelButton = new Button[m_numberOfLevelButtons];
            m_enemyButton = new Button[m_numberOfEnemyButtons];

            var j = 0;
            var count = 0;
            var buttonYpos = 525;
            for (var h = 0; h < m_numButtonsY; h++)
            {
                for (var i = 0; i < m_numButtonsX; i++)
                {
                    buttonRect = new Rectangle(i * 43, j, m_screenDisplayX, screenDisplayY);
                    var cloneScreenDisplay =
                        m_smallLevelButtonTiles.Clone(buttonRect, m_smallLevelButtonTiles.PixelFormat);
                    m_levelButton[count] = new Button
                    {
                        Location = new Point(i * (m_screenDisplayX + 8), buttonYpos),
                        Name = "button" + i,
                        Size = new Size(m_screenDisplayX + 0, screenDisplayY + 4),
                        UseVisualStyleBackColor = true,
                        BackgroundImage = cloneScreenDisplay
                    };
                    m_levelButtons.Add(cloneScreenDisplay);
                    m_levelButton[count].Tag = count;
                    m_levelButton[count].Click += ClickHandler;
                    Controls.Add(m_levelButton[count]);
                    count++;
                }

                j += screenDisplayY;
                buttonYpos += 40;
            }

            j = 0;
            buttonYpos = 0;
            count = 0;
            for (var i = 0; i < m_numberOfEnemyButtons; i++)
            {
                buttonRect = new Rectangle(i * 43, j, m_screenDisplayX, screenDisplayY);
                var cloneEnemyDisplay = m_smallEnemyButtonTiles.Clone(buttonRect, m_smallEnemyButtonTiles.PixelFormat);
                m_enemyButton[count] = new Button
                {
                    Location = new Point(i * (m_screenDisplayX + 8), buttonYpos),
                    Name = "button" + i,
                    Size = new Size(m_screenDisplayX + 0, screenDisplayY + 4),
                    UseVisualStyleBackColor = true,
                    BackgroundImage = cloneEnemyDisplay
                };
                m_enemyButtons.Add(cloneEnemyDisplay);
                m_enemyButton[count].Tag = count;
                m_enemyButton[count].Click += ClickHandler;
                count++;
            }

            InitializeComponent();

            radioButton1.Checked = true;

            for (var i = 0; i < m_noOfScreens; i++)
            {
                m_screens.Add(new Screen(i));
                screenNumbers.Items.Add(i);
                screenNumbers.Text = @"0";
            }

            // SaveMenuItem.Enabled = false;
            m_fileManager = new FileManager(m_screens, m_numButtonsX, m_standardEnemyTiles, m_standardLevelTiles);

            SetUpTileInfo();

        }

        private void MapMaker_MouseMove(object sender, MouseEventArgs e)
        {
            if (m_drawRectangles)
            {
                if (!dragging) return;
                dragRect = Rectangle.FromLTRB(
                    Math.Min(dragStart.X, e.X), Math.Min(dragStart.Y, e.Y),
                    Math.Max(dragStart.X, e.X), Math.Max(dragStart.Y, e.Y));
                Invalidate();
            }
            else
            {
                label3.Text = e.X.ToString();
                label4.Text = e.Y.ToString();
                m_screenshotStartX = e.X;
                m_screenshotStartY = e.Y;
                Invalidate(m_redraw);
            }
        }

        private void MapMaker_Paint(object sender, PaintEventArgs e)
        {
            var tileCount = 0;
            e.Graphics.DrawImage(m_grid, m_gridPos);

            foreach (var t in m_screens[m_level].Tiles)
            {
                if (m_screens[m_level].Tiles[tileCount].BitmapTile != null)
                    e.Graphics.DrawImage(t.BitmapTile, t.DX, t.DY);

                if (tileCount == m_screens[m_level].Tiles.Count) tileCount = 0;

                tileCount += 1;
            }

            if (m_areMoving) e.Graphics.DrawImage(m_cloneBitmap, m_screenshotStartX, m_screenshotStartY);

            LevelLabel.Text = m_level.ToString();
            label5.Text = m_gridSquareNumber.ToString();


            if (!m_drawRectangles) return;
            foreach (var r in m_screens[m_level].RectangleList)
                e.Graphics.DrawRectangle(Pens.Red, r);

            if (!dragging) return;
            using (var pen = new Pen(Color.Yellow))
            {
                pen.DashStyle = DashStyle.Dash;
                e.Graphics.DrawRectangle(pen, dragRect);
            }
        }

        // Get our mouse x & y co-ord's if no tile is selected to be placed on the grid i.e. it's null
        // remove it from our list & from the screen.
        private void MapMaker_Down(object sender, MouseEventArgs e)
        {
            if (m_drawRectangles)
            {
                // right-click deletes a box
                if (e.Button == MouseButtons.Right)
                {
                    m_screens[m_level].RectangleList.RemoveAll(r => r.Contains(e.Location));
                    Invalidate();
                }
                else if (e.Button == MouseButtons.Left)
                {
                    dragging = true;
                    dragStart = e.Location;
                    dragRect = Rectangle.Empty;
                }
            }
            else
            {
                if (e.Button == MouseButtons.Right)
                {
                    if (m_cloneBitmap == null) ShowTileMenu(e.Location);
                    return;
                }
                m_screenshotStartX = e.X;
                m_screenshotStartY = e.Y;
                if (m_cloneBitmap != null) return;
                SnapToGrid(e);
                m_screens[m_level].Tiles[m_gridSquareNumber].BitmapTile = null;
                m_screens[m_level].Tiles[m_gridSquareNumber].TileNumber = 4;
            }
        }

        private void MapMaker_MouseUp(object sender, MouseEventArgs e)
        {
            if (m_drawRectangles)
            {
                if (!dragging || e.Button != MouseButtons.Left) return;
                dragging = false;

                var snapped = Snap(dragRect);
                if (!snapped.IsEmpty) m_screens[m_level].RectangleList.Add(snapped);
                Invalidate();
            }
            else
            {
                // check mouse x & y co-ords
                if (e.X < 0 || e.X > 804 || e.Y < 30 || e.Y > 521)
                {
                    m_cloneBitmap = null;
                    m_areMoving = false;
                }

                if (e.Button == MouseButtons.Left && m_cloneBitmap != null)
                {
                    SnapToGrid(e);
                    m_screens[m_level].Tiles[m_gridSquareNumber].BitmapTile = m_cloneBitmap;
                    m_screens[m_level].Tiles[m_gridSquareNumber].TileNumber = m_asciiCode;

                    // Set the source image locations
                    m_screens[m_level].Tiles[m_gridSquareNumber].SX = m_cloneRect.X;
                    m_screens[m_level].Tiles[m_gridSquareNumber].SY = m_cloneRect.Y;
                    m_screens[m_level].Tiles[m_gridSquareNumber].SW = m_cloneBitmap.Width;
                    m_screens[m_level].Tiles[m_gridSquareNumber].SH = m_cloneBitmap.Height;

                    // Set the Destination Tile locations
                    m_screens[m_level].Tiles[m_gridSquareNumber].DX = m_screenshotStartX;
                    m_screens[m_level].Tiles[m_gridSquareNumber].DY = m_screenshotStartY;
                }

                if (e.Button != MouseButtons.Right) return;
                m_cloneBitmap = null;
                m_areMoving = false;
            }
        }

        private void StartMoving()
        {
            m_cloneBitmap = m_platforms ? m_standardLevelTiles.Clone(m_cloneRect, m_standardLevelTiles.PixelFormat) : 
                m_standardEnemyTiles.Clone(m_cloneRect, m_standardEnemyTiles.PixelFormat);

            m_areMoving = true;
        }

        private void SnapToGrid(MouseEventArgs e)
        {
            // The menu bar pinches 30 pixels from the top of the screen !!
            const int menuBarFudgeFactor = 30;
            for (var i = 0; i < 13 * m_tileWidth; i += m_tileWidth)
            for (var j = 0 + menuBarFudgeFactor; j < 10 * m_tileHeight; j += m_tileHeight)
                if (e.X >= i && e.X < i + m_tileWidth && e.Y >= j && e.Y < j + m_tileHeight)
                {
                    m_screenshotStartX = i;
                    m_screenshotStartY = j;
                    m_gridSquareNumber = i / m_tileWidth + j / m_tileHeight * 14;
                }
        }

        // Create a bitmap grid
        private void CreateBitmapGrid()
        {
            // Horizontal Lines
            for (var x = 0; x < 13 * m_tileWidth; x++)
            for (var y = 30; y < 11 * m_tileHeight; y += m_tileHeight)
                m_grid.SetPixel(x, y, Color.White);

            // Vertical Lines
            for (var x = 0; x < 14 * m_tileWidth; x += m_tileWidth)
            for (var y = 30; y < 10 * m_tileHeight + 30; y++)
                m_grid.SetPixel(x, y, Color.White);
        }

        // Method to handle the event of a button being clicked in our List of Buttons
        private void ClickHandler(object sender, EventArgs e)
        {
            // Get the TAG number of the button pressed
            var tagger = ((Button)sender).Tag.ToString();

            int tagNumber;
            var nextLine = 0;
            tagNumber = int.Parse(tagger);

            if (m_platforms)
            {
                if (tagNumber < m_numButtonsX)
                {
                    nextLine = 0;
                }
                else if (tagNumber < m_numButtonsX * 2)
                {
                    tagNumber -= 19 * 1;
                    nextLine += m_tileHeight * 1;
                }
                else if (tagNumber < m_numButtonsX * 3)
                {
                    tagNumber -= 19 * 2;
                    nextLine += m_tileHeight * 2;
                }
                else if (tagNumber < m_numButtonsX * 4)
                {
                    tagNumber -= 19 * 3;
                    nextLine += m_tileHeight * 3;
                }

                m_asciiCode = int.Parse(tagger);
                m_cloneRect = new Rectangle(m_tileWidth * tagNumber, nextLine, m_tileWidth, m_tileHeight);
                StartMoving();
            }
            else
            {
                // TODO check the below
                // If the button pressed is less than the number of enemies then make
                // it addable to the map.
                if (tagNumber >= 9) return;
                nextLine = 0;
                m_asciiCode = int.Parse(8 + tagger);
                m_cloneRect = new Rectangle(m_tileWidth * tagNumber, nextLine, m_tileWidth, m_tileHeight);
                StartMoving();
            }
        }

        private void NewMenuItem_Click(object sender, EventArgs e)
        {
            // Not currently implemented
        }

        private void OpenMenuItem_Click(object sender, EventArgs e)
        {
            var openFileDialog = new OpenFileDialog
            {
                Title = @"Map Maker",
                InitialDirectory = @"*.*",
                Filter = @"All files (*.*; *.txt; *.json)|*.*; *.txt; *.json",
                // Filter = @"All files (*.json)|*.json|All files (*.txt)|*.txt",
                FilterIndex = 2,
                RestoreDirectory = true
            };

            if (openFileDialog.ShowDialog() != DialogResult.OK) return;
            var extension = Path.GetExtension(openFileDialog.FileName).ToLowerInvariant();
            switch (extension)
            {
                case ".txt":
                    m_fileManager.ImportTextFile(openFileDialog.FileName);
                    break;
                case ".json":
                    m_fileManager.ImportJsonFile(openFileDialog.FileName);
                    Invalidate();
                    break;
            }
            UpdateScreenInformation();
        }

        private void SaveMenuItem_Click(object sender, EventArgs e)
        {
            var saveFileDialog = new SaveFileDialog
            {
                Title = @"Map Maker",
                InitialDirectory = @"*.*",
                Filter = @"All files (*.*; *.txt; *.json)|*.*; *.txt; *.json",
                // Filter = @"All files (*.*)|*.*|Text (*.txt)|*.txt|Json (*.json)|*.json",
                FilterIndex = 2,
                RestoreDirectory = true
            };

            if (saveFileDialog.ShowDialog() != DialogResult.OK) return;
            if (saveFileDialog.FileName.ToLowerInvariant().Contains(".txt"))
                m_fileManager.ExportTextFile(saveFileDialog.FileName);
            else if (saveFileDialog.FileName.ToLowerInvariant().Contains(".json"))
                m_fileManager.ExportJsonFile(saveFileDialog.FileName);
        }

        private void LevelButton_Click(object sender, EventArgs e)
        {
            m_level = int.Parse(screenNumbers.SelectedItem.ToString());
            UpdateScreenInformation();
            Invalidate();
        }

        private void ClearMenuItem_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show(this,
                @"Do you want to close without saving ?",
                @"Close", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
            if (result != DialogResult.OK) return;
            foreach (var screen in m_screens)
            {
                screen.Tiles.Clear();
                screen.InitaliseTiles();
            }

            Invalidate();
            SaveMenuItem.Enabled = false;
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            m_platforms = true;
            foreach (var button in m_levelButton) button.Visible = true;
            Invalidate();
        }

        private void RectangleDrawing_CheckedChanged(object sender, EventArgs e)
        {
            m_drawRectangles = !m_drawRectangles;
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            m_platforms = false;

            foreach (var button in m_levelButton) button.Visible = false;

            for (var i = 0; i < m_enemyButton.Length; i++)
            {
                m_enemyButton[i].Location = new Point(i * (m_screenDisplayX + 8), 525);
                Controls.Add(m_enemyButton[i]);
            }

            Invalidate();
        }

        private void exitToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void LevelDown(object sender, EventArgs e)
        {
            if (m_level > 0)
            {
                m_level--;
                UpdateScreenInformation();
                Invalidate();
                return;
            }
            if (m_level != 0) return;
            m_level = m_noOfScreens - 1;
            Invalidate();
        }

        private void LevelUp(object sender, EventArgs e)
        {
            m_level = (m_level + 1) % m_noOfScreens;
            UpdateScreenInformation();
            Invalidate();
        }

        private Rectangle Snap(Rectangle selection)
        {
            return (from t in m_screens[m_level].Tiles
                where t.BitmapTile != null
                select VisibleBounds(t)
                into
                    art
                where !art.IsEmpty &&
                      art.IntersectsWith(selection)
                select art).Aggregate(
                Rectangle.Empty, (current, art) => 
                    current.IsEmpty ? art : Rectangle.Union(current, art));
        }

        // Screen area covered by the tile's non-transparent pixels
        private Rectangle VisibleBounds(Tile t)
        {
            var bmp = t.BitmapTile;
            int left = bmp.Width, top = bmp.Height, right = 0, bottom = 0;

            for (var y = 0; y < bmp.Height; y++)
            for (var x = 0; x < bmp.Width; x++)
            {
                if (bmp.GetPixel(x, y).A == 0) continue;
                left = Math.Min(left, x);
                top = Math.Min(top, y);
                right = Math.Max(right, x + 1);
                bottom = Math.Max(bottom, y + 1);
            }

            return right == 0
                ? Rectangle.Empty
                : Rectangle.FromLTRB(t.DX + left, t.DY + top, t.DX + right, t.DY + bottom);
        }

        private void UpdateScreenInformation()
        {
            LevelLabel.Text = m_level.ToString();
            EdibleWallQuantityLable.Text = m_screens[m_level].EdibleWall.Count.ToString();
            RectangleListQuantityLabel.Text = m_screens[m_level].RectangleList.Count.ToString();
            ScreenName.Text = m_screens[m_level].Name;
            TileQuantityLabel.Text = m_screens[m_level].Tiles.Count.ToString();
            AlchiemListLabel.Text = m_screens[m_level].Alchiems.Count.ToString();
        }

        private void EditScreenNameButton_Click(object sender, EventArgs e)
        {
            if (editBox == null)
            {
                editBox = new TextBox
                {
                    Text = ScreenName.Text,
                    Location = ScreenName.Location,
                    Width = Math.Max(ScreenName.Width, 100),
                    Font = ScreenName.Font
                };
                ScreenName.Parent.Controls.Add(editBox);
                editBox.BringToFront();
                ScreenName.Visible = false;
                editBox.Focus();
                editBox.SelectAll();
                EditScreenNameButton.Text = "Save";
            }
            else
            {
                ScreenName.Text = editBox.Text;
                m_screens[m_level].Name = editBox.Text;
                AcceptButton = EditScreenNameButton;
                ScreenName.Visible = true;
                editBox.Dispose();
                editBox = null;
                AcceptButton = null;
                EditScreenNameButton.Text = "Edit";
            }
        }

        private void SetUpTileInfo()
        {
            MouseMove += (s, e) =>
            {
                if (e.Location == m_hoverPoint) return;
                m_hoverPoint = e.Location;
                HideTileTip();
                m_hoverTimer.Start();
            };
            MouseLeave += (s, e) => HideTileTip();

            m_hoverTimer.Tick += (s, e) =>
            {
                m_hoverTimer.Stop();
                var tile = TileAt(m_hoverPoint);
                if (tile != null && !m_areMoving && !m_tileMenu.Visible)
                    m_tileTip.Show(Describe(tile), this,
                        m_hoverPoint.X + 16, m_hoverPoint.Y + 16, 5000);
            };

            m_tileMenu.Items.Add("Copy tile info", null,
                (s, e) => Clipboard.SetText(Describe(m_menuTile)));
            m_tileMenu.Items.Add("Delete tile", null, (s, e) =>
            {
                m_menuTile.BitmapTile = null;
                m_menuTile.TileNumber = 4;
                Invalidate();
            });
            m_tileMenu.Items.Add("Add Tile to Alchiem List", null, (s, e) => 
            {
                var tile = TileAt(m_hoverPoint);
                var alchiem = new FileManager.AlchiemData
                {
                    Colour = "Blue",
                    Type = "Master"
                };
                m_screens[m_level].Alchiems.Add(alchiem);
            });
        }

        private void HideTileTip()
        {
            m_hoverTimer.Stop();
            m_tileTip.Hide(this);
        }

        private Tile TileAt(Point p)
        {
            if (p.X < 0 || p.Y < 30) return null;
            int col = p.X / m_tileWidth, row = (p.Y - 30) / m_tileHeight;
            if (col >= 13 || row >= 10) return null;

            var tile = m_screens[m_level].Tiles[row * 14 + col];
            return tile.BitmapTile == null ? null : tile;
        }

        private string Describe(Tile t)
        {
            return $"Tile: {t.TileNumber}\n" +
                   $"Source: {t.SX}, {t.SY} ({t.SW} x {t.SH})\n" +
                   $"Destination: {t.DX}, {t.DY}";
        }

        private void ShowTileMenu(Point p)
        {
            HideTileTip();
            m_menuTile = TileAt(p);
            if (m_menuTile != null) m_tileMenu.Show(this, p);
        }
    }
}