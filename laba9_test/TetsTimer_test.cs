using Microsoft.VisualStudio.TestTools.UnitTesting;
using Net_Lab9;
using System;

namespace laba9_test
{
    [TestClass]
    public class TestTimerConstructorTests
    {
        [TestClass]
        public class TestTimerTests
        {
            [TestMethod]
            public void ConstructorWithoutParametrs_ReturnsNull()
            {
                var timer = new TestTimer();
                Assert.AreEqual(0, timer.T);
            }

            [TestMethod]
            public void ConstructorWithParametrs_ReturnsValue()
            {
                var timer = new TestTimer();
                timer.T = 120;
                Assert.AreEqual(120, timer.T);
            }

            [TestMethod]
            public void StartMethod_ReturnsCorrectMessage()
            {
                var timer = new TestTimer();
                timer.T = 60;
                Assert.AreEqual("Тест розпочато! Час пішов", timer.Start());
            }

            [TestMethod]
            public void FinishMethod_ReturnsCorrectMessage()
            {
                var timer = new TestTimer();
                timer.T = 60;
                Assert.AreEqual("Час вичерпано! Тест завершено.", timer.Finish());
            }
        }
    }
}