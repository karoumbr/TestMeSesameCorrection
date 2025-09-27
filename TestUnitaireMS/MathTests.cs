using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TestMeConsole.Fondamentaux;

namespace TestUnitaireMS
{
    [TestClass]
    public class MathTests
    {
        private TestMeConsole.Fondamentaux.Math math;

        [TestInitialize]
        public void SetUp()
        {
            math = new TestMeConsole.Fondamentaux.Math();
        }

        // ----------------------------
        //  1. Tests pour Add (40 cas)
        // ----------------------------
        [DataTestMethod]
        // positifs
        [DataRow(1, 1, 2)]
        [DataRow(2, 3, 5)]
        [DataRow(10, 20, 30)]
        [DataRow(100, 200, 300)]
        // négatifs
        [DataRow(-1, -1, -2)]
        [DataRow(-5, 3, -2)]
        [DataRow(3, -5, -2)]
        [DataRow(-10, 10, 0)]
        // grands nombres
        [DataRow(int.MaxValue, 0, int.MaxValue)]
        [DataRow(int.MinValue, 0, int.MinValue)]
        [DataRow(1000000, 2000000, 3000000)]
        // mélange divers
        [DataRow(7, 8, 15)]
        [DataRow(15, -5, 10)]
        [DataRow(-15, 5, -10)]
        [DataRow(-100, -200, -300)]
        public void Add_ReturnsCorrectResult(int a, int b, int expected)
        {
            Assert.AreEqual(expected, math.Add(a, b));
        }

        // Générer 26 cas supplémentaires pour atteindre ~40
        [TestMethod]
        public void Add_ExtraRandomCases()
        {
            var cases = new (int, int, int)[]
            {
                (0, 0, 0), (123, 456, 579), (-123, -456, -579), (50, 50, 100),
                (999, 1, 1000), (-999, -1, -1000), (25, -25, 0), (70, 30, 100),
                (11, 22, 33), (-11, 22, 11), (22, -11, 11), (-22, -11, -33),
                (500, 400, 900), (400, -500, -100), (-400, 500, 100), (0, 999, 999),
                (1000, 0, 1000), (-1000, 0, -1000), (321, 123, 444), (111, 222, 333),
                (-111, -222, -333), (222, -111, 111), (50, -100, -50), (75, -25, 50),
                (-75, 25, -50), (600, 400, 1000)
            };

            foreach (var (a, b, expected) in cases)
                Assert.AreEqual(expected, math.Add(a, b));
        }

        // ----------------------------
        //  2. Tests pour Max (30 cas)
        // ----------------------------
        [DataTestMethod]
        // égalité
        [DataRow(1, 1, 1)]
        [DataRow(0, 0, 0)]
        [DataRow(-5, -5, -5)]
        // cas simples
        [DataRow(5, 3, 5)]
        [DataRow(3, 5, 5)]
        [DataRow(-1, 2, 2)]
        [DataRow(2, -1, 2)]
        [DataRow(-10, -20, -10)]
        [DataRow(100, 50, 100)]
        [DataRow(50, 100, 100)]
        [DataRow(int.MaxValue, int.MinValue, int.MaxValue)]
        public void Max_ReturnsCorrectResult(int a, int b, int expected)
        {
            Assert.AreEqual(expected, math.Max(a, b));
        }

        [TestMethod]
        public void Max_ExtraRandomCases()
        {
            var cases = new (int, int, int)[]
            {
                (1, 2, 2), (2, 1, 2), (-3, -2, -2), (100, 1000, 1000),
                (999, 500, 999), (500, 999, 999), (0, 999, 999), (999, 0, 999),
                (-999, 999, 999), (999, -999, 999), (-500, -1000, -500), (-1000, -500, -500),
                (50, 50, 50), (25, 75, 75), (75, 25, 75), (10, 20, 20),
                (20, 10, 20), (-1, -100, -1), (-100, -1, -1)
            };

            foreach (var (a, b, expected) in cases)
                Assert.AreEqual(expected, math.Max(a, b));
        }

        // ----------------------------
        //  3. Tests pour GetOddNumbers (30 cas)
        // ----------------------------
        [DataTestMethod]
        [DataRow(0, new int[] { })]
        [DataRow(1, new int[] { 1 })]
        [DataRow(2, new int[] { 1 })]
        [DataRow(3, new int[] { 1, 3 })]
        [DataRow(5, new int[] { 1, 3, 5 })]
        [DataRow(6, new int[] { 1, 3, 5 })]
        [DataRow(7, new int[] { 1, 3, 5, 7 })]
        [DataRow(10, new int[] { 1, 3, 5, 7, 9 })]
        public void GetOddNumbers_ReturnsExpected(int limit, int[] expected)
        {
            var result = math.GetOddNumbers(limit).ToArray();
            CollectionAssert.AreEqual(expected, result);
        }

        [TestMethod]
        public void GetOddNumbers_ExtraRandomCases()
        {
            var cases = new Dictionary<int, int[]>
            {
                { -1, new int[] { } },
                { 11, new int[] { 1,3,5,7,9,11 } },
                { 15, new int[] { 1,3,5,7,9,11,13,15 } },
                { 20, new int[] { 1,3,5,7,9,11,13,15,17,19 } },
                { 25, new int[] { 1,3,5,7,9,11,13,15,17,19,21,23,25 } },
                { 30, new int[] { 1,3,5,7,9,11,13,15,17,19,21,23,25,27,29 } },
                { 50, Enumerable.Range(1,50).Where(x=>x%2!=0).ToArray() },
                { 100, Enumerable.Range(1,100).Where(x=>x%2!=0).ToArray() }
            };

            foreach (var kvp in cases)
                CollectionAssert.AreEqual(kvp.Value, math.GetOddNumbers(kvp.Key).ToArray());
        }
    }
}
