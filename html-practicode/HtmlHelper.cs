using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace html_practicode
{
    internal class HtmlHelper
    {
        private readonly static HtmlHelper instance = new HtmlHelper();
        public static HtmlHelper Instance=>instance;
        public string[] TagitWith { get; set; }
        public string[] TagitWithout { get; set; }
        private HtmlHelper()
        {
            string file1Path = Path.Combine(AppContext.BaseDirectory, "HtmlTags.json");
            string file2Path = Path.Combine(AppContext.BaseDirectory, "HtmlVoidTags.json");

            string json1=File.ReadAllText(file1Path);
            string json2=File.ReadAllText(file2Path);
            TagitWith = JsonSerializer.Deserialize<string[]>(json1);
            TagitWithout = JsonSerializer.Deserialize<string[]>(json2);
        }
    }
}
