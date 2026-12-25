using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using NUnit.Framework;

namespace Markdig.Tests
{
    public class ExerciseTests
    {
        [TestCase("name = \"Dana\"")]
        [TestCase("miryam&miri")]
        [TestCase("a < b")]
        [TestCase("hello world")]
        public void ToPlainText_CodeBlock_KeepsCharacters(string code)
        {
            var text = Markdown.ToPlainText("```\n" + code + "\n```");

            Assert.That(text, Is.EqualTo(code + "\n"));
        }

        [Test]
        public void ToHtml_CodeBlock_StillEscapesCharacters()
        {
            var html = Markdown.ToHtml("```\nname = \"Dana\"\n```");

            Assert.That(html, Is.EqualTo("<pre><code>name = &quot;Dana&quot;\n</code></pre>\n"));
        }
        [Test]
        public void Parse_EmptyDocument_WithTrackTrivia_DoesNotThrow()
        {
            Assert.DoesNotThrow(() => Markdown.Parse("", trackTrivia: true));
        }
    }
}
