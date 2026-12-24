using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Qcd.TRNSYS.Studio.PlugIn.Component
{
    public class Variable : ObservableObject
    {

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="val">Value</param>
        /// <param name="str">Commnet block</param>
        public Variable(double val, string str)
        {
            this.valueBlock = val.ToString(); // save the value as a text.
            this.commentBlock = str;
        }

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="val">Value block</param>
        /// <param name="str">Comment block</param>
        public Variable(string val, string str)
        {
            this.valueBlock = val;
            //if (double.TryParse(val, out double ret)) this.val = ret; // save the string as a value.
            this.commentBlock = str;
        }

        public Variable Clone()
        {
            Variable cloned = (Variable)MemberwiseClone();
            return cloned;
        }

        //public bool IsNumeric()
        //{
        //    if()
        //}

        //private double val;
        /// <summary>
        /// Numeric value
        /// </summary>
        public double Value
        {
            get
            {
                if (double.TryParse(this.valueBlock, out double ret)) return ret;
                else throw new InvalidCastException($"Existing saved values is a text type. It can not be referred to as a numerical value.({this.valueBlock})");
               
            }
            set
            {
                if (double.TryParse(this.valueBlock, out double ret)) this.SetProperty(ref this.valueBlock, value.ToString());
                else throw new InvalidCastException($"Existing saved values is a text type. It can not be set to a numerical value.({this.valueBlock})");
            }
        }


        /// <summary>
        /// Text value
        /// </summary>
        public string Text
        {
            get { return this.valueBlock; }
            set { this.SetProperty(ref this.valueBlock, value); }
        }

        private string commentBlock;
        /// <summary>
        /// all comment parts
        /// </summary>
        public string CommentBlock
        {
            get { return this.commentBlock; }
            set { this.SetProperty(ref this.commentBlock, value); }
        }

        private string comment;
        /// <summary>
        /// Comment
        /// </summary>
        public string Comment
        {
            get { return this.comment; }
            set { this.SetProperty(ref this.comment, value); }
        }

        private string unit;
        /// <summary>
        /// Unit
        /// </summary>
        public string Unit
        {
            get { return this.unit; }
            set { this.SetProperty(ref this.unit, value); }
        }

        private string min;
        /// <summary>
        /// Minimum value
        /// </summary>
        public string Min
        {
            get { return this.min; }
            set { this.SetProperty(ref this.min, value); }
        }

        private string max;
        /// <summary>
        /// Maximum value
        /// </summary>
        public string Max
        {
            get { return this.max; }
            set { this.SetProperty(ref this.max, value); }
        }

        private string valueBlock;
        /// <summary>
        /// Value part
        /// </summary>
        public string ValueBlock
        {
            get { return this.valueBlock; }
            set { this.SetProperty(ref this.valueBlock, value); }
        }

        /// <summary>
        /// Indicates whether the value is a text type.
        /// </summary>
        /// <returns></returns>
        public bool IsText()
        {
            if (double.TryParse(this.valueBlock, out double ret)) return false;
            else return true;

        }

        /// <summary>
        /// Indicates whether the value is a numerical type.
        /// </summary>
        /// <returns></returns>
        public bool IsNumeric()
        {
            if (double.TryParse(this.valueBlock, out double ret)) return true;
            else return false;
        }
    }
}
