using CommunityToolkit.Mvvm.ComponentModel;

using Qcd.TRNSYS.Studio.PlugIn.Component;

namespace ComponentViewer.ViewModels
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

            // 値を変更する例: 最初の Input が数値なら 3.14 にする
            var variables = this.ExchangeFile.Inputs.Variables;
            if (variables.Count > 0 && variables[0].IsNumeric()) variables[0].Value = 3.14;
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
