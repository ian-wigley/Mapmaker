using System;
using System.Drawing;
using Newtonsoft.Json;

namespace mapmaker
{
    [Serializable]
    public class Tile
    {
        public Tile(int tileNumber)
        {
            TileNumber = tileNumber;
        }

        [JsonIgnore]
        public int TileNumber { get; set; }
        
        [JsonIgnore] public Bitmap BitmapTile { get; set; }

        [JsonProperty("_comment")] public string Comment { get; set; }

        [JsonProperty("sx")] public int SX { get; set; }

        [JsonProperty("sy")] public int SY { get; set; }

        [JsonProperty("sw")] public int SW { get; set; }

        [JsonProperty("sh")] public int SH { get; set; }

        [JsonProperty("dx")] public int DX { get; set; }

        [JsonProperty("dy")] public int DY { get; set; }

        [JsonProperty("dw")] public int DW { get; set; }

        [JsonProperty("dh")] public int DH { get; set; }
    }
}