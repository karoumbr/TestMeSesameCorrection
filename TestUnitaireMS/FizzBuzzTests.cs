using TestMeConsole.Fondamentaux;


namespace TestUnitaireMS
{
    [TestClass]
    public class FizzBuzzTests
    {
        public FizzBuzz fizzBuzz;

        [TestInitialize]
        public void setUp()
        {
            fizzBuzz = new FizzBuzz();
        }

        [TestMethod()]
        public void GetOutputFor6_Fizz_ReturnsTrue()
        {
            Assert.AreEqual("Fizz", fizzBuzz.GetOutput(6));
        }
        [TestMethod()]
        public void GetOutputFor15_FizzBuzz_ReturnsTrue()
        {
            Assert.AreEqual("FizzBuzz", fizzBuzz.GetOutput(15));
        }
        [TestMethod()]
        public void GetOutputFor0()
        {
            Assert.AreNotEqual("Fizz", fizzBuzz.GetOutput(0));
        }
        [TestMethod()]
        public void GetOutputFor0_ReturnsTrue()
        {
            Assert.AreEqual("Fizz", fizzBuzz.GetOutput(0));
        }
        [TestMethod()]
        public void GetOutputFor2_ReturnsTrue()
        {
            Assert.AreEqual("2", fizzBuzz.GetOutput(2));
        }
        [TestMethod()]
        public void GetOutputFor10_FizzBuzz_ReturnsTrue()
        {
            Assert.AreEqual("Buzz", fizzBuzz.GetOutput(10));
        }
    }
}
