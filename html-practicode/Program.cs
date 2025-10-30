


using html_practicode;
using System.IO;
using System.Text.RegularExpressions;

var html = await Load("https://www.hachtava.co.il/typing-eng.html");
var cleanHtml = Regex.Replace(html, @"\s{2,}", " ");
var pattern = @"(<[^>]+>|[^<]+)";
var result = new List<string>();
foreach (Match match in Regex.Matches(cleanHtml, pattern))
{
    string part = match.Value.Trim();
    if (!string.IsNullOrEmpty(part))
        result.Add(part);
}
HtmlHelper h=HtmlHelper.Instance;
HtmlElement tree=BuildTree(result,h);
//Console.WriteLine("Tree built. Sample tags:");
//foreach (var el in tree.Descendants().Take(10))
//{
//    Console.WriteLine($"<{el.Name}> id={el.Id} class={string.Join(',', el.Classes)} inner={el.InnerHtml?.Trim()}");
//}

var selector = Selector.Parse("div #templatemo_menu");
var res = tree.Query(selector);
foreach (var el in res)
{
    Console.WriteLine(ToHtml(el));
}
async Task<string> Load(string url)
{
    HttpClient client = new HttpClient();
    client.DefaultRequestHeaders.Add("User-Agent", "Mozilla/5.0");
    var response = await client.GetAsync(url);
    var html = await response.Content.ReadAsStringAsync();
    return html;
}
static void Print(HtmlElement element, int level = 0)
{
    string indent = new string(' ', level * 2);
    Console.WriteLine($"{indent}<{element.Name}>");

    if (!string.IsNullOrEmpty(element.InnerHtml))
        Console.WriteLine($"{indent}  Text: {element.InnerHtml}");

    foreach (var child in element.Children)
        Print(child, level + 1);
}
static List<string> ExtractAttributes(string tagContent)
{
    var attributes = new List<string>();
    var regex = new Regex(@"([a-zA-Z-]+)\s*=\s*""([^""]*)""");

    foreach (Match match in regex.Matches(tagContent))
    {
        attributes.Add($"{match.Groups[1].Value}=\"{match.Groups[2].Value}\"");
    }

    return attributes;
}
static string ExtractId(string tagContent)
{
    var regex = new Regex(@"id\s*=\s*""([^""]*)""");
    var match = regex.Match(tagContent);
    return match.Success ? match.Groups[1].Value : null;
}
static List<string> ExtractClasses(string tagContent)
{
    var regex = new Regex(@"class\s*=\s*""([^""]*)""");
    var match = regex.Match(tagContent);
    if (!match.Success) return new List<string>();

    string allClasses = match.Groups[1].Value;
    return new List<string>(allClasses.Split(' ', StringSplitOptions.RemoveEmptyEntries));
}
static string ToHtml(HtmlElement el)
{
    string attrs = string.Join(" ", el.Attributes);
    string open = string.IsNullOrEmpty(attrs) ? $"<{el.Name}>" : $"<{el.Name} {attrs}>";
    string children = string.Concat(el.Children.Select(c => ToHtml(c)));
    string inner = el.InnerHtml ?? "";
    string close = $"</{el.Name}>";
    return $"{open}{inner}{children}{close}";
}
HtmlElement BuildTree(List<string> parts, HtmlHelper helper)
{
    HtmlElement root = new HtmlElement { Name = "root" };
    HtmlElement current = root;

    foreach (var part in parts)
    {
        string trimmed = part.Trim();

        if (string.IsNullOrEmpty(trimmed))
            continue;
        else if (trimmed.StartsWith("</"))
        {
            if (current?.Parent != null)
                current = current.Parent;
            else
                current = root;
        }
        else if (trimmed.StartsWith("<") && trimmed.EndsWith(">"))
        {
            string tagContent = trimmed.Trim('<', '>');
            string tagName = tagContent.Split(' ')[0];
            bool selfClosing = tagContent.EndsWith("/") || helper.TagitWithout.Contains(tagName);
            tagContent = tagContent.TrimEnd('/').Trim();
            
            if (helper.TagitWith.Contains(tagName) || helper.TagitWithout.Contains(tagName))
            {
                HtmlElement element = new HtmlElement();
                element.Name = tagName;
                element.Parent = current;

                element.Attributes = ExtractAttributes(tagContent);
                element.Classes = ExtractClasses(tagContent);
                element.Id = ExtractId(tagContent);

                current.Children.Add(element);

                if (!selfClosing && !helper.TagitWithout.Contains(tagName))
                {
                    current = element; 
                }
            }
        }
        else
        {
            current.InnerHtml += trimmed;
        }
    }

    return root;
}