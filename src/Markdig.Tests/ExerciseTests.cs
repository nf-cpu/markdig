using NUnit.Framework;

namespace Markdig.Tests
{
    public class ExerciseTests
    {
        [TestCase("name = \"Dana\"")]
        [TestCase("x < y")]
        [TestCase("a & b")]
        [TestCase("hello world")]
        public void ToPlainText_CodeBlock_KeepsCharacters(string code)
        {
            var text = Markdown.ToPlainText("```\n" + code + "\n```");

            Assert.AreEqual(code + "\n", text);
        }

        [Test]
        public void ToHtml_CodeBlock_EscapesCharacters()
        {
            var html = Markdown.ToHtml("```\nname = \"Dana\"\n```");

            Assert.AreEqual("<pre><code>name = &quot;Dana&quot;\n</code></pre>\n", html);
        }
        [Test]
        public void Parse_EmptyDocument_WithTrackTrivia_DoesNotThrow()
        {
            var document = Markdown.Parse("", trackTrivia: true);

            Assert.IsNotNull(document);
        }
        [TestCase("\n")]
        [TestCase("\r\n")]
        public void ToHtml_LinkTitle_KeepsNewLine(string newLine)
        {
            var html = Markdown.ToHtml("[a](b 'one" + newLine + "two')");

            StringAssert.Contains("title=\"one" + newLine + "two\"", html);
        }
        [TestCase("\n")]
        [TestCase("\r\n")]
        public void ToHtml_LinkTitle_WithTrackTrivia_KeepsNewLine(string newLine)
        {
            var pipeline = new MarkdownPipelineBuilder().EnableTrackTrivia().Build();

            var html = Markdown.ToHtml("[a](b 'one" + newLine + "two')", pipeline);

            StringAssert.Contains("title=\"one" + newLine + "two\"", html);
        }

        [TestCase("-\n\n  foo", "<ul>\n<li></li>\n</ul>\n<p>foo</p>\n")]
        [TestCase("-\n\n-\n\n  foo", "<ul>\n<li></li>\n<li></li>\n</ul>\n<p>foo</p>\n")]
        public void ToHtml_EmptyListItem_DoesNotSwallowParagraph(string markdown, string expected)
        {
            var html = Markdown.ToHtml(markdown);

            Assert.AreEqual(expected, html);
        }
    }

}
