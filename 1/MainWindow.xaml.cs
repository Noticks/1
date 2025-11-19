using System;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Threading;

namespace WpfApp1
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private async void btnNotepad_Click(object sender, RoutedEventArgs e)
        {
            txtStatus.Text = "Запуск Notepad...";

            try
            {
                Process notepadProcess = Process.Start("notepad.exe");

                await Task.Delay(3000);

                if (!notepadProcess.HasExited)
                {
                    notepadProcess.CloseMainWindow(); 
                    notepadProcess.Close();
                    txtStatus.Text = "Notepad закрыт через 3 секунды";
                }
            }
            catch (Exception ex)
            {
                txtStatus.Text = $"Ошибка: {ex.Message}";
            }
        }

        private void btnUpdateText_Click(object sender, RoutedEventArgs e)
        {
            txtStatus.Text = "Запуск фонового потока...";

            Thread backgroundThread = new Thread(UpdateTextFromBackground);
            backgroundThread.IsBackground = true;
            backgroundThread.Start();
        }

        private void UpdateTextFromBackground()
        {
            for (int i = 1; i <= 10; i++)
            {
                Thread.Sleep(500);

                Dispatcher.BeginInvoke(new Action(() =>
                {
                    txtOutput.Text += $"\nОбновление из фонового потока: {i}";
                    txtOutput.ScrollToEnd();
                    txtStatus.Text = $"Обновление {i}/10";
                }), DispatcherPriority.Normal);
            }

            Dispatcher.BeginInvoke(new Action(() =>
            {
                txtStatus.Text = "Фоновый поток завершен";
            }), DispatcherPriority.Normal);
        }
    }
}
