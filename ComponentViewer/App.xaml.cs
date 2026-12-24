using System;
using System.IO;
using System.Windows;

using ComponentViewer.ViewModels;

namespace ComponentViewer
{
    /// <summary>
    /// App.xaml の相互作用ロジック
    /// </summary>
    public partial class App : Application
    {
        /// <summary>
        /// Simulation Studio は、Exchange File のファイル名を引数に渡してプラグインを起動する
        /// </summary>
        /// <param name="e"></param>
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            if (e.Args.Length < 1)
            {
                ShowErrorAndExit("コマンドラインで Exchange File を指定して下さい。" + Environment.NewLine +
                    "The Exchange File must be specified on the command line.");
                return;
            }

            MainWindowViewModel viewModel;
            try
            {
                viewModel = new MainWindowViewModel(e.Args[0]);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or InvalidDataException)
            {
                ShowErrorAndExit("Exchange File を読み込めません。" + Environment.NewLine + ex.Message);
                return;
            }

            new MainWindow(viewModel).Show();
        }

        private void ShowErrorAndExit(string message)
        {
            MessageBox.Show(message, "ComponentViewer", MessageBoxButton.OK, MessageBoxImage.Error);
            Shutdown(1);
        }
    }
}
