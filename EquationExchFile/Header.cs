using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;

namespace Qcd.TRNSYS.Studio.PlugIn.Equation
{
    public class Header : AbstractVariableSet
    {

        /// <summary>
        /// Constructor
        /// </summary>
        public Header()
        {
            this.Comments = new ObservableCollection<string>();
        }


        private int unitNumber;
        /// <summary>
        /// Unit No.
        /// </summary>
        public int UnitNumber
        {
            get { return this.unitNumber; }
            set { this.SetProperty(ref this.unitNumber, value); }
        }

        private string typeName;
        /// <summary>
        /// Type Name
        /// </summary>
        public string TypeName
        {
            get { return this.typeName; }
            set { this.SetProperty(ref this.typeName, value); }
        }

        /// <summary>
        /// Comments
        /// </summary>
        public ObservableCollection<string> Comments { get; set; }
    }
}