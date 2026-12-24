using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;

namespace Qcd.TRNSYS.Studio.PlugIn.Equation
{
    public class VariableSet : AbstractVariableSet
    {

        /// <summary>
        /// Constructor
        /// </summary>
        public VariableSet()
        {
           this.Variables = new ObservableCollection<Variable>();
        }

        /// <summary>
        /// Number of variables
        /// </summary>
        public int NumberOfVariables
        {
            get { return this.Variables.Count; }
        }

        /// <summary>
        /// Variables
        /// </summary>
        public ObservableCollection<Variable> Variables { get; set; }
    }
}