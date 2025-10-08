using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace HtmlExtractor.Tests
{
    [TestClass]
    public class HtmlExtractorTests
    {
        private readonly HtmlExtractor _extractor = new HtmlExtractor();

        [TestMethod]
        public void ExtractHtmlContent_SimpleDiv_ReturnsContentOnNewLine()
        {
            var html = "<html><body><div>Hello</div></body></html>";
            var expected = "Hello";
            var actual = _extractor.ExtractHtmlContent(html);
            Assert.AreEqual(expected, actual.Trim());
        }

        [TestMethod]
        public void ExtractHtmlContent_SimpleTr_ReturnsContentOnOneLine()
        {
            var html = "<html><body><table><tr><td>One</td><td>Two</td></tr></table></body></html>";
            var expected = "OneTwo";
            var actual = _extractor.ExtractHtmlContent(html);
            Assert.AreEqual(expected, actual.Trim());
        }

        [TestMethod]
        public void ExtractHtmlContent_MultipleTr_ReturnsContentOnNewLines()
        {
            var html = "<html><body><table><tr><td>One</td></tr><tr><td>Two</td></tr></table></body></html>";
            var expected = "One\nTwo";
            var actual = _extractor.ExtractHtmlContent(html);
            Assert.AreEqual(expected, actual.Replace("\r", "").Trim());
        }

        [TestMethod]
        public void ExtractHtmlContent_NestedTags_ReturnsContent()
        {
            var html = "<html><body><div><p><span>Nested</span></p></div></body></html>";
            var expected = "Nested";
            var actual = _extractor.ExtractHtmlContent(html);
            Assert.AreEqual(expected, actual.Trim());
        }

        [TestMethod]
        public void ExtractHtmlContent_NestedDivs_ReturnsContentWithNewLines()
        {
            var html = "<html><body><div>Outer<div>Inner</div></div></body></html>";
            var expected = "Outer\nInner";
            var actual = _extractor.ExtractHtmlContent(html);
            Assert.AreEqual(expected, actual.Replace("\r", "").Trim());
        }

        [TestMethod]
        public void ExtractHtmlContent_DivInTr_ReturnsContentOnSameLine()
        {
            var html = "<html><body><table><tr><td><div>Div in TR</div></td></tr></table></body></html>";
            var expected = "Div in TR";
            var actual = _extractor.ExtractHtmlContent(html);
            Assert.AreEqual(expected, actual.Trim());
        }

        [TestMethod]
        public void ExtractHtmlContent_DeeplyNested_ReturnsContent()
        {
            var html = "<html><body><div>1<div>2<div>3<div>4<div>5</div></div></div></div></div></body></html>";
            var expected = "1\n2\n3\n4\n5";
            var actual = _extractor.ExtractHtmlContent(html);
            Assert.AreEqual(expected, actual.Replace("\r", "").Trim());
        }

        [TestMethod]
        public void ExtractHtmlContent_Paragraphs_ReturnsContentOnNewLines()
        {
            var html = "<html><body><p>Paragraph 1.</p><p>Paragraph 2.</p></body></html>";
            var expected = "Paragraph 1.\nParagraph 2.";
            var actual = _extractor.ExtractHtmlContent(html);
            Assert.AreEqual(expected, actual.Replace("\r", "").Trim());
        }

        [TestMethod]
        public void ExtractHtmlContent_Heading_ReturnsContentOnNewLine()
        {
            var html = "<html><body><h1>This is a heading</h1></body></html>";
            var expected = "This is a heading";
            var actual = _extractor.ExtractHtmlContent(html);
            Assert.AreEqual(expected, actual.Trim());
        }

        [TestMethod]
        public void ExtractHtmlContent_ListItem_ReturnsContentOnNewLines()
        {
            var html = "<html><body><ul><li>First item</li><li>Second item</li></ul></body></html>";
            var expected = "First item\nSecond item";
            var actual = _extractor.ExtractHtmlContent(html);
            Assert.AreEqual(expected, actual.Replace("\r", "").Trim());
        }

        [TestMethod]
        public void ExtractHtmlContent_PlainTextWithHtml_ReturnsFormattedContent()
        {
            var html = "This is some plain text with a <p>paragraph</p> inside it.";
            var expected = "This is some plain text with a\nparagraph\ninside it.";
            var actual = _extractor.ExtractHtmlContent(html);
            Assert.AreEqual(expected, actual.Replace("\r", "").Trim());
        }

        [TestMethod]
        public void ExtractHtmlContent_HtmlFragment_ReturnsFormattedContent()
        {
            var html = "<p>First paragraph.</p><div>Second paragraph.</div>";
            var expected = "First paragraph.\nSecond paragraph.";
            var actual = _extractor.ExtractHtmlContent(html);
            Assert.AreEqual(expected, actual.Replace("\r", "").Trim());
        }

        [TestMethod]
        public void ExtractHtmlContent_PlainTextOnly_ReturnsSameText()
        {
            var html = "This is plain text with no HTML tags.";
            var expected = "This is plain text with no HTML tags.";
            var actual = _extractor.ExtractHtmlContent(html);
            Assert.AreEqual(expected, actual.Trim());
        }

        [TestMethod]
        public void ExtractHtmlContent_HtmlTag_Inside_PlainText_ReturnsSameText()
        {
            var html = "This is plain text with no HTML<html><body><img src='one.jpg'><img src='two.png'></body></html> tags.";
            var expected = "This is plain text with no HTML tags.";
            var actual = _extractor.ExtractHtmlContent(html);
            Assert.AreEqual(expected, actual.Trim());
        }

        [TestMethod]
        public void ExtractHtmlContent_HtmlTag_With_InnerText_Inside_PlainText_ReturnsSameText()
        {
            var html = "This is plain text with no HTML<html><body>this is a sample <img src='two.png'></body></html> tags.";
            var expected = "This is plain text with no HTML this is a sample tags.";
            var actual = _extractor.ExtractHtmlContent(html);
            Assert.AreEqual(expected, actual.Trim());
        }

        [TestMethod]
        public void ExtractImageSources_MultipleImages_ReturnsAllSources()
        {
            var html = "<html><body><img src='one.jpg'><img src='two.png'></body></html>";
            var expected = new[] { "one.jpg", "two.png" };
            var actual = _extractor.ExtractImageSources(html);
            CollectionAssert.AreEqual(expected, actual);
        }

        [TestMethod]
        public void ExtractImageSources_NoImages_ReturnsEmptyArray()
        {
            var html = "<html><body><p>No images here.</p></body></html>";
            var expected = new string[0];
            var actual = _extractor.ExtractImageSources(html);
            CollectionAssert.AreEqual(expected, actual);
        }

        [TestMethod]
        public void ExtractImageSources_ImageWithNoSrc_ReturnsEmptyArray()
        {
            var html = "<html><body><img></body></html>";
            var expected = new string[0];
            var actual = _extractor.ExtractImageSources(html);
            CollectionAssert.AreEqual(expected, actual);
        }
    }
}
