using NUnit.Framework;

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
    }
}