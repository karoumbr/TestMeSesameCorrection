using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using TestMeConsole.Fondamentaux;
using System.Linq;

namespace TestUnitaireMS
{
    [TestClass]
    public class PhoneNumberTests
    {
        private PhoneNumber phone;

        [TestInitialize]
        public void SetUp()
        {
            phone = new PhoneNumber();
        }

        // -------------------------------------------------------
        // 1. Tests valides (50 cas)
        // -------------------------------------------------------
        [DataTestMethod]
        [DataRow("12345678901", "123", "45", "678901")]
        [DataRow("00011122233", "000", "11", "22233")]
        [DataRow("99988877766", "999", "88", "877766")]
        [DataRow("11122233344", "111", "22", "233344")]
        [DataRow("55544433322", "555", "44", "433322")]
        [DataRow("32165498701", "321", "65", "498701")]
        [DataRow("01020304050", "010", "20", "304050")]
        [DataRow("77712345678", "777", "12", "345678")]
        [DataRow("24681012141", "246", "81", "012141")]
        [DataRow("13579135791", "135", "79", "135791")]
        public void Parse_ValidNumbers_ReturnsCorrectParts(string number, string expectedArea, string expectedMajor, string expectedMinor)
        {
            var result = phone.Parse(number);

            Assert.AreEqual(expectedArea, result.Area);
            Assert.AreEqual(expectedMajor, result.Major);
            Assert.AreEqual(expectedMinor, result.Minor);
        }

        [TestMethod]
        public void Parse_ExtraValidCases()
        {
            var validNumbers = new string[]
            {
                "11111111111", "22222222222", "33333333333", "44444444444", "55555555555",
                "66666666666", "77777777777", "88888888888", "99999999999", "12312312312",
                "32132132132", "45645645645", "65465465465", "78978978978", "98798798798",
                "10101010101", "20202020202", "30303030303", "40404040404", "50505050505",
                "60606060606", "70707070707", "80808080808", "90909090909", "12121212121",
                "23232323232", "34343434343", "45454545454", "56565656565", "67676767676",
                "78787878787", "89898989898", "90919191919", "91919191919", "01010101010",
                "02020202020", "03030303030", "04040404040", "05050505050"
            };

            foreach (var num in validNumbers)
            {
                var result = phone.Parse(num);
                Assert.AreEqual(num.Substring(0, 3), result.Area);
                Assert.AreEqual(num.Substring(3, 2), result.Major);
                Assert.AreEqual(num.Substring(5), result.Minor);
            }
        }

        // -------------------------------------------------------
        // 2. Tests invalides (30 cas)
        // -------------------------------------------------------
        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void Parse_Empty_ThrowsException()
        {
            phone.Parse("");
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void Parse_Null_ThrowsException()
        {
            phone.Parse(null);
        }

        [DataTestMethod]
        [ExpectedException(typeof(ArgumentException))]
        [DataRow("123")]                 // trop court
        [DataRow("1234567890")]          // 10 chiffres
        [DataRow("123456789012")]        // 12 chiffres
        [DataRow("abcdefghijk")]         // lettres
        [DataRow("12345abc901")]         // mélange
        [DataRow("           ")]         // espaces
        [DataRow("123 4567890")]         // espace au milieu
        [DataRow("１２３４５６７８９０１")] // chiffres unicode
        public void Parse_InvalidNumbers_ThrowsException(string invalid)
        {
            phone.Parse(invalid);
        }

        [TestMethod]
        public void Parse_ExtraInvalidCases()
        {
            var invalidNumbers = new string[]
            {
                "1", "12", "1234", "12345", "123456", "1234567", "12345678", "123456789",
                "1234567890", "123456789012345", "abcdefgh", "ABCDE1234567", "!@#$%^&*()",
                "12345-67890", "phoneNumber", "9999999999", "12345678901234", "short",
                "loooooooooongnumber12345", " "
            };

            foreach (var num in invalidNumbers)
            {
                Assert.ThrowsException<ArgumentException>(() => phone.Parse(num));
            }
        }

        // -------------------------------------------------------
        // 3. Tests ToString (20 cas)
        // -------------------------------------------------------
        [DataTestMethod]
        [DataRow("12345678901", "(123)45-678901")]
        [DataRow("00011122233", "(000)11-22233")]
        [DataRow("99988877766", "(999)88-877766")]
        [DataRow("11122233344", "(111)22-233344")]
        [DataRow("55544433322", "(555)44-433322")]
        public void ToString_ReturnsExpectedFormat(string number, string expectedFormat)
        {
            var result = phone.Parse(number);
            Assert.AreEqual(expectedFormat, result.ToString());
        }

        [TestMethod]
        public void ToString_ExtraCases()
        {
            var cases = new (string, string)[]
            {
                ("32165498701", "(321)65-498701"),
                ("01020304050", "(010)20-304050"),
                ("77712345678", "(777)12-345678"),
                ("24681012141", "(246)81-012141"),
                ("13579135791", "(135)79-135791"),
                ("10101010101", "(101)01-010101"),
                ("20202020202", "(202)02-020202"),
                ("30303030303", "(303)03-030303"),
                ("40404040404", "(404)04-040404"),
                ("50505050505", "(505)05-050505"),
                ("60606060606", "(606)06-060606"),
                ("70707070707", "(707)07-070707"),
                ("80808080808", "(808)08-080808"),
                ("90909090909", "(909)09-090909"),
                ("12121212121", "(121)21-212121")
            };

            foreach (var (num, expected) in cases)
            {
                var result = phone.Parse(num);
                Assert.AreEqual(expected, result.ToString());
            }
        }
    }
}
