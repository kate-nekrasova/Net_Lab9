using Net_Lab9;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace laba9_test
{
    [TestClass]
    public class GradingSystemTests
    {
        [TestMethod]
        public void Constructor_Creates_Object()
        {
            var grading = new GradingSystem();
            Assert.IsNotNull(grading);
        }

        [TestMethod]
        public void SendTest_ShouldRaiseMessageGenerated()
        {
            var grading = new GradingSystem();
            string message = null;
            grading.MessageGenerated += msg => message = msg;
            grading.SendTest();
            Assert.AreEqual("Роботу автоматично наділсано на перевірку", message);
        }
    }
}
