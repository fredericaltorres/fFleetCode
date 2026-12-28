using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace fFleetCode.text_justification_tests
{
    // https://leetcode.com/problems/text-justification/description/
    public class Solution
    {
        public IList<string> FullJustify(string[] words, int maxWidth)
        {
            var r = new List<string>();
            var currentLine = "";
            var x = 0;
            while(x < words.Length)
            {
                var word = words[x];
                if (currentLine.Length + word.Length <= maxWidth)
                {
                    currentLine += word;
                    currentLine += " ";
                    x++;
                }
                else
                {
                    currentLine = JustifyLine(currentLine.Trim(), maxWidth);
                    r.Add(currentLine);
                    currentLine = "";
                }
            }
            r.Add(currentLine.PadRight(maxWidth));
            return r;
        }

        private string JustifyLine(string currentLine, int maxWidth)
        {
            var spaceCounter = 2;
            var words = currentLine.Split((new List<string>() { " " }).ToArray(), StringSplitOptions.RemoveEmptyEntries).ToList();
            while (ComputeLineLen(words) < maxWidth)
            {
                for(var i = 0; i < words.Count-1; i++)
                {
                    words[i] = words[i] + " "; 
                    if(ComputeLineLen(words) >= maxWidth)
                        return string.Join(string.Empty, words);
                }
            }
            return currentLine;
        }

        private int ComputeLineLen(List<string> words)
        {
            var newLine = string.Join("", words);
            return newLine.Length;
        }
    }


    [TestClass]
    public sealed class FullJustifySuite
    {
        [TestMethod]
        public void FullJustifyTest()
        {
            var words = new List<string>  { "This", "is", "an", "example", "of", "text", "justification." };
            var maxWidth = 16;
            var result = new Solution().FullJustify(words.ToArray(), maxWidth);
            foreach(var r in result)
                Assert.AreEqual(maxWidth, r.Length);
        }
    }
}
