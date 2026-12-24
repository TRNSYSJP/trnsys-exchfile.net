using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;

namespace Qcd.TRNSYS.Studio.PlugIn.Equation
{
    public class Writer
    {
        /// <summary>
        /// Save the exchange file with the specified filename.
        /// </summary>
        /// <param name="exchfile"></param>
        /// <param name="fname"></param>
        public static void Save(ExchangeFile exchfile, string fname)
        {
            // Create the whole text before opening the file, so that the existing file is kept if the text can not be created.
            using (StringWriter writer = new StringWriter())
            {
                // Header section
                var header = exchfile.Header;
                foreach (var comment in header.Comments) writer.WriteLine(comment);
                writer.WriteLine("");
                writer.WriteLine(FormattableString.Invariant($"{header.UnitNumber} {toSingleLine(header.TypeName)}! [UnitNumber TypeName]"));
                writer.WriteLine("");

                // INPUTS
                writeVariableSet(writer, exchfile.Inputs, "INPUTS");
                writer.WriteLine("");


                // OUTPUTS
                writeVariableSet(writer, exchfile.Outputs, "OUTPUTS");
                //writer.WriteLine("");

                ExchangeFileEncoding.WriteAllText(fname, writer.ToString());
            }
        }

        ///// <summary>
        ///// write StringSet data
        ///// </summary>
        ///// <param name="writer"></param>
        ///// <param name="strs"></param>
        ///// <param name="name"></param>
        //private static void writeStringSet(StreamWriter writer, StringSet strs, string name)
        //{
        //    // name
        //    writer.WriteLine(name);

        //    // strings
        //    writer.WriteLine(strs.NumberOfStrings);
        //    string str = "";
        //    foreach (var val in strs.StringVariables)
        //    {

        //        if (string.IsNullOrEmpty(val.Value) == false && string.IsNullOrEmpty(val.CommentBlock))
        //        {
        //            // Only value exists.
        //            str = val.Value;
        //        }
        //        else if (string.IsNullOrEmpty(val.Value) && string.IsNullOrEmpty(val.CommentBlock) == false)
        //        {
        //            // Only comment exists.
        //            str = val.CommentBlock;
        //        }
        //        else
        //        {
        //            // both of value and comment exists.
        //            str = concatenate(val.Value, val.CommentBlock);
        //        }
        //        writer.WriteLine(str);
        //    }
        //    writer.WriteLine("");
        //}

        /// <summary>
        /// write VariableSet data
        /// </summary>
        /// <param name="writer"></param>
        /// <param name="vals"></param>
        /// <param name="name"></param>
        private static void writeVariableSet(TextWriter writer, VariableSet vals, string name)
        {
            writer.WriteLine(name);

            writer.WriteLine(vals.NumberOfVariables.ToString(CultureInfo.InvariantCulture));

            foreach (var val in vals.Variables)
            {
                string equ;
                if (!string.IsNullOrEmpty(val.Comment)) equ = $"{val.Equation}!{val.Comment}";
                else equ = $"{val.Equation}";
                writer.WriteLine($"{toSingleLine(equ)}|{toSingleLine(val.Name)}!{val.ConnectionStatus}");
            }
        }

        /// <summary>
        /// Replace the line breaks with a space. (an item must be written in one line, otherwise it is read as two items.)
        /// </summary>
        /// <param name="text">Text</param>
        /// <returns>Text without line breaks (empty string if the text is null)</returns>
        private static string toSingleLine(string text)
        {
            return (text ?? "").Replace("\r\n", " ").Replace('\r', ' ').Replace('\n', ' ');
        }

        /// <summary>
        /// Concatenate the values and comment text.
        /// </summary>
        /// <param name="num1">CycleRepetition</param>
        /// <param name="num2">FirstVar</param>
        /// <param name="num3">LastVar</param>
        /// <param name="text">Comment block</param>
        /// <returns></returns>
        private static string concatenate(int num1, int num2, int num3, string text)
        {
            var str = $"{num1} {num2} {num3}";
            str = string.Format("{0,-10}! {1}", str, text);
            return str;
        }

        /// <summary>
        /// Concatenate the values and comment text.
        /// </summary>
        /// <param name="num">Integer value</param>
        /// <param name="text">Comment block</param>
        /// <returns></returns>
        private static string concatenate(int num, string text)
        {
            var str = string.Format("{0,-9} ! {1}", num, text.Trim());
            return str;
        }

        /// <summary>
        /// Concatenate the values and comment text.
        /// </summary>
        /// <param name="num">Double value</param>
        /// <param name="text">Comment block</param>
        /// <returns></returns>
        private static string concatenate(double num, string text)
        {
            var str = string.Format("{0,-9} ! {1}", num, text.Trim());
            return str;
        }

        /// <summary>
        /// Concatenate the values and comment text.
        /// </summary>
        /// <param name="val">String Value</param>
        /// <param name="comment">Comment</param>
        /// <returns></returns>
        private static string concatenate(string val, string comment)
        {
            var str = string.Format("{0,-10}!{1}", val, comment);
            return str;
        }
    }
}