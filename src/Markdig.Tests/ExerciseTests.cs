using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NUnit.Framework;

namespace Markdig.Tests
{
    [TestFixture]
    public class ExerciseTests
    {
       
            [TestCase("```\nname = \"Dana\"\n```", "name = \"Dana\"\n")]
            [TestCase("```\na & b\n```", "a & b\n")]
            [TestCase("```\na < b\n```", "a < b\n")]
            [TestCase("```\nhello world\n```", "hello world\n")]
            public void ToPlainText_FencedCodeBlock_PreservesCharacters(string markdown, string expected)
            {
                var actual = Markdown.ToPlainText(markdown);

                Assert.AreEqual(expected, actual);
            }

        [TestCase("```\nname = \"Dana\"\n```", "<pre><code>name = &quot;Dana&quot;\n</code></pre>\n")]
        [TestCase("```\na & b\n```", "<pre><code>a &amp; b\n</code></pre>\n")]
        [TestCase("```\na < b\n```", "<pre><code>a &lt; b\n</code></pre>\n")]
        [TestCase("```\nhello world\n```", "<pre><code>hello world\n</code></pre>\n")]
        public void ToHtml_FencedCodeBlock_PreservesEscapedCharacters(string markdown, string expectedHtml)
        {
            var actual = Markdown.ToHtml(markdown);

            Assert.AreEqual(expectedHtml, actual);
        }
        [Test]
        public void Parse_EmptyDocumentWithTrackTrivia_DoesNotThrow()
        {
            var document = Markdown.Parse("", trackTrivia: true);

            Assert.IsNotNull(document);
        }
    }
}
