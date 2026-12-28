using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;

namespace fFleetCode.sqrt_x_rounded_AleMarca03
{
    // https://leetcode.com/problems/text-justification/description/
    public class Solution
    {
        public int MySqrt(int x)
        {
            int left = 0;
            int right = x;
            int answer = 0;

            while (left <= right)
            {
                int mid = left + (right - left) / 2;
                long square = (long)mid * mid;

                if (square <= x)
                {
                    answer = mid;
                    left = mid + 1;
                }
                else
                {
                    right = mid - 1;
                }
            }

            return answer;
        }
    }
    /* FOR SMALL NUMBERS 
    public class Solution {
        public int MySqrt(int x) {
            for (int i = 0; ; i++)
            {
                long risultato = (long)i * i;

                if (risultato == x)
                {
                    return i;
                }

                if (risultato > x)
                {
                    return i - 1;
                }
            }
        }
    }
    */

    [TestClass]
    public sealed class FullJustifySuite
    {
        [TestMethod]
        public void MySqrt()
        {
            Assert.AreEqual(3, new Solution().MySqrt(9));
            Assert.AreEqual(5, new Solution().MySqrt(25));
            Assert.AreEqual(46340, new Solution().MySqrt(2147395600));
            Assert.AreEqual(1, new Solution().MySqrt(2));
            Assert.AreEqual(1, new Solution().MySqrt(1));
            Assert.AreEqual(0, new Solution().MySqrt(0));
            Assert.AreEqual(2, new Solution().MySqrt(6));
            Assert.AreEqual(5, new Solution().MySqrt(25));
            Assert.AreEqual(4, new Solution().MySqrt(19));
        }
    }
}
