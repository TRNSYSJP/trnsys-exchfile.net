using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;

using System.Collections.ObjectModel;

namespace Qcd.TRNSYS.Studio.PlugIn.Component
{
    /// <summary>
    /// Header class
    /// </summary>
    public class Header : AbstractVariableSet
    {
        /// <summary>
        /// Constructor
        /// </summary>
        public Header()
        {
            this.Comments = new ObservableCollection<string>();
        }

        private int typeNumber;
        /// <summary>
        /// Type No.
        /// </summary>
        public int TypeNumber
        {
            get { return this.typeNumber; }
            set { this.SetProperty(ref this.typeNumber, value); }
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
