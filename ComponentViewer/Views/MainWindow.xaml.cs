using System;
using System.ComponentModel;
using System.IO;
using System.Windows;

using ComponentViewer.ViewModels;

namespace ComponentViewer
{
    /// <summary>
    /// MainWindow.xaml の相互作用ロジック
    /// </summary>
    public partial class MainWindow : Window
    {
        private readonly MainWindowViewModel viewModel;

        public MainWindow(MainWindowViewModel viewModel)
        {
            InitializeComponent();

            this.viewModel = viewModel;
            this.DataContext = viewModel;
        }

        /// <summary>
        /// Save the Exchange File when the window is closed. (the Simulation Studio reads it after the plug-in exits.)
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Window_Closing(object sender, CancelEventArgs e)
        {
            try
            {
                this.viewModel.Save();
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or InvalidDataException)
            {
                var message = "保存できませんでした。保存せずに閉じますか？" + Environment.NewLine + ex.Message;
                e.Cancel = MessageBox.Show(message, this.Title, MessageBoxButton.YesNo, MessageBoxImage.Error) != MessageBoxResult.Yes;
            }
        }
    }
}
