using System;
using System.Windows;
using Net_Lab9;

namespace laba9
{
    public partial class MainWindow : Window
    {
        private TestTimer timer;
        private TestInterface ui;
        private GradingSystem grading;

        public MainWindow()
        {
            InitializeComponent();

            timer = new TestTimer();
            ui = new TestInterface();
            grading = new GradingSystem();
             //час вийшов сам
            timer.TimeExpired += ui.TestInterface_TimeExpiredEvent;
            timer.TimeExpired += grading.SendTest;
            timer.TimeExpired += OnTimerFinished; 

            timer.FiveMinutesLeft += ui.TestInterface_FiveMinutesLefthEvent;

            timer.MessageGenerated += LogMessage;
            ui.MessageGenerated += LogMessage;
        }

        private void btnStartTimer_Click(object sender, RoutedEventArgs e)
        {
            logListBox.Items.Clear();

            if (int.TryParse(txtTime.Text, out int seconds))
            {
                try
                {
                    timer.T = seconds;
                    btnStartTimer.IsEnabled = false;
                    btnSendTest.IsEnabled = true;
                    timer.TestTimer_Event();
                }
                catch (Exception ex)
                {
                    LogMessage($"Помилка: {ex.Message}");
                }
            }
            else
            {
                LogMessage("Помилка: Введіть коректне числове значення часу.");
            }
        }
        private void btnSendTest_Click(object sender, RoutedEventArgs e)
        {
            timer.SendTestBeforeTimeExpired();

            btnSendTest.IsEnabled = false;
            btnStartTimer.IsEnabled = true;
        }

        private void LogMessage(string message)
        {
            logListBox.Items.Add($"[{DateTime.Now:HH:mm:ss}] {message}");
            logListBox.ScrollIntoView(logListBox.Items[logListBox.Items.Count - 1]);
        }

        private void OnTimerFinished()
        {
            btnStartTimer.IsEnabled = true;
            btnSendTest.IsEnabled = false;
        }
    }
}
