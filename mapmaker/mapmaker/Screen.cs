using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using Newtonsoft.Json;

namespace mapmaker
{
    [Serializable]
    public class Screen
    {
        public Screen(int count)
        {
            ScreenCounter = count;
            InitaliseTiles();
        }

        [JsonProperty("name")] public string Name { get; set; } = "";
        [JsonProperty("comment")] public string Comment { get; set; } = "";
        [JsonProperty("screenCounter")] public int ScreenCounter { get; set; }
        [JsonProperty("tiles")] public List<Tile> Tiles { get; private set; } = new List<Tile>();
        [JsonProperty("rectangleList")] public List<Rectangle> RectangleList { get; set; } = new List<Rectangle>();
        [JsonProperty("edibleWall")] public List<FileManager.EdibleWallData> EdibleWall { get; set;} = new List<FileManager.EdibleWallData>();
        [JsonProperty("enemies")] public List<FileManager.EnemyData> Enemies { get; set; } = new List<FileManager.EnemyData>();
        [JsonProperty("alchiems")] public List<FileManager.AlchiemData> Alchiems { get; set; } = new List<FileManager.AlchiemData>();

        public void InitaliseTiles()
        {
            for (var i = 0; i < 140; i++) Tiles.Add(new Tile(4));
        }

        public string GetDataAsString(int count)
        {
            var sb = new StringBuilder();
            for (var j = count; j < 14 + count; j++) sb.Append(Tiles[j].TileNumber + ",");
            return sb.ToString();
        }

        private List<object> BuildTiles()
        {
            var tiles = Tiles
                // not TileNumber != 4, which drops a real tile
                .Where(t => t.BitmapTile != null)
                .Select(t => (object)new
                {
                    sx = t.SX, sy = t.SY, sw = t.SW, sh = t.SH,
                    dx = t.DX, dy = t.DY, dw = t.DW, dh = t.DH
                })
                .ToList();

            if (tiles.Count == 0) tiles.Add(new { });
            return tiles;
        }

        public object ToJsonObject()
        {
            return new
            {
                name = Name,
                comment = Comment,
                screenCounter = ScreenCounter,
                rectangleList = RectangleList.Select(r => new { left = r.X, top = r.Y, right = r.Width, bottom = r.Height }),
                enemies = Enemies,
                edibleWall = EdibleWall,
                tiles = BuildTiles(),
                alchiems = Alchiems,
            };
        }
    }
}