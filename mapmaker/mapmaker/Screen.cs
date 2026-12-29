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
        public Screen()
        {
            InitaliseTiles();
        }

        [JsonProperty("name")] public string Name { get; set; }

        [JsonProperty("comment")] public string Comment { get; set; }

        [JsonProperty("tiles")] public List<Tile> Tiles { get; private set; } = new List<Tile>();

        [JsonProperty("rectangleList")] public List<Rectangle> RectangleList { get; set; } = new List<Rectangle>();
        [JsonProperty("edibleWall")] public List<Rectangle> EdibleWall { get; set;} = new List<Rectangle>();
        [JsonProperty("screenCounter")] public int ScreenCounter { get; set; } = 0;
        
        public List<Rectangle> Rectangles { get; } = new List<Rectangle>();
       
        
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
                    id = t.TileNumber,
                    sx = t.SX, sy = t.SY, sw = t.SW, sh = t.SH,
                    dx = t.DX, dy = t.DY, dw = t.DW, dh = t.DH
                })
                .ToList();

            if (tiles.Count == 0) tiles.Add(new { });
            return tiles;
        }

        public object ToJsonObject(int index)
        {
            return new
            {
                name = $"AboveMoonScreen{index}",
                comment = Comment,
                rectangleList = Rectangles.Select(r => new { x = r.X, y = r.Y, w = r.Width, h = r.Height }),
                enemies = new[] { new { } },
                tiles = BuildTiles()
            };
        }
    }
}