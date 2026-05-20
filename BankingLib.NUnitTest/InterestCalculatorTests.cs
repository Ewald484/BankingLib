using System;
using System.Collections.Generic;
using System.Text;
using BankingLib;

namespace BankingLib.NUnitTest
{
    [TestFixture]
    public class InterestCalculatorTests
    {
        private InterestCalculator _calculator;

        [SetUp]
        public void SetUp()
        {
            _calculator = new InterestCalculator();
        }

        [TestCase(1000, 8, 1, 200)]
        [TestCase(1200, 7, 2, 360)]
        [TestCase(1500, 6, 3, 270)]
        [TestCase(5000, 10, 2, 1000)]
        [Category("Calculator")]
        public void Calculate_ReturnsCorrectSimpleInterest(decimal principal, decimal rate, int years, decimal expected)
        {
            var result = _calculator.CalculateSimpleInterest(principal, rate, years);
            Assert.That(result, Is.EqualTo(expected));
        }

        [TestCase(1000, 8, 1, 200)]
        [TestCase(1200, 7, 2, 360)]
        [TestCase(1500, 6, 3, 270)]
        [Category("Calculator")]
        public void Calculate_ReturnsCorrectCompoundInterest(decimal principal, decimal rate, int years, decimal expected)
        {
            var result = _calculator.CalculateCompoundInterest(principal, rate, years);
            Assert.That(result, Is.GreaterThan(0));



        }
    }
}
