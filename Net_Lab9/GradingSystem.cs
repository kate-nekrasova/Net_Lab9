using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Net_Lab9
{
    public class GradingSystem
    {
        public event Action<string> MessageGenerated;
        public void SendTest()
        {
            MessageGenerated?.Invoke("Роботу автоматично наділсано на перевірку");

        }
    }
}