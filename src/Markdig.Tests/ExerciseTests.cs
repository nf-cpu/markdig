using NUnit.Framework;
using System.Linq;
using Markdig.Syntax;
using Markdig.Syntax.Inlines;

namespace Markdig.Tests
{
    public class ExerciseTests
    {
        [TestCase("name = \"Dana\"")]
        [TestCase("a < b")]
        [TestCase("a > b")]
        [TestCase("a & b")]
        [TestCase("a = 'x'")]
        public void ToPlainText_CodeBlock_KeepsAllCharacters(string code)
        {
            // Arrange
            var markdown = "```\n" + code + "\n```";
            // Act
            var text = Markdown.ToPlainText(markdown);
            // Assert
            Assert.AreEqual(code + "\n", text);
        }

        [Test]
        public void ToHtml_CodeBlock_StillEscapesCharacters()
        {
            var html = Markdown.ToHtml("```\nname = \"Dana\" < > &\n```");
            Assert.AreEqual("<pre><code>name = &quot;Dana&quot; &lt; &gt; &amp;\n</code></pre>\n", html);
        }

        [Test]
        public void Parse_EmptyDocumentWithTrivia_DoesNotThrow()
        {
            var document = Markdown.Parse("", trackTrivia: true);
            Assert.IsNotNull(document);
        }

        [TestCase("\n")]
        [TestCase("\r\n")]
        public void ToHtml_LinkTitle_KeepsSingleNewLine(string newLine)
        {
            var html = Markdown.ToHtml("[a](b 'one" + newLine + "two')");
            Assert.AreEqual("<p><a href=\"b\" title=\"one" + newLine + "two\">a</a></p>\n", html);
        }

        [TestCase("\n")]
        [TestCase("\r\n")]
        public void Parse_LinkTitleWithTrivia_KeepsSingleNewLine(string newLine)
        {
            var document = Markdown.Parse("[a](b 'one" + newLine + "two')", trackTrivia: true);
            var link = document.Descendants<LinkInline>().First();
            Assert.AreEqual("one" + newLine + "two", link.Title);
        }


        [TestCase("-\n\n-\n\n  foo", "<ul>\n<li></li>\n<li></li>\n</ul>\n<p>foo</p>\n")]
        [TestCase("-\n\n  foo", "<ul>\n<li></li>\n</ul>\n<p>foo</p>\n")]
        public void ToHtml_EmptyListItem_DoesNotSwallowParagraph(string markdown, string expected)
        {
            Assert.AreEqual(expected, Markdown.ToHtml(markdown));
        }
    }
}