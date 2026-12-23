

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
    }
}