using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Qcd.TRNSYS.Studio.PlugIn.Component
{
    /// <summary>
    /// Exchange file
    /// </summary>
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

        private Parameters parameters;
        /// <summary>
        /// PARAMETERS section
        /// </summary>
        public Parameters Parameters
        {
            get { return this.parameters; }
            set { this.SetProperty(ref this.parameters, value); }
        }

        private Derivatives derivatives;
        /// <summary>
        /// DERIVATIVES section
        /// </summary>
        public Derivatives Derivatives
        {
            get { return this.derivatives; }
            set { this.SetProperty(ref this.derivatives, value); }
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

        private ExternalFiles externalFiles;
        /// <summary>
        /// EXTERNAL_FILES seciton
        /// </summary>
        public ExternalFiles ExternalFiles
        {
            get { return this.externalFiles; }
            set { this.SetProperty(ref this.externalFiles, value); }
        }

        private SpecialCards specialCards;
        /// <summary>
        /// SPECIAL_CARDS section
        /// </summary>
        public SpecialCards SpecialCards
        {
            get { return this.specialCards; }
            set { this.SetProperty(ref this.specialCards, value); }
        }

        private Comments comments;
        /// <summary>
        /// COMMENTS seciton
        /// </summary>
        public Comments Comments
        {
            get { return this.comments; }
            set { this.SetProperty(ref this.comments, value); }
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
