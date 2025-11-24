using Net_Lab9;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace laba9_test
{
    [TestClass]
    public class TestInterfaceTests
    {
        [TestMethod]
        public void StartEvent_ShouldRaiseStartMessage()
        {
            var ui = new TestInterface();
            string message = null;
            ui.MessageGenerated += (msg) => message = msg;

            ui.TestInterface_StartEvent();

            Assert.AreEqual("Почати тестування.", message);
        }

        [TestMethod]
        public void FinishEvent_ShouldRaiseFinishMessage()
        {
            var ui = new TestInterface();
            string message = null;
            ui.MessageGenerated += (msg) => message = msg;

            ui.TestInterface_FinishEvent();

            Assert.AreEqual("Завершити тестування.", message);
        }

        [TestMethod]
        public void FiveMinutesLeftEvent_ShouldRaiseCorrectMessage()
        {
            var ui = new TestInterface();
            string message = null;
            ui.MessageGenerated += (msg) => message = msg;

            ui.TestInterface_FiveMinutesLefthEvent();

            Assert.AreEqual("Залишилось 5 хв!", message);
        }

        [TestMethod]
        public void TimeExpiredEvent_ShouldRaiseCorrectMessage()
        {
            var ui = new TestInterface();
            string message = null;
            ui.MessageGenerated += (msg) => message = msg;

            ui.TestInterface_TimeExpiredEvent();

            Assert.AreEqual("Час вийшов. Кнопки заблоковані.", message);
        }
    }
}
