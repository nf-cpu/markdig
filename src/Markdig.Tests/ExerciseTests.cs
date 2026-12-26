using Markdig.Syntax;
using Markdig.Syntax.Inlines;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
        [TestCase("\n", "one\ntwo")]
        [TestCase("\r\n", "one\r\ntwo")]
        public void LinkTitle_NewlineInTitle_DoesNotDuplicateNewline(string lineEnding, string expectedTitle)
        {
            var markdown = $"[a](b 'one{lineEnding}two')";
            var html = Markdown.ToHtml(markdown);

            StringAssert.Contains($"title=\"{expectedTitle}\"", html);
        }
        [Test]
        public void LinkTitleTrivia_NewlineInTitle_DoesNotDuplicateNewline()
        {
            var markdown = "[a](b 'one\r\ntwo')";
            var document = Markdown.Parse(markdown, trackTrivia: true);

            var link = document.Descendants<LinkInline>().First();
            Assert.AreEqual("one\r\ntwo", link.Title);
        }
        [Test]
        public void List_SingleEmptyItemFollowedByIndentedParagraph_IsOutsideList()
        {
            var markdown = "-\n\n  foo";
            var html = Markdown.ToHtml(markdown).Replace("\r\n", "\n");

            Assert.AreEqual("<ul>\n<li></li>\n</ul>\n<p>foo</p>\n", html);
        }

        [Test]
        public void List_TwoEmptyItemsFollowedByIndentedParagraph_DoesNotSwallowParagraph()
        {
            var markdown = "-\n\n-\n\n  foo";
            var html = Markdown.ToHtml(markdown).Replace("\r\n", "\n");

            Assert.AreEqual("<ul>\n<li></li>\n<li></li>\n</ul>\n<p>foo</p>\n", html);
        }
    }
}
