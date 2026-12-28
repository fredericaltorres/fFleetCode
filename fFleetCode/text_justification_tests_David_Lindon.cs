using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace fFleetCode.text_justification_tests_David_Lindon
{
    // https://leetcode.com/problems/text-justification/description/
    // David_Lindon - 50 Days Badge 2023 439 Aug 24, 2023
    public class Solution
    {
        public IList<string> FullJustify(string[] words, int maxWidth)
        {
            List<string> result = new List<string>();
            List<string> temp = new List<string>();
            string line = string.Empty;
            foreach (string word in words)
            {
                if (temp.Count + word.Length + temp.Sum(x => x.Length) <= maxWidth)
                {
                    temp.Add(word);
                }
                else
                {
                    // Justify
                    result.Add(Justify(temp, maxWidth));
                    temp = new List<string>() { word };
                }
            }
            if (temp.Count > 0)
            {
                result.Add(string.Join(" ", temp).PadRight(maxWidth));
            }
            return result.ToArray();
        }

        public string Justify(List<string> words, int maxWidth)
        {
            if (words.Count == 1)
            {
                return words[0].PadRight(maxWidth);
            }
            while (words.Sum(x => x.Length) < maxWidth)
            {
                // We can't justify last word
                for (int i = 0; i < words.Count - 1; i++)
                {
                    words[i] = words[i] + " ";
                    if (words.Sum(x => x.Length) == maxWidth)
                    {
                        break;
                    }
                }
            }
            return string.Join("", words);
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
