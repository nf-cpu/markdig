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
        [TestCase("```\nname = \"Dana\"\n```", "name = \"Dana\"\n")]
        [TestCase("```\na < b && c > d\n```", "a < b && c > d\n")]
        [TestCase("```\n'single'\n```", "'single'\n")]
        [TestCase("```\nplain text\n```", "plain text\n")]
        public void Bug1_ToPlainText_CodeBlock_PreservesCharacters(string markdown, string expected)
        {
            var actual = Markdown.ToPlainText(markdown);
            Assert.AreEqual(expected, actual);
        }
        [Test]
        public void Bug2_ParseEmptyDocument_WithTrackTrivia_DoesNotThrow()
        {
            var document = Markdown.Parse("", trackTrivia: true);
            Assert.That(document, Is.Not.Null);
        }
    }
}
