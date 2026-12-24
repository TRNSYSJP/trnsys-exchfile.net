using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Qcd.TRNSYS.Studio.PlugIn.Component
{
    /// <summary>
    /// raw data class
    /// </summary>
    internal class RawDatum
    {

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="val"></param>
        /// <param name="comment"></param>
        public RawDatum(string val, string comment)
        {
            this.Val = val;
            this.Comment = comment;
        }

        /// <summary>
        /// Data
        /// </summary>
        public string Val { get; set; }

        /// <summary>
        /// Comment
        /// </summary>
        public string Comment { get; set; }

        /// <summary>
        /// the comment is enclosed by brackets.
        /// </summary>
        /// <returns></returns>
        public bool HasBrackets()
        {
            var str = this.Comment.Trim();
            if (str.StartsWith("[") && str.EndsWith("]")) return true;
            else return false;
        }

        public override string ToString()
        {
            return this.Comment == null ? this.Val : $"{this.Val}!{this.Comment}";
        }
    }
}
