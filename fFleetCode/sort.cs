using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;

namespace fFleetCode.sqrt_x_rounded
{
    public class Sorts
    {
        public int [] InsertionSort(int [] inputArray)
        {
            if (inputArray == null)
                return null;

            for (int i = 1; i < inputArray.Length; i++)
            {
                int key = inputArray[i];
                int j = i - 1;

                while (j >= 0 && inputArray[j] > key)
                {
                    inputArray[j + 1] = inputArray[j];
                    j--;
                }
                inputArray[j + 1] = key;
            }

            return inputArray;
        }

        public int [] MergeSort(int [] inputArray)
        {
            if (inputArray == null)
                return null;

            if (inputArray.Length <= 1)
                return (int[])inputArray.Clone();

            int mid = inputArray.Length / 2;
            int[] left = new int[mid];
            int[] right = new int[inputArray.Length - mid];
            Array.Copy(inputArray, 0, left, 0, left.Length);
            Array.Copy(inputArray, mid, right, 0, right.Length);

            left = MergeSort(left);
            right = MergeSort(right);

            int[] result = new int[inputArray.Length];
            int l = 0, r = 0, k = 0;

            while (l < left.Length && r < right.Length)
            {
                if (left[l] <= right[r])
                    result[k++] = left[l++];
                else
                    result[k++] = right[r++];
            }

            while (l < left.Length)
                result[k++] = left[l++];

            while (r < right.Length)
                result[k++] = right[r++];

            return result;
        }
    }

    [TestClass]
    public sealed class SortsSuite
    {
        [TestMethod]
        public void Insertion_Sort_UnitTests()
        {
            var sorts = new Sorts();

            CollectionAssert.AreEqual(new[] { 1 }, sorts.InsertionSort(new[] { 1 }));
            CollectionAssert.AreEqual(new[] { 1, 2, 3, 4, 5 }, sorts.InsertionSort(new[] { 1, 2, 3, 4, 5 }));
            CollectionAssert.AreEqual(new[] { 1, 2, 3, 4, 5 }, sorts.InsertionSort(new[] { 5, 4, 3, 2, 1 }));
            CollectionAssert.AreEqual(new[] { 1, 2, 3, 4, 5 }, sorts.InsertionSort(new[] { 3, 1, 5, 2, 4 }));
            CollectionAssert.AreEqual(new[] { 1, 2, 2, 3, 3 }, sorts.InsertionSort(new[] { 3, 2, 3, 1, 2 }));
            CollectionAssert.AreEqual(new[] { -5, -1, 0, 2, 7 }, sorts.InsertionSort(new[] { 2, -1, 7, 0, -5 }));
            CollectionAssert.AreEqual(new[] { 4, 4, 4 }, sorts.InsertionSort(new[] { 4, 4, 4 }));
        }

        [TestMethod]
        public void Merge_Sort_UnitTests()
        {
            var sorts = new Sorts();

            CollectionAssert.AreEqual(new[] { 1 }, sorts.MergeSort(new[] { 1 }));
            CollectionAssert.AreEqual(new[] { 1, 2 }, sorts.MergeSort(new[] { 2, 1 }));
            CollectionAssert.AreEqual(new[] { 1, 2, 3, 4, 5 }, sorts.MergeSort(new[] { 1, 2, 3, 4, 5 }));
            CollectionAssert.AreEqual(new[] { 1, 2, 3, 4, 5 }, sorts.MergeSort(new[] { 5, 4, 3, 2, 1 }));
            CollectionAssert.AreEqual(new[] { 1, 2, 3, 4, 5, 6 }, sorts.MergeSort(new[] { 3, 1, 6, 5, 2, 4 }));
            CollectionAssert.AreEqual(new[] { 1, 2, 2, 3, 3 }, sorts.MergeSort(new[] { 3, 2, 3, 1, 2 }));
            CollectionAssert.AreEqual(new[] { -5, -1, 0, 2, 7 }, sorts.MergeSort(new[] { 2, -1, 7, 0, -5 }));
            CollectionAssert.AreEqual(new[] { 4, 4, 4 }, sorts.MergeSort(new[] { 4, 4, 4 }));

            var original = new[] { 3, 1, 2 };
            sorts.MergeSort(original);
            CollectionAssert.AreEqual(new[] { 3, 1, 2 }, original);
        }
    }
}
