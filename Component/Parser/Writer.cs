using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Qcd.TRNSYS.Studio.PlugIn.Component
{
    /// <summary>
    /// Writer class
    /// </summary>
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
                writer.WriteLine(FormattableString.Invariant($"{header.TypeNumber} {header.UnitNumber} {toSingleLine(header.TypeName)} ! [TypeNumber UnitNumber TypeName]"));
                writer.WriteLine("");

                // INPUTS
                writeVariableSet(writer, exchfile.Inputs, "INPUTS");
                writer.WriteLine("");

                // PARAMETERS
                writeVariableSet(writer, exchfile.Parameters, "PARAMETERS");
                writer.WriteLine("");

                // DERIVATIVES
                writeVariableSet(writer, exchfile.Derivatives, "DERIVATIVES");
                writer.WriteLine("");


                // EXTERNAL_FILES
                writeStringSet_ext(writer, exchfile.ExternalFiles, "EXTERNAL_FILES");

                // SPECIAL_CARDS
                writeStringSet(writer, exchfile.SpecialCards, "SPECIAL_CARDS");

                // COMMENTS
                writeComments(writer, exchfile.Comments, "COMMENTS");


                // OUTPUTS
                writeVariableSet(writer, exchfile.Outputs, "OUTPUTS");
                //writer.WriteLine("");

                ExchangeFileEncoding.WriteAllText(fname, writer.ToString());
            }
        }

        /// <summary>
        /// write StringSet data for the EXTERNAL_FILES
        /// </summary>
        /// <param name="writer"></param>
        /// <param name="strs"></param>
        /// <param name="name"></param>
        private static void writeStringSet_ext(TextWriter writer, StringSet strs, string name)
        {
            // name
            writer.WriteLine(name);

            // strings
            writer.WriteLine(strs.NumberOfStrings.ToString(CultureInfo.InvariantCulture));
            foreach (var val in strs.StringVariables)
            {
                // Write "path ! question" as same as the Simulation Studio.
                // (the spaces on both sides of the separator are necessary, because the path may contain '!'.)
                var path = toSingleLine(val.Value).TrimEnd();

                // If the path contains "***", write only the part from "***". (the value itself is not changed.)
                if (path.Contains("***")) path = path.Substring(path.IndexOf("***", StringComparison.Ordinal));

                var question = toSingleLine(val.CommentBlock);
                if (path != "" && question == "" && !path.Contains('!')) writer.WriteLine(path);
                else if (question == "" || question.StartsWith(' ')) writer.WriteLine($"{path,-9} !{question}");
                else writer.WriteLine($"{path,-9} ! {question}");
            }
            writer.WriteLine("");
        }


        /// <summary>
        /// write StringSet data
        /// </summary>
        /// <param name="writer"></param>
        /// <param name="strs"></param>
        /// <param name="name"></param>
        private static void writeStringSet(TextWriter writer, StringSet strs, string name)
        {
            // name
            writer.WriteLine(name);

            // strings
            writer.WriteLine(strs.NumberOfStrings.ToString(CultureInfo.InvariantCulture));
            foreach (var val in strs.StringVariables)
            {
                var card = toSingleLine(val.Value);
                var comment = toSingleLine(val.CommentBlock);

                // Only value exists.
                if (!string.IsNullOrWhiteSpace(card) && !card.Contains('!') && comment == "") writer.WriteLine(card);
                // both of value and comment exists. (the separator is necessary even if the value is empty or contains '!'.)
                // Note that '!' outside the double quotes in the value is read as the separator. (the Simulation Studio does the same.)
                else writer.WriteLine(concatenate(card, comment));
            }
            writer.WriteLine("");
        }

        /// <summary>
        /// write the COMMENTS (free text, there is no separator between the value and the comment)
        /// </summary>
        /// <param name="writer"></param>
        /// <param name="strs"></param>
        /// <param name="name"></param>
        private static void writeComments(TextWriter writer, StringSet strs, string name)
        {
            var lines = new List<string>();
            foreach (var val in strs.StringVariables)
            {
                string str;
                if (string.IsNullOrEmpty(val.CommentBlock)) str = val.Value ?? "";
                else if (string.IsNullOrEmpty(val.Value)) str = val.CommentBlock;
                else str = $"{val.Value}!{val.CommentBlock}";

                // The value may have line breaks.
                // ("\r\r\n" is the line break of the comment written by the Simulation Studio.)
                lines.AddRange(str.Replace("\r\r\n", "\n").Replace("\r\n", "\n").Replace('\r', '\n').Split('\n'));
            }

            // name
            writer.WriteLine(name);

            // strings (the Simulation Studio drops the last line if the number of lines is less than the actual lines.)
            writer.WriteLine(lines.Count.ToString(CultureInfo.InvariantCulture));
            foreach (var line in lines) writer.WriteLine(line);
            writer.WriteLine("");
        }

        /// <summary>
        /// write VariableSet data
        /// </summary>
        /// <param name="writer"></param>
        /// <param name="vals"></param>
        /// <param name="name"></param>
        private static void writeVariableSet(TextWriter writer, VariableSet vals, string name)
        {
            writer.WriteLine(name);

            // [Number of cycles]
            var str = concatenate(vals.NumberOfCycles, "[Number of cycles]");
            writer.WriteLine(str);

            // [Number of variables]
            foreach (var cycle in vals.Cycles)
            {
                str = concatenate(cycle.CycleRepetition, cycle.FirstVar, cycle.LastVar, "[CycleRepetition FirstVar LastVar]");
                writer.WriteLine(str);
            }
            // [Number of variables]
            str = concatenate(vals.NumberOfVariables, "[Number of variables]");
            writer.WriteLine(str);
            foreach (var val in vals.Variables)
            {
                str = concatenate(toSingleLine(val.ValueBlock), toSingleLine(val.CommentBlock));
                writer.WriteLine(str);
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
            var str = FormattableString.Invariant($"{num1} {num2} {num3}");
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
            var str = string.Format(CultureInfo.InvariantCulture, "{0,-9} ! {1}", num, text.Trim());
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
            var str = string.Format(CultureInfo.InvariantCulture, "{0,-9} ! {1}", num, text.Trim());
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
