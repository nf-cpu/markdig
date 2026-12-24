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
        [TestCase("```\n<x>\n```", "<x>\n")]
        [TestCase("```\na & b\n```", "a & b\n")]
        [TestCase("```\nx = 5\n```", "x = 5\n")]
        public void ToPlainText_CodeBlock_KeepsSpecialCharacters(string markdown, string expected)
        {
            var result = Markdown.ToPlainText(markdown);
            Assert.AreEqual(expected, result);
        }

        [Test]
        public void ToHtml_CodeBlock_KeepsExistingEscaping()
        {
            var markdown = "```\nname = \"Dana\"\n<x>\na & b\n```";
            var expected = "<pre><code>name = &quot;Dana&quot;\n&lt;x&gt;\na &amp; b\n</code></pre>\n";
            var result = Markdown.ToHtml(markdown);
            Assert.AreEqual(expected, result);
        }
        [Test]
        public void Parse_EmptyDocument_TrackTrivia()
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
        public void ToHtml_LinkTitleTrivia_KeepsSingleNewLine(string newLine)
        {
            var pipeline = new MarkdownPipelineBuilder().EnableTrackTrivia().Build();
            var markdown = "[a](b 'one" + newLine + "two')";
            var html = Markdown.ToHtml(markdown, pipeline);
            Assert.AreEqual("<p><a href=\"b\" title=\"one" + newLine + "two\">a</a></p>\n", html);
        }
        //[TestCase("-\n\n  foo", "<ul>\n<li></li>\n</ul>\n<p>foo</p>\n")]
        [TestCase("-\n\n-\n\n  foo", "<ul>\n<li></li>\n<li></li>\n</ul>\n<p>foo</p>\n")]
        public void ToHtml_EmptyListThenIndentedParagraph(string markdown, string expected)
        {
            var html = Markdown.ToHtml(markdown);
            Assert.AreEqual(expected, html);
        }
    }
}
