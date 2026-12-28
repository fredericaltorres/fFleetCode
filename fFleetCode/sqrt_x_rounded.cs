using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;

namespace fFleetCode.sqrt_x_rounded
{
    // https://leetcode.com/problems/text-justification/description/
    public class Solution
    {
        public int MySqrt(int x)
        {
            if(x == 0) return 0;
            if (x == 1) return 1;

            for (int i = 0; i <= x; i++)
            {
                //if(i == 46340)
                //{
                //    Debugger.Break();
                //}
                if (i * i == x)
                    return i;

                if (i * i > x)
                    return i - 1;
            }
            return -1;
        }
    }

    [TestClass]
    public sealed class FullJustifySuite
    {
        [TestMethod]
        public void MySqrt()
        {
            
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
