using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace mapmaker
{
    public class FileManager
    {
        private const int mTileWidth = 62;
        private const int mTileHeight = 49;
        private readonly Bitmap m_enemyBitmap;
        private readonly Bitmap m_standardLevelTiles;
        private readonly int m_numOfEditorButtons;
        private readonly List<Screen> m_screens;
        private Rectangle m_cloneRect = new Rectangle(0, 0, 62, 49);

        public FileManager(List<Screen> screens, int numButtons, Bitmap enemyBitmap, Bitmap standardLevelTiles)
        {
            m_screens = screens;
            m_numOfEditorButtons = numButtons;
            m_enemyBitmap = enemyBitmap;
            m_standardLevelTiles = standardLevelTiles;
        }

        public void ImportTextFile(string fileName)
        {
            var y = 30;
            var levelNumber = 0;
            var counterOfTilesPerLevel = 0;
            try
            {
                var wordFile = new StreamReader(fileName);
                string wordLine;
                while ((wordLine = wordFile.ReadLine()) != null)
                    ConvertToTiles(wordLine, ref y, ref levelNumber, ref counterOfTilesPerLevel);

                wordFile.Close();
            }
            catch (Exception e)
            {
                MessageBox.Show(@"The following error occured while attempting to read the file: " + e.Message);
            }
        }

        public void ImportJsonFile(string fileName)
        {
            try
            {
                // also unwraps the double-encoded files you've already saved
                var data = JArray.Parse(File.ReadAllText(fileName))
                    .Select(item => item.Type == JTokenType.String ? JObject.Parse((string)item ?? "") : item)
                    .Select(item => item.ToObject<ScreenData>())
                    .ToList();

                for (var i = 0; i < data.Count && i < m_screens.Count; i++)
                {
                    var screen = m_screens[i];
                    screen.Comment = data[i].Comment;
                    screen.Name = data[i].Name;
                    screen.ScreenCounter = data[i].ScreenCounter;
                    screen.EdibleWall = data[i].EdibleWall;
                    screen.Enemies = data[i].Enemies;
                    screen.Tiles.Clear();
                    screen.InitaliseTiles();
                    screen.RectangleList.Clear();
                    screen.Alchiems.Clear();
                    if (data[i].Alchiems != null) { 
                        screen.Alchiems = data[i].Alchiems;
                    }

                    foreach (var b in data[i].RectangleList.Where(b => b.right > 0))
                        screen.RectangleList.Add(new Rectangle(b.left, b.top, b.right, b.bottom));
                    
                    foreach (var d in data[i].Tiles)
                    {
                        // {} placeholder
                        if (d.SW == 0) continue;

                        var tile = screen.Tiles[d.DX / mTileWidth + d.DY / mTileHeight * 14];
                        tile.SX = d.SX;
                        tile.SY = d.SY;
                        tile.SW = d.SW;
                        tile.SH = d.SH;
                        tile.DX = d.DX;
                        tile.DY = d.DY;
                        tile.DW = d.DW;
                        tile.DH = d.DH;
                        tile.TileNumber = d.Id ?? d.SY / mTileHeight * m_numOfEditorButtons + d.SX / mTileWidth;

                        var sheet = tile.TileNumber >= 80 ? m_enemyBitmap : m_standardLevelTiles;
                        tile.BitmapTile = GetTile(sheet, new Rectangle(d.SX, d.SY, d.SW, d.SH));
                    }
                }
            }
            catch (Exception e)
            {
                MessageBox.Show(@"The following error occured while attempting to read the file: " + e.Message);
            }
        }

        private Bitmap GetTile(Bitmap sheet, Rectangle source)
        {
            var sheetBounds = new Rectangle(Point.Empty, sheet.Size);

            if (source.Width > 0 && source.Height > 0 && sheetBounds.Contains(source))
                return sheet.Clone(source, sheet.PixelFormat);

            return CreateMissingTile(
                source.Width > 0 ? source.Width : mTileWidth,
                source.Height > 0 ? source.Height : mTileHeight);
        }

        private Bitmap CreateMissingTile(int width, int height)
        {
            var bmp = new Bitmap(width, height);

            using (var g = Graphics.FromImage(bmp))
            using (var font = new Font("Arial", height * 0.6f, FontStyle.Bold, GraphicsUnit.Pixel))
            using (var format = new StringFormat())
            {
                format.Alignment = StringAlignment.Center;
                format.LineAlignment = StringAlignment.Center;
                var area = new Rectangle(0, 0, width, height);
                g.Clear(Color.Magenta);
                g.DrawRectangle(Pens.Black, 0, 0, width - 1, height - 1);
                g.DrawString("?", font, Brushes.Black, area, format);
            }

            return bmp;
        }
        
        private void ConvertToTiles(string wordLine, ref int y, ref int levelNumber, ref int counterOfTilesPerLevel)
        {
            var x = 0;
            int temp;
            bool enemyTile;
            var rowOfTiles = wordLine.Split(',');

            for (var i = 0; i < rowOfTiles.Length - 1; i++)
            {
                var tileNumber = int.Parse(rowOfTiles[i]);

                if (tileNumber != 4)
                {
                    if (tileNumber < 80)
                    {
                        enemyTile = false;
                        temp = tileNumber;
                    }
                    else
                    {
                        enemyTile = true;
                        temp = tileNumber;
                        tileNumber -= 80;
                    }

                    if (tileNumber < m_numOfEditorButtons && !enemyTile)
                    {
                        m_cloneRect = new Rectangle(mTileWidth * temp, mTileHeight * 0, mTileWidth, mTileHeight);
                        AddTile(x, y, tileNumber, counterOfTilesPerLevel, levelNumber, enemyTile);
                    }

                    if (tileNumber < m_numOfEditorButtons && enemyTile)
                    {
                        m_cloneRect = new Rectangle(mTileWidth * tileNumber, mTileHeight * 0, mTileWidth, mTileHeight);
                        AddTile(x, y, temp, counterOfTilesPerLevel, levelNumber, enemyTile);
                    }
                    else if (tileNumber >= m_numOfEditorButtons && tileNumber < m_numOfEditorButtons * 2)
                    {
                        temp = tileNumber - m_numOfEditorButtons * 1;
                        m_cloneRect = new Rectangle(mTileWidth * temp, mTileHeight * 1, mTileWidth, mTileHeight);
                        AddTile(x, y, tileNumber, counterOfTilesPerLevel, levelNumber, enemyTile);
                    }
                    else if (tileNumber >= m_numOfEditorButtons * 2 && tileNumber < m_numOfEditorButtons * 3)
                    {
                        temp = tileNumber - m_numOfEditorButtons * 2;
                        m_cloneRect = new Rectangle(mTileWidth * temp, mTileHeight * 2, mTileWidth, mTileHeight);
                        AddTile(x, y, tileNumber, counterOfTilesPerLevel, levelNumber, enemyTile);
                    }
                    else if (tileNumber >= m_numOfEditorButtons * 3 && tileNumber < m_numOfEditorButtons * 4)
                    {
                        temp = tileNumber - m_numOfEditorButtons * 3;
                        m_cloneRect = new Rectangle(mTileWidth * temp, mTileHeight * 3, mTileWidth, mTileHeight);
                        AddTile(x, y, tileNumber, counterOfTilesPerLevel, levelNumber, enemyTile);
                    }
                }

                x += mTileWidth;
                counterOfTilesPerLevel++;
            }

            y += mTileHeight;

            if (counterOfTilesPerLevel == 140)
            {
                levelNumber++;
                y = 30;
                counterOfTilesPerLevel = 0;
            }
        }

        private void AddTile(int x, int y, int tileNumber, int count, int level, bool enemy)
        {
            var cloneBitmap = !enemy
                ? m_standardLevelTiles.Clone(m_cloneRect, m_standardLevelTiles.PixelFormat)
                : m_enemyBitmap.Clone(m_cloneRect, m_enemyBitmap.PixelFormat);
            m_screens[level].Tiles[count].BitmapTile = cloneBitmap;
            m_screens[level].Tiles[count].DX = x;
            m_screens[level].Tiles[count].DY = y;
            m_screens[level].Tiles[count].TileNumber = tileNumber;
        }

        public void ExportTextFile(string fileName)
        {
            var count = 0;
            var lineToOutput = new string[1];
            try
            {
                var outputFile = new StreamWriter(fileName, false);
                foreach (var screen in m_screens)
                {
                    for (var i = 0; i < screen.Tiles.Count; i += 14)
                    {
                        lineToOutput[0] = screen.GetDataAsString(i) + "//" + count;
                        outputFile.WriteLine(lineToOutput[0]);
                    }

                    count++;
                }

                outputFile.Close();
            }
            catch (Exception e)
            {
                MessageBox.Show(@"Exception occurred while saving file: " + e);
            }
        }

        public void ExportJsonFile(string fileName)
        {
            try
            {
                var data = m_screens.Select((screen, i) => screen.ToJsonObject()).ToList();
                File.WriteAllText(fileName, JsonConvert.SerializeObject(data, Formatting.Indented));
            }
            catch (Exception e)
            {
                MessageBox.Show(@"Exception occurred while saving file: " + e);
            }
        }

        private class Box
        {
            public int left;
            public int top;
            public int right;
            public int bottom;
        }

        public class EdibleWallData
        {
            public int left;
            public int top;
            public int right;
            public int bottom;
            public int [] tileIds;
            public int otherScreen;
            public int [] otherTiles; 
        }

        public class EnemyData
        {
            public string name;
            public int x;
            public int y;
            public int speed;
        }

        public class AlchiemData
        {
            public string Type;
            public string Colour;
            public int left;
            public int top;
            public int right;
            public int bottom;
        }

        private class TileData
        {
            public int? Id;
            public int SX;
            public int SY;
            public int SW;
            public int SH;
            public int DX;
            public int DY;
            public int DW;
            public int DH;
        }

        private class ScreenData
        {
            public string Name;
            public string Comment;
            public int ScreenCounter;
            public List<Box> RectangleList;
            public List<TileData> Tiles;
            public List<EdibleWallData> EdibleWall;
            public List<EnemyData> Enemies;
            public List<AlchiemData> Alchiems;
        }
    }
}