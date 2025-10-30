using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace html_practicode
{
    internal class Selector
    {
        public string TagName { get; set; }
        public string Id { get; set; }
        public List<string> Classes { get; set; }= new List<string>();
        public Selector Parent { get; set; }
        public Selector Child { get; set; }
        public static Selector Parse(string query)
        {
            HtmlHelper helper = HtmlHelper.Instance;
            var parts = query.Split(' ', System.StringSplitOptions.RemoveEmptyEntries);
            Selector root = new Selector();
            Selector current = root;
            foreach (var part in parts)
            {
                Selector sel = new Selector();
                var regex = new Regex(@"([a-zA-Z0-9]+)|([#.][a-zA-Z0-9_-]+)");
                foreach (Match match in regex.Matches(part))
                {
                    var token = match.Value;

                    if (token.StartsWith("#"))
                        sel.Id = token.Substring(1);
                    else if (token.StartsWith("."))
                        sel.Classes.Add(token.Substring(1));
                    else if (helper.TagitWith.Contains(token.ToLower()))
                        sel.TagName = token.ToLower();
                }
                current.Child = sel;
                sel.Parent = current;
                current = sel;
            }
            return root.Child;
        }
        public override string ToString()
        {
            string cls = Classes.Count > 0 ? "." + string.Join(".", Classes) : "";
            string id = string.IsNullOrEmpty(Id) ? "" : "#" + Id;
            return $"{TagName}{id}{cls}";
        }
    }
}

