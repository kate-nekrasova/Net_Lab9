using Net_Lab9.interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Net_Lab9
{
    public class TestInterface: IStart, IFinish
    {
        public event Action<string> MessageGenerated;

        public string Start()
        {
            return "Почати тестування.";
        }
        public string Finish()
        {
            return "Завершити тестування.";
        }

        public void TestInterface_StartEvent()
        {
            MessageGenerated?.Invoke(Start());
        }
        public void TestInterface_FinishEvent()
        {
            MessageGenerated?.Invoke(Finish());
        }
        public void TestInterface_FiveMinutesLefthEvent()
        {
            MessageGenerated?.Invoke("Залишилось 5 хв!");
        }
        public void TestInterface_TimeExpiredEvent()
        {
            MessageGenerated?.Invoke("Час вийшов. Кнопки заблоковані.");
        }
    }
}
