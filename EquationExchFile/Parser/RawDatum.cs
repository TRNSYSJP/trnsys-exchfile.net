using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Qcd.TRNSYS.Studio.PlugIn.Equation
{
    internal class RawDatum
    {

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="equ">Equation</param>
        /// <param name="name">Variable Name</param>
        /// <param name="comment">Comment</param>
        public RawDatum(string equ, string name, string comment)
        {
            this.Equation = equ;
            this.VariableName = name;
            this.Comment = comment;
        }

        /// <summary>
        /// Equation
        /// </summary>
        public string Equation { get; set; }
        /// <summary>
        /// Variable Name
        /// </summary>
        public string VariableName { get; set; }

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
            return this.Equation + this.Comment;
        }
    }
}