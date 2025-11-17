
using Sparky;

namespace SparkyMSTest
{
    [TestClass]
    public class CalculatorTests
    {
        [TestMethod]
        public void Add_TwoIntegerNumbers_ReturnsTheCorrectSum()
        {
            // Arrange
            var calculator = new Calculator();
            // Act
            var result = calculator.Add(5, 7);
            // Assert
            Assert.AreEqual(12, result);
        }
    }
}
