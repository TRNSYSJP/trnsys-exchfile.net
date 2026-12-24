using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using CommunityToolkit.Mvvm.ComponentModel;

using Qcd.TRNSYS.Studio.PlugIn.Component;

namespace ComponentViewer.ViewModels
{
    public class MainWindowViewModel : ObservableObject
    {

        private ExchangeFile exchFile;


        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="fname">Exchange file name</param>
        public MainWindowViewModel(string fname)
        {
            // Exchange File を解析する
            this.exchFile = Parser.Parse(fname);


            // Input1の既定値を変更する
            if (exchFile.Inputs.Variables[0].IsNumeric()) exchFile.Inputs.Variables[0].Value = 3.14;

            // Exchange File 更新してSimulation Studioへ返す
            Writer.Save(exchFile, fname);



            var retfname = System.IO.Path.GetFileNameWithoutExtension(fname) + "_ret.txt";
            retfname = System.IO.Path.GetDirectoryName(fname) + @"\" + retfname;

# if (DEBUG)
            try
            {
                Writer.Save(exchFile, retfname);
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
                throw;
            }
#endif
        }

        /// <summary>
        /// Exchange File
        /// </summary>
        public ExchangeFile ExchangeFile
        {
            get { return this.exchFile; }
        }

        /// <summary>
        /// Save the ExchangeFile 
        /// </summary>
        public void Save()
        {
            try
            {
                Writer.Save(exchFile, this.ExchangeFile.Filename);
            }
            catch (Exception ex)
            { 
                Debug.WriteLine(ex.Message);
                throw;
            }
        }
    }
}
