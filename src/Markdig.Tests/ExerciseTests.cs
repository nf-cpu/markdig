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
    }

}
