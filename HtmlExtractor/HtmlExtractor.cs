using HtmlAgilityPack;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace HtmlExtractor
{
    public class HtmlExtractor
    {
        private readonly HashSet<string> _blockLevelTags = new HashSet<string>
        {
            "address", "article", "aside", "blockquote", "canvas", "dd", "div", "dl", "dt", "fieldset",
            "figcaption", "figure", "footer", "form", "h1", "h2", "h3", "h4", "h5", "h6", "header",
            "hr", "li", "main", "nav", "noscript", "ol", "p", "pre", "section", "table", "tfoot", "ul", "video", "tr"
        };

        public string ExtractHtmlContent(string html)
        {
            var doc = new HtmlDocument();
            doc.LoadHtml(html);
            var rootNode = doc.DocumentNode;
            if (rootNode == null) return string.Empty;

            var sb = new StringBuilder();
            RecursiveExtract(rootNode, sb, 0);

            // Final cleanup: remove leading/trailing whitespace and collapse multiple newlines.
            var result = sb.ToString().Trim();
            return Regex.Replace(result, @"(\r\n|\n|\r)\s*", Environment.NewLine);
        }

        private void RecursiveExtract(HtmlNode node, StringBuilder sb, int level)
        {
            // Increased recursion limit to handle full documents starting from the root.
            if (level > 10) return;

            // Pre-order traversal action for block-level elements
            if (level > 0 && IsBlockLevel(node))
            {
                // Ensure there's a newline before this block, if needed.
                if (sb.Length > 0 && !sb.ToString().EndsWith(Environment.NewLine))
                {
                    // Trim any trailing space from the previous element before adding a newline.
                    if (sb.Length > 0 && sb[sb.Length - 1] == ' ')
                    {
                        sb.Length--;
                    }
                    sb.AppendLine();
                }
            }

            // Process child nodes
            foreach (var child in node.ChildNodes)
            {
                if (child.NodeType == HtmlNodeType.Text)
                {
                    // First, decode any HTML entities.
                    var deEntitizedText = HtmlEntity.DeEntitize(child.InnerText);
                    // Normalize all whitespace (spaces, tabs, newlines) to a single space, then trim any leading/trailing space.
                    var text = Regex.Replace(deEntitizedText, @"\s+", " ").Trim();

                    if (!string.IsNullOrEmpty(text))
                    {
                        sb.Append(text);
                        // Add a trailing space to separate words, *unless* we are inside a TR.
                        if (!IsDescendantOf(child, "tr"))
                        {
                            sb.Append(" ");
                        }
                    }
                }
                else if (child.NodeType == HtmlNodeType.Element)
                {
                    RecursiveExtract(child, sb, level + 1);
                }
            }

            // Post-order traversal action for block-level elements (ensures newline after)
            if (level > 0 && IsBlockLevel(node))
            {
                if (sb.Length > 0 && !sb.ToString().EndsWith(Environment.NewLine))
                {
                    if (sb.Length > 0 && sb[sb.Length - 1] == ' ')
                    {
                        sb.Length--;
                    }
                    sb.AppendLine();
                }
            }
        }

        private bool IsBlockLevel(HtmlNode node)
        {
            return _blockLevelTags.Contains(node.Name);
        }

        private bool IsDescendantOf(HtmlNode node, string tagName)
        {
            return node.Ancestors(tagName).Any();
        }

        public string[] ExtractImageSources(string html)
        {
            var doc = new HtmlDocument();
            doc.LoadHtml(html);

            var imageSources = new System.Collections.Generic.List<string>();
            var imgNodes = doc.DocumentNode.SelectNodes("//img");
            if (imgNodes != null)
            {
                foreach (var imgNode in imgNodes)
                {
                    var src = imgNode.GetAttributeValue("src", "");
                    if (!string.IsNullOrEmpty(src))
                    {
                        imageSources.Add(src);
                    }
                }
            }

            return imageSources.ToArray();
        }
    }
}
