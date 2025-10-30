using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace html_practicode
{
    internal class HtmlElement
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public List<string> Attributes { get; set; } 
        public List<string> Classes { get; set; }
        public string InnerHtml { get; set; } = "";
        public HtmlElement Parent { get; set; }
        public List<HtmlElement> Children { get; set; }
        public HtmlElement()
        {
            Children = new List<HtmlElement>();
            Attributes = new List<string>();
            Classes = new List<string>();
        }
        public IEnumerable<HtmlElement> Descendants()
        {
            foreach (var child in Children)
            {
                yield return child;

                foreach (var desc in child.Descendants())
                    yield return desc;
            }
        }
        public IEnumerable<HtmlElement> Ancestors()
        {
            var current = this.Parent;
            while (current != null)
            {
                yield return current;
                current = current.Parent;
            }
        }
    }
}
