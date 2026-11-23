using StringToolsLibrary;

namespace testy
{
    [TestClass]
    public class TestStringTools
    {
        [TestMethod]
        [DataRow("Przykład tekstu", 4)]
        [DataRow("Aba;to zespół", 5)]
        public void TestCountVowels_ValidStrings_ReturnsCorrectCount(string input, int expected)
        {
            int actual = StringTools.CountVowels(input);
            Assert.AreEqual(expected, actual);
        }

        [TestMethod]
        [DataRow("")]
        [DataRow(null)]
        public void TestCountVowels_EmptyOrNullString_ReturnsZero(string input)
        {
            int expected = 0;
            int actual = StringTools.CountVowels(input);
            Assert.AreEqual(expected, actual);
        }

        [TestMethod]
        [DataRow("Przykład  tekstu", "Przykład tekstu")]
        [DataRow("Abba;;;to zespół", "Aba;to zespół")]
        public void TestDeleteDuplicates_ValidStrings_ReturnsCorrectString(string input, string expected)
        {
            string actual = StringTools.DeleteDuplicates(input);
            Assert.AreEqual(expected, actual);
        }

        [TestMethod]
        [DataRow("")]
        [DataRow(null)]
        public void TestDeleteDuplicates_EmptyOrNullString_ReturnsEmptyString(string input)
        {
            string expected = string.Empty;
            string actual = StringTools.DeleteDuplicates(input);
            Assert.AreEqual(expected, actual);
        }
    }
}
