using Arrays;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Tests
{
    [TestClass]
    public class ArrayAlgorithmsTests
    {
        [TestMethod]
        public void AllDescending()
        {
            int[] input = { 5, 4, 3, 2, 1 };
            int[] expected = { -1, -1, -1, -1, -1 };
            var result = ArrayAlgorithms.FindNextGreaterElements(input);
            CollectionAssert.AreEqual(expected, result);
        }
        [TestMethod]
        public void AllAscending()
        {
            int[] input = { 1, 2, 3, 4, 5 };
            int[] expected = { 2, 3, 4, 5, -1 };
            var result = ArrayAlgorithms.FindNextGreaterElements(input);
            CollectionAssert.AreEqual(expected, result);
        }

        [TestMethod]
        public void AllSame()
        {
            int[] input = { 2, 2, 2, 2 };
            int[] expected = { -1, -1, -1, -1 };
            var result = ArrayAlgorithms.FindNextGreaterElements(input);
            CollectionAssert.AreEqual(expected, result);
        }

        [TestMethod]
        public void EmptyArray()
        {
            int[] input = { };
            int[] expected = { };
            var result = ArrayAlgorithms.FindNextGreaterElements(input);
            CollectionAssert.AreEqual(expected, result);
        }

        [TestMethod]
        public void NullArray()
        {
            int[] input = null;
            int[] expected = { };
            var result = ArrayAlgorithms.FindNextGreaterElements(input);
            CollectionAssert.AreEqual(expected, result);
        }

        [TestMethod]
        public void SingleElement()
        {
            int[] input = { 5 };
            int[] expected = { -1 };
            var result = ArrayAlgorithms.FindNextGreaterElements(input);
            CollectionAssert.AreEqual(expected, result);
        }

        [TestMethod]
        public void DuplicateElements()
        {
            int[] input = { 3, 3, 3, 3, 3 };
            int[] expected = { -1, -1, -1, -1, -1 };
            var result = ArrayAlgorithms.FindNextGreaterElements(input);
            CollectionAssert.AreEqual(expected, result);
        }

        [TestMethod]
        public void MixedWithDuplicates()
        {
            int[] input = { 2, 5, 5, 1, 3, 2 };
            int[] expected = { 5, -1, -1, 3, -1, -1 };
            var result = ArrayAlgorithms.FindNextGreaterElements(input);
            CollectionAssert.AreEqual(expected, result);
        }

        [TestMethod]
        public void NegativeNumbers()
        {
            int[] input = { -5, -2, -8, -1, -3 };
            int[] expected = { -2, -1, -1, -1, -1 };
            var result = ArrayAlgorithms.FindNextGreaterElements(input);
            CollectionAssert.AreEqual(expected, result);
        }

        [TestMethod]
        public void MixedPositiveAndNegative()
        {
            int[] input = { -3, 2, -1, 5, -4 };
            int[] expected = { 2, 5, 5, -1, -1 };
            var result = ArrayAlgorithms.FindNextGreaterElements(input);
            CollectionAssert.AreEqual(expected, result);
        }

        [TestMethod]
        public void LargeNumbers()
        {
            int[] input = { 1000000, 999999, 1000001, 999998 };
            int[] expected = { 1000001, 1000001, -1, -1 };
            var result = ArrayAlgorithms.FindNextGreaterElements(input);
            CollectionAssert.AreEqual(expected, result);
        }
    }
}
