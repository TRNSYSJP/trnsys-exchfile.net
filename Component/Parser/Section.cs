using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Qcd.TRNSYS.Studio.PlugIn.Component
{
    /// <summary>
    /// Section class
    /// </summary>
    public class Section
    {
        /// <summary>
        /// Section
        /// </summary>
        /// <param name="sectionType">Section type</param>
        public Section(EnumSection sectionType)
        {
            //this.name = name;
            this.SectionType = sectionType;
            this.Strings = new List<string>();
            this.RawData = new List<RawDatum>();
            this.Variables = new List<Variable>();
        }

        /// <summary>
        /// Raw string data from the Simulation Studio
        /// </summary>
        public List<string> Strings { get; set; }

        
        /// <summary>
        /// Section type
        /// </summary>
        public EnumSection SectionType { get; set; }

        /// <summary>
        /// Variables list
        /// </summary>
        public List<RawDatum> RawData { get; set; }

        /// <summary>
        /// Variables list
        /// </summary>
        public List<Variable> Variables { get; set; }


    }
}
