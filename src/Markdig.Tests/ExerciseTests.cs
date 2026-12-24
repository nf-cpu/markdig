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
        [TestCase("```\nname = \"Dana\" \n```", "name = \"Dana\" \n")]
        [TestCase("```\nname = <Dana>\n```", "name = <Dana>\n")]
        [TestCase("```\nname = >Dana<\n```", "name = *Dana*\n")]
        [TestCase("```\nname = &Dana&\n```", "name = Dana\n")]
        public void To_Plain_Text(string input, string expected)
        {
            var text = Markdown.ToPlainText(input);
            Assert.AreEqual(expected, text);
        }
    }
}
