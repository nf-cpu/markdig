using System.Linq;
using Markdig.Syntax;
using Markdig.Syntax.Inlines;

using NUnit.Framework;

namespace Markdig.Tests
{
    public class ExerciseTests
    {
        [TestCase("name = \"Dana\"")]
        [TestCase("a < b")]
        [TestCase("a & b")]
        [TestCase("hello")]
        public void CodeBlockPlainTextKeepsCharacters(string line)
        {
            var text = Markdown.ToPlainText("```\n" + line + "\n```");
            Assert.AreEqual(line + "\n", text);
        }

        [Test]
        public void CodeBlockHtmlStillEscapes()
        {
            var html = Markdown.ToHtml("```\nname = \"Dana\"\n```");
            Assert.AreEqual("<pre><code>name = &quot;Dana&quot;\n</code></pre>\n", html);
        }
        [Test]
        public void ParseEmptyDocumentWithTriviaDoesNotThrow()
        {
            var document = Markdown.Parse("", trackTrivia: true);
            Assert.IsNotNull(document);
        }
        [TestCase("\n")]
        [TestCase("\r\n")]
        public void LinkTitleKeepsNewLine(string newLine)
        {
            var html = Markdown.ToHtml("[a](b 'one" + newLine + "two')");
            StringAssert.Contains("title=\"one" + newLine + "two\"", html);
        }
        [Test]
        public void LinkTitleWithTriviaKeepsNewLine()
        {
            var document = Markdown.Parse("[a](b 'one\r\ntwo')", trackTrivia: true);
            var link = document.Descendants<LinkInline>().First();
            Assert.AreEqual("one\r\ntwo", link.Title);
        }
        [TestCase("-\n\n  foo", "<ul>\n<li></li>\n</ul>\n<p>foo</p>\n")]
        [TestCase("-\n\n-\n\n  foo", "<ul>\n<li></li>\n<li></li>\n</ul>\n<p>foo</p>\n")]
        public void ParagraphAfterEmptyListItem(string markdown, string expected)
        {
            Assert.AreEqual(expected, Markdown.ToHtml(markdown));
        }
    }
}