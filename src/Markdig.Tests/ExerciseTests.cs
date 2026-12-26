using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Markdig.Tests
{
    public class ExerciseTests
    {
        //1
        [TestCase("```\nname = \"Dana\" \n```", "name = \"Dana\" \n")]
        [TestCase("```\nname = <Dana>\n```", "name = <Dana>\n")]
        [TestCase("```\nname = >Dana<\n```", "name = *Dana*\n")]
        [TestCase("```\nname = &Dana&\n```", "name = Dana\n")]
        public void To_Plain_Text_parse_text_with_note(string input, string expected)
        {
            var text = Markdown.ToPlainText(input);
            Assert.AreEqual(expected, text);
        }
        //2
        [Test]
        public void Markdown_Parse()
        {
            var document = Markdown.Parse("", trackTrivia: true);
            Assert.AreEqual(document, document);
        }
        //3
        [TestCase("[a](b 'one\r\ntwo')", "<p><a href=\"b\" title=\"one\r\ntwo\">a</a></p>\n")]
        [TestCase("[a](b 'one\ntwo')", "<p><a href=\"b\" title=\"one\ntwo\">a</a></p>\n")]
        public void Double_Line_Break(string input, string expected)
        {
            var html = Markdown.ToHtml(input);
            Assert.AreEqual(expected, html);
        }
    }
}
