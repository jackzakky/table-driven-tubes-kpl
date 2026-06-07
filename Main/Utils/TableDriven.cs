using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Main.Utils
{
    public class FieldConfig
    {
        public string label { get; set; }
        public string property { get; set; }

        [JsonPropertyName("readonly")]
        public bool Readonly { get; set; }
    }

    public class TableConfig
    {
        public List<FieldConfig> fields { get; set; }
    }

    public static class TableDriven
    {
        public static TableConfig LoadConfig(string path)
        {
            if (!File.Exists(path)) return null;
            try
            {
                var json = File.ReadAllText(path);
                var options = new JsonSerializerOptions()
                {
                    PropertyNameCaseInsensitive = true
                };
                return JsonSerializer.Deserialize<TableConfig>(json, options);
            }
            catch
            {
                return null;
            }
        }
    }
}
