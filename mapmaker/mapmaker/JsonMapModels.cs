// using System.Collections.Generic;
// using System.IO;
// using Newtonsoft.Json;
//
// namespace mapmaker
// {
//     public class JsonTile
//     {
//         [JsonProperty("_comment")] 
//         public string Comment { get; set; }
//         [JsonProperty("sx")] 
//         public int SX { get; set; }
//         [JsonProperty("sy")] 
//         public int SY { get; set; }
//         [JsonProperty("sw")] 
//         public int SW { get; set; }
//         [JsonProperty("sh")] 
//         public int SH { get; set; }
//         [JsonProperty("dx")] 
//         public int DX { get; set; }
//         [JsonProperty("dy")] 
//         public int DY { get; set; }
//         [JsonProperty("dw")] 
//         public int DW { get; set; }
//         [JsonProperty("dh")] 
//         public int DH { get; set; }
//     }
//
//     public class JsonScreen
//     {
//         [JsonProperty("name")] 
//         public string Name { get; set; }
//         [JsonProperty("comment")] 
//         public string Comment { get; set; }
//         [JsonProperty("tiles")] 
//         public List<JsonTile> Tiles { get; set; } = new List<JsonTile>();
//     }
//
//     // public static class JsonMapLoader
//     // {
//     //     // The file is a JSON array of screens. Leading BOM / invisible characters are stripped
//     //     // because they are the usual cause of "Unexpected character ... line 2, position 5".
//     //     public static List<JsonScreen> Load(string fileName)
//     //     {
//     //         var json = File.ReadAllText(fileName);
//     //         json = json.TrimStart('\uFEFF', '\u200B', '\u00A0', ' ', '\t', '\r', '\n');
//     //
//     //         var screens = JsonConvert.DeserializeObject<List<JsonScreen>>(json);
//     //         return screens ?? new List<JsonScreen>();
//     //     }
//     // }
// }

