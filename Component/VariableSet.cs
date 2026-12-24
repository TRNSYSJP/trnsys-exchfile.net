using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;

namespace Qcd.TRNSYS.Studio.PlugIn.Component
{
    public class VariableSet : AbstractVariableSet
    {
        /// <summary>
        /// Constructor
        /// </summary>
        public VariableSet()
        {
            this.Cycles     = new ObservableCollection<Cycle>();
            this.Variables  = new ObservableCollection<Variable>();
        }

        /// <summary>
        /// cycles
        /// </summary>
        public ObservableCollection<Cycle> Cycles { get; set; }

        /// <summary>
        /// Number of cycles
        /// </summary>
        public int NumberOfCycles
        {
            get { return this.Cycles.Count; }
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
