using System;
using System.Globalization;
using System.IO;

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

                ExchangeFileEncoding.WriteAllText(fname, writer.ToString());
            }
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
    }
}
