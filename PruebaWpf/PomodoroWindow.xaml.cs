using System.Diagnostics.Metrics;
using System.Windows;
using System.Windows.Threading;

namespace LineUp
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class PomodoroWindow : Window
    {
        private DispatcherTimer _timer;
        private int seconds;
        private int minutes;

        private bool pause;
        private bool music;
        public PomodoroWindow()
        {
            _timer = new DispatcherTimer();
            music = true;
            pause = false;
            seconds = 0;
            minutes = 20;
            InitializeComponent();
        }

        private void OnLoadPomodoro(object sender, RoutedEventArgs e)
        {
            _timer.Interval = TimeSpan.FromSeconds(1); // cada 1 segundo

            if (!pause)
            {
                _timer.Tick += (s, ev) =>
                {
                    seconds--;
                    if (seconds <= 0)
                    {
                        seconds = 59;
                        minutes--;
                    }
                   

                    if (seconds.ToString().Length > 1)
                    {
                        TimerNumber.Content = minutes.ToString() +  ":" + seconds.ToString();
                    }
                    else
                    {
                        TimerNumber.Content = minutes.ToString() + ":0" + seconds.ToString();
                    }
                };
                _timer.Start();
            }
            else
            {
                _timer.Stop();

                
            }
        }
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            if (pause)
            {
                pause = false;
                _timer.Start();
            }
            else
            {
                pause = true;
                _timer.Stop();
            }
        }

        private void HandleMusic()
        {
            if (music) PlayMusic();
            else StopMusic();
        }

        private void PlayMusic()
        {

        }

        private void StopMusic()
        {

        }
    }
}