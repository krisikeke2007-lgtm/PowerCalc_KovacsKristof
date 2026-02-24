using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using PowerCalc;

namespace PowerCalcAndTest
{
    [TestClass]
    public class PowerCalculatorTests
    {
        [TestMethod]
        public void TestPositiveExponent()
        {
            double eredmeny = PowerCalculator.CalculatorPower(2, 3);
            Assert.AreEqual(eredmeny, 8);

        }
        [TestMethod]
        public void TestZeroExponent()
        {
            double eredmeny = PowerCalculator.CalculatorPower(5, 0);
            Assert.AreEqual(eredmeny, 1);

        }
        [TestMethod]
        public void TestNegativeExponent()
        {
            double eredmeny = PowerCalculator.CalculatorPower(2, -2);
            Assert.AreEqual(eredmeny, 0.25);

        }
        [TestMethod]
        public void TestZeroBasePositiveExponent()
        {
            double eredmeny = PowerCalculator.CalculatorPower(0, 5);
            Assert.AreEqual(eredmeny, 0);

        }
        [TestMethod]
        public void TestZeroBaseZeroExponent()
        {
            double eredmeny = PowerCalculator.CalculatorPower(0, 0);
            Assert.AreEqual(eredmeny, 1);

        }
        [TestMethod]
        public void TestOneBaseAnyExponent()
        {
            double eredmeny = PowerCalculator.CalculatorPower(1, 100);
            Assert.AreEqual(eredmeny, 1);

        }
        [TestMethod]
        public void TestNegativeBaseEvenExponent()
        {
            double eredmeny = PowerCalculator.CalculatorPower(-3, 4);
            Assert.AreEqual(eredmeny, 81);

        }
        [TestMethod]
        public void TestNegativeBaseOddExponent()
        {
            double eredmeny = PowerCalculator.CalculatorPower(-2, 3);
            Assert.AreEqual(eredmeny, -8);

        }
        [TestMethod]
        public void TestNegativeBaseNegativeExponent()
        {
            double eredmeny = PowerCalculator.CalculatorPower(-2, -2);
            Assert.AreEqual(eredmeny, 0.25);

        }

    }
}
