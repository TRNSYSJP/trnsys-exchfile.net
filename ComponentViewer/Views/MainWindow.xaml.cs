using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.IO;

using Qcd.TRNSYS.Studio.PlugIn;
using ComponentViewer.ViewModels;

namespace ComponentViewer
{
    /// <summary>
    /// MainWindow.xaml の相互作用ロジック
    /// </summary>
    public partial class MainWindow : Window
    {
        MainWindowViewModel viewModel;

        public MainWindow()
        {
            InitializeComponent();

            string[] cmds;


            cmds = System.Environment.GetCommandLineArgs();
            if(cmds.Length < 2) {
                var msg = "コマンドラインでExchangeファイルを指定して下さい。" + Environment.NewLine +
                    "The exchange file must be specified on the command line.";
                throw new FileNotFoundException(msg); 
            }

            string fname = cmds[1];
            this.viewModel = new MainWindowViewModel(fname);
            this.DataContext = viewModel;



        }

        /// <summary>
        /// Closing the the window
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            this.viewModel.Save();
        }
    }
}
