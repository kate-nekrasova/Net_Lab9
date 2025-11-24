using Net_Lab9.interfaces;

namespace Net_Lab9
{
    public class TestTimer : IStart, IFinish
    {
        public event Action<string> MessageGenerated;
        public event Action TimeExpired;
        public event Action FiveMinutesLeft;
        int t;

        public int T
        {
            get { return t; }
            set
            {
                if (value <= 0)
                    throw new Exception("Час має бути більшие за 0");
                t = value;
            }
        }
        public string Start()
        {
            return "Тест розпочато! Час пішов";
        }
        public string Finish()
        {
            return "Час вичерпано! Тест завершено.";
        }

        public async void TestTimer_Event()
        {
            MessageGenerated?.Invoke(Start());
            while (t > 0)
            {
                await Task.Delay(1000);
                t--;

                if (t == 300)
                {
                    FiveMinutesLeft?.Invoke();
                }

                MessageGenerated?.Invoke("Залишилось " + t.ToString() + "секунд");
            }
            MessageGenerated?.Invoke(Finish());
            TimeExpired?.Invoke();

        }
        public void SendTestBeforeTimeExpired()
        {
            t = 0;
            MessageGenerated?.Invoke("Тест відправлено");
            TimeExpired?.Invoke();
           
        }
    }
}
    
