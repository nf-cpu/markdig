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
    }
}