using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Globalization;

namespace Qcd.TRNSYS.Studio.PlugIn.Component
{
    public class Variable : ObservableObject
    {

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="val">Value</param>
        /// <param name="str">Comment block</param>
        public Variable(double val, string str)
        {
            this.valueBlock = val.ToString(CultureInfo.InvariantCulture); // save the value as a text.
            this.CommentBlock = str;
        }

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="val">Value block</param>
        /// <param name="str">Comment block</param>
        public Variable(string val, string str)
        {
            this.valueBlock = val;
            this.CommentBlock = str;
        }

        public Variable Clone()
        {
            Variable cloned = (Variable)MemberwiseClone();
            return cloned;
        }

        /// <summary>
        /// Convert the value to a number. (The decimal separator is always '.', regardless of the regional settings of Windows.)
        /// </summary>
        private bool tryGetNumber(out double number)
        {
            return double.TryParse(this.valueBlock, NumberStyles.Float, CultureInfo.InvariantCulture, out number);
        }

        /// <summary>
        /// Change the value and notify all of the properties that refer to it.
        /// </summary>
        private void setValueBlock(string value)
        {
            if (!this.SetProperty(ref this.valueBlock, value, nameof(this.ValueBlock))) return;
            this.OnPropertyChanged(nameof(this.Text));
            this.OnPropertyChanged(nameof(this.Value));
        }

        /// <summary>
        /// Numeric value
        /// </summary>
        public double Value
        {
            get
            {
                if (tryGetNumber(out double ret)) return ret;
                else throw new InvalidCastException($"Existing saved values is a text type. It can not be referred to as a numerical value.({this.valueBlock})");

            }
            set
            {
                if (tryGetNumber(out _)) setValueBlock(value.ToString(CultureInfo.InvariantCulture));
                else throw new InvalidCastException($"Existing saved values is a text type. It can not be set to a numerical value.({this.valueBlock})");
            }
        }

        /// <summary>
        /// Text value
        /// </summary>
        public string Text
        {
            get { return this.valueBlock; }
            set { setValueBlock(value); }
        }

        private string commentBlock;
        /// <summary>
        /// all comment parts ("name|unit|min|max", and the connection status for the INPUTS)
        /// </summary>
        /// <remarks>
        /// This is the text written to the file. Change this to change the name, the unit, the minimum or the maximum value.
        /// </remarks>
        public string CommentBlock
        {
            get { return this.commentBlock; }
            set
            {
                this.SetProperty(ref this.commentBlock, value);

                var parts = (value ?? "").Split('|');
                this.Comment = parts[0].Trim();
                this.Unit = parts.Length > 1 ? parts[1].Trim() : "";
                this.Min = parts.Length > 2 ? parts[2].Trim() : "";
                this.Max = parts.Length > 3 ? parts[3].Trim() : "";
            }
        }

        private string comment;
        /// <summary>
        /// Name of the variable (read from the <see cref="CommentBlock"/>)
        /// </summary>
        public string Comment
        {
            get { return this.comment; }
            private set { this.SetProperty(ref this.comment, value); }
        }

        private string unit;
        /// <summary>
        /// Unit (read from the <see cref="CommentBlock"/>)
        /// </summary>
        public string Unit
        {
            get { return this.unit; }
            private set { this.SetProperty(ref this.unit, value); }
        }

        private string min;
        /// <summary>
        /// Minimum value (read from the <see cref="CommentBlock"/>)
        /// </summary>
        public string Min
        {
            get { return this.min; }
            private set { this.SetProperty(ref this.min, value); }
        }

        private string max;
        /// <summary>
        /// Maximum value (read from the <see cref="CommentBlock"/>)
        /// </summary>
        public string Max
        {
            get { return this.max; }
            private set { this.SetProperty(ref this.max, value); }
        }

        private string valueBlock;
        /// <summary>
        /// Value part
        /// </summary>
        public string ValueBlock
        {
            get { return this.valueBlock; }
            set { setValueBlock(value); }
        }

        /// <summary>
        /// Indicates whether the value is a text type.
        /// </summary>
        /// <returns></returns>
        public bool IsText()
        {
            return !tryGetNumber(out _);
        }

        /// <summary>
        /// Indicates whether the value is a numerical type.
        /// </summary>
        /// <returns></returns>
        public bool IsNumeric()
        {
            return tryGetNumber(out _);
        }
    }
}
