using CommunityToolkit.Mvvm.ComponentModel;

using Qcd.TRNSYS.Studio.PlugIn.Equation;

namespace EquationViewer.ViewModels
{
    public class MainWindowViewModel : ObservableObject
    {
        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="fname">Exchange file name</param>
        public MainWindowViewModel(string fname)
        {
            // Exchange File を解析する
            this.ExchangeFile = Parser.Parse(fname);
        }

        /// <summary>
        /// Exchange File
        /// </summary>
        public ExchangeFile ExchangeFile { get; }

        /// <summary>
        /// Exchange File を更新して Simulation Studio へ返す
        /// </summary>
        public void Save()
        {
            Writer.Save(this.ExchangeFile, this.ExchangeFile.Filename);
        }
    }
}
