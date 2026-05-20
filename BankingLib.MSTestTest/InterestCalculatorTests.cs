using System;
using System.Collections.Generic;
using System.Text;
using BankingLib;
{
    
}

namespace BankingLib.MSTestTest
{

    [TestClass]
    public class InterestCalculatorTests
    {

        private InterestCalculator _calculator;

        [TestInitialize]
        public void Setup()
        {
            _calculator = new InterestCalculator();
        }

        [DataTestMethod]
        [DataRow(1000, 5, 1, 200)]
        [DataRow(1000, 5, 2, 250)]
        [DataRow(1000, 5, 3, 312)]
        [DataRow(1000, 5, 4, 500)]
        [DataRow(1000, 5, 5, 1000)]

        public void CalculateInterest_ReturnsExpectedResult(decimal principal, decimal rate, int years, decimal expected)
        {
            decimal result = _calculator.CalculateSimpleInterest(principal, rate, years);
            Assert.AreEqual(expected, result);
        }

        [DataTestMethod]
        [DataRow(-5)]
        [DataRow(120)]

        public void CalculateInterest_InvalidRate_ThrowsArgumentOutOfRangeException(decimal rate)
        {
            try
            {
                _calculator.CalculateSimpleInterest(1000, rate, 1);
                Assert.Fail("Expected ArgumentOutOfRangeException was not thrown.");

            }
            catch (ArgumentOutOfRangeException ex)
            {
                Assert.IsTrue(true);
            }

        }

        [TestMethod]
        public void CalculateCompoundInterest_ReturnsExpectedResult()
        {
            try
            {
                decimal result = _calculator.CalculateCompoundInterest(1000, 5, 2);
                Assert.Fail($"Unexpected exception was thrown");
            }
            catch (Exception ex)
            {

                Assert.IsTrue(true);

            }
        }
    }
}
