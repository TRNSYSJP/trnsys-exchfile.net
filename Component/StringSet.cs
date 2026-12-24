using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Qcd.TRNSYS.Studio.PlugIn.Component
{
    /// <summary>
    /// StringSet
    /// </summary>
    public class StringSet : AbstractVariableSet
    {
        /// <summary>
        /// Constructor
        /// </summary>
        public StringSet()
        {
            this.StringVariables = new ObservableCollection<StringVariable>();
        }

        /// <summary>
        /// Number of Strings
        /// </summary>
        public int NumberOfStrings
        {
            get { return this.StringVariables.Count; }
        }

        private ObservableCollection<StringVariable> strings;
        /// <summary>
        /// ExtFiles, Special Cards or Comments
        /// </summary>
        public ObservableCollection<StringVariable> StringVariables
        {
            get { return this.strings; }
            set { this.SetProperty(ref this.strings, value); }
        }


    }
}
