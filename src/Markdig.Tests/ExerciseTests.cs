using NUnit.Framework;

namespace Markdig.Tests
{
    public class ExerciseTests
    {
        [TestCase("name = \"Dana\"")]  // המקרה מהבאג
        [TestCase("a < b")]
        [TestCase("x && y")]
        [TestCase("total = 5")]        // עובד כבר עכשיו
        public void ToPlainText_CodeBlock_KeepsAllCharacters(string code)
        {
            var text = Markdown.ToPlainText("```\n" + code + "\n```");

            Assert.AreEqual(code + "\n", text);
        }

        [Test]
        public void ToHtml_CodeBlock_StillEscapes()
        {
            var html = Markdown.ToHtml("```\nname = \"Dana\"\n```");

            Assert.AreEqual("<pre><code>name = &quot;Dana&quot;\n</code></pre>\n", html);
        }

        [Test]
        public void Parse_EmptyDocumentWithTrivia_DoesNotThrow()
        {
            var document = Markdown.Parse("", trackTrivia: true);

            Assert.IsNotNull(document);
        }

        [TestCase("\n")]
        [TestCase("\r\n")]
        public void LinkTitleKeepsNewLine(string newLine)
        {
            var html = Markdown.ToHtml($"[a](b 'one{newLine}two')");

            Assert.That(html, Does.Contain($"title=\"one{newLine}two\""));
        }

        [TestCase("\n")]
        [TestCase("\r\n")]
        public void LinkTitleKeepsNewLineWithTrivia(string newLine)
        {
            var pipeline = new MarkdownPipelineBuilder().EnableTrackTrivia().Build();

            var html = Markdown.ToHtml($"[a](b 'one{newLine}two')", pipeline);

            Assert.That(html, Does.Contain($"title=\"one{newLine}two\""));
        }

        [TestCase("-\n\n  foo", "<ul>\n<li></li>\n</ul>\n<p>foo</p>\n")]
        [TestCase("-\n\n-\n\n  foo", "<ul>\n<li></li>\n<li></li>\n</ul>\n<p>foo</p>\n")]
        public void EmptyListItemDoesNotSwallowParagraph(string markdown, string expected)
        {
            var html = Markdown.ToHtml(markdown);

            Assert.That(html, Is.EqualTo(expected));
        }
    }
}