using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace html_practicode
{
    internal static class HtmlQueryExtensions
    {
        public static HashSet<HtmlElement> Query(this HtmlElement root, Selector selector)
        {
            var result = new HashSet<HtmlElement>();
            QueryRecursive(root, selector, result);
            return result;
        }

        private static void QueryRecursive(HtmlElement element, Selector selector, HashSet<HtmlElement> results)
        {
            var all = element.Descendants().Append(element);

            var filtered = all.Where(el =>
                (selector.TagName == null || el.Name.Equals(selector.TagName, StringComparison.OrdinalIgnoreCase)) &&
                (selector.Id == null || el.Id == selector.Id) &&
                (!selector.Classes.Any() || selector.Classes.All(c => el.Classes.Contains(c)))
            );

            if (selector.Child == null)
            {
                foreach (var f in filtered)
                    results.Add(f);
            }
            else
            {
                foreach (var f in filtered)
                    QueryRecursive(f, selector.Child, results);
            }
        }
    }
}
