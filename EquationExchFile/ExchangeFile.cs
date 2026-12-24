using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using CommunityToolkit.Mvvm.ComponentModel;

namespace Qcd.TRNSYS.Studio.PlugIn.Equation
{
    public class ExchangeFile : ObservableObject
    {
        /// <summary>
        /// コンストラクター
        /// </summary>
        public ExchangeFile()
        {

        }

        private Header header;
        /// <summary>
        /// Header section
        /// </summary>
        public Header Header
        {
            get { return this.header; }
            set { this.SetProperty(ref this.header, value); }
        }

        private Inputs inputs;

        /// <summary>
        /// INPUTS section
        /// </summary>
        public Inputs Inputs
        {
            get { return this.inputs; }
            set { this.SetProperty(ref this.inputs, value); }
        }

        private Outputs outputs;
        /// <summary>
        /// OUTPUTS section
        /// </summary>
        public Outputs Outputs
        {
            get { return this.outputs; }
            set { this.SetProperty(ref this.outputs, value); }
        }


        private string filename;
        /// <summary>
        /// File name of the Exchange file.
        /// </summary>
        public string Filename
        {
            get { return this.filename; }
            set { this.SetProperty(ref this.filename, value); }
        }
    }
}