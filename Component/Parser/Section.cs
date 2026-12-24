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
    internal class Section
    {
        /// <summary>
        /// Section
        /// </summary>
        /// <param name="sectionType">Section type</param>
        public Section(EnumSection sectionType)
        {
            this.SectionType = sectionType;
            this.Strings = new List<string>();
            this.RawData = new List<RawDatum>();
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
        /// Lines divided into the value and the comment
        /// </summary>
        public List<RawDatum> RawData { get; set; }
    }
}
