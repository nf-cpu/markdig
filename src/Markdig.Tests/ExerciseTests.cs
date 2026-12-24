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
        [TestCase("[a](b \"one\ntwo\")", "title=\"one\ntwo\"")]
        [TestCase("[a](b \"one\r\ntwo\")", "title=\"one\ntwo\"")]
        public void Bug3_LinkTitle_LineEndings_ShouldNotDuplicate(
            string markdown, string expectedTitle)
        {
            var html = Markdown.ToHtml(markdown);

            Assert.That(html, Does.Contain(expectedTitle));
            Assert.That(html, Does.Not.Contain("one\n\ntwo"));
            Assert.That(html, Does.Not.Contain("one\r\n\ntwo"));
        }
        [Test]
        public void Bug3_LinkTitle_LineEndings_TrackTrivia_ShouldNotDuplicate()
        {
            var pipeline = new MarkdownPipelineBuilder()
                .EnableTrackTrivia()
                .Build();

            var markdown = "[a](b \"one\r\ntwo\")";
            var html = Markdown.ToHtml(markdown, pipeline);

            Assert.That(html, Does.Contain("one\ntwo"));
            Assert.That(html, Does.Not.Contain("one\n\ntwo"));
            Assert.That(html, Does.Not.Contain("one\r\n\ntwo"));
        }
        [Test]
        public void Fix4_EmptyListItems_ShouldNotAbsorbFollowingParagraph()
        {
            var markdown = "-\n\n-\n\n  foo";
            var html = Markdown.ToHtml(markdown).Replace("\r\n", "\n");

            Assert.That(html, Is.EqualTo(
                "<ul>\n" +
                "<li></li>\n" +
                "<li></li>\n" +
                "</ul>\n" +
                "<p>foo</p>\n"));
        }

        [Test]
        public void Fix4_SingleEmptyListItem_ShouldNotAbsorbFollowingParagraph()
        {
            var markdown = "-\n\n  foo";
            var html = Markdown.ToHtml(markdown).Replace("\r\n", "\n");

            Assert.That(html, Is.EqualTo(
                "<ul>\n" +
                "<li></li>\n" +
                "</ul>\n" +
                "<p>foo</p>\n"));
        }
    }
}
