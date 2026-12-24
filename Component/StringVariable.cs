using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using CommunityToolkit.Mvvm.ComponentModel;

namespace Qcd.TRNSYS.Studio.PlugIn.Component
{
    public class StringVariable : ObservableObject
    {
        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="val">String</param>
        /// <param name="str">Comment</param>
        public StringVariable(string val, string str)
        {
            this.Value = val;
            this.CommentBlock = str;
        }


        private string val;
        /// <summary>
        /// Value
        /// </summary>
        public string Value
        {
            get { return this.val; }
            set { this.SetProperty(ref this.val, value); }
        }

        private string comment;
        /// <summary>
        /// Comment String
        /// </summary>
        public string CommentBlock
        {
            get { return this.comment; }
            set { this.SetProperty(ref this.comment, value); }
        }
    }
}