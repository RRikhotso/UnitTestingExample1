using UnitTestingExample1;

namespace TestUnitTestingExample
{
    [TestClass]
    public sealed class TestCalculator
    {
        [TestMethod]
        public void TestAdd()
        {
            Calculator calculator = new Calculator();
            int expecyed = 10;

            int actual = calculator.Add(3, 7);

            Assert.AreEqual(expecyed, actual);
        }
    }
}
