using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;

namespace Qcd.TRNSYS.Studio.PlugIn.Equation
{
    public class Parser
    {
        public static ExchangeFile Parse(string fname)
        {
            ExchangeFile exchangeFile = new ExchangeFile();
            exchangeFile.Filename = fname; // save the filename.

            // Reading the text file into a string list.
            var strings = loadRawData(fname);

            var sections = new List<Section>();

            // create a new section for the header section.
            var section = new Section(EnumSection.Header);
            sections.Add(section);

            foreach (var curLine in strings)
            {
                var str = curLine.Trim().ToUpperInvariant();

                if (str == "INPUTS" || str == "OUTPUTS")
                {
                    // create a new section for raw data
                    var secType = Enum.Parse<EnumSection>(str);
                    section = new Section(secType);
                    sections.Add(section);
                    continue;
                }
                section.Strings.Add(curLine);// adding the current line to the current section.
            }



            // Parsing the raw strings and generate RawDatum instances.
            foreach (var sec in sections)
            {
                foreach (var curLine in sec.Strings)
                {
                    var str = curLine.Trim();
                    // skip null data
                    if (string.IsNullOrEmpty(str)) continue;

                    // the str has comment only.
                    // (a variable whose equation is empty also begins with '!', so this is only for the header.)
                    if (sec.SectionType == EnumSection.Header && str.StartsWith('!'))
                    {
                        sec.RawData.Add(new RawDatum(null, null, str.Trim()));
                        continue;
                    }

                    // the type name (equation title) in the header may contain '!' or '|',
                    // so the line is not split by '|' and the comment begins after the last '!'.
                    if (sec.SectionType == EnumSection.Header)
                    {
                        var pos = str.LastIndexOf('!');
                        if (pos < 0) throw new InvalidDataException($"Can not parse the raw string({curLine})");
                        sec.RawData.Add(new RawDatum(null, str.Substring(0, pos), str.Substring(pos + 1)));
                        continue;
                    }

                    // the str has both of value and comment.
                    // (the comment of the equation may contain '|', so the line is split by the last '|'.)
                    var sep = str.LastIndexOf('|');
                    if (sep < 0 && sec.RawData.Count == 0)
                    {
                        // Number of variables
                        string[] strs2 = str.Split('!');
                        if (strs2.Length == 1) sec.RawData.Add(new RawDatum(strs2[0], null, null));
                        else sec.RawData.Add(new RawDatum(null, strs2[0], strs2[1])); 
                    }
                    else
                    {
                        // Equation, Variable name and Comment
                        string[] strs3 = str.Substring(sep + 1).Split('!');
                        if (sep < 0 || strs3.Length < 2) throw new InvalidDataException($"Can not parse the raw string({curLine})");
                        sec.RawData.Add(new RawDatum(str.Substring(0, sep), strs3[0], strs3[1]));
                    }
                }
            }



            // create new instances of exchange file classes.
            foreach (var sec in sections)
            {
                switch (sec.SectionType)
                {
                    case EnumSection.Header:

                        var header = new Header();
                        foreach (var raw in sec.RawData)
                        {
                            // comment
                            if (raw.Equation == null && raw.VariableName == null)
                            {
                                header.Comments.Add(raw.Comment);
                                continue;
                            }

                            // the rawdata is variables.
                            if (raw.HasBrackets())
                            {
                                // Unit No and Type name
                                // (the type name is the rest of the value, it may contain spaces or be empty)
                                string[] strs = raw.VariableName.Split(' ', 2, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
                                if (strs.Length < 1 || !tryParse(strs[0], out int unitNumber))
                                    throw new InvalidDataException($"Can not parse the raw string({raw.VariableName}!{raw.Comment})");
                                header.UnitNumber = unitNumber;
                                header.TypeName = strs.Length > 1 ? strs[1] : "";
                                exchangeFile.Header = header;
                            }
                        }
                        break;

                    case EnumSection.INPUTS:
                        exchangeFile.Inputs = new Inputs();
                        parseVariableSet(sec, exchangeFile.Inputs);
                        break;

                    case EnumSection.OUTPUTS:
                        exchangeFile.Outputs = new Outputs();
                        parseVariableSet(sec, exchangeFile.Outputs);
                        break;

                    default:
                        throw new NotImplementedException("Unsupported section type");
                }
            }

            // All of the sections are necessary to save the file.
            requireSection(exchangeFile.Header, "header line, \"[UnitNumber TypeName]\"");
            requireSection(exchangeFile.Inputs, nameof(EnumSection.INPUTS));
            requireSection(exchangeFile.Outputs, nameof(EnumSection.OUTPUTS));

            return exchangeFile;
        }

        /// <summary>
        /// Throw an exception if the section is not found.
        /// </summary>
        /// <param name="section">Section</param>
        /// <param name="name">Name for the message</param>
        private static void requireSection(object section, string name)
        {
            if (section == null) throw new InvalidDataException($"This is not an Exchange File of an equation, or it is broken. ({name} is not found.)");
        }

        /// <summary>
        /// Convert the text to an integer, regardless of the regional settings of Windows.
        /// </summary>
        private static bool tryParse(string text, out int number)
        {
            return int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out number);
        }

        /// <summary>
        /// Loading the file and convert it to a string list.
        /// </summary>
        /// <param name="fname">file name</param>
        /// <returns></returns>
        private static List<string> loadRawData(string fname)
        {
            using (StreamReader reader = new StreamReader(fname, ExchangeFileEncoding.Ansi))
            {

                var text = reader.ReadToEnd();

                // The Simulation Studio writes CR+LF, but the file may have been converted to LF (by Git, an editor, etc.).
                // The first line break decides which one the file uses, so that a CR+LF file is always split only by CR+LF.
                // (the '\r' that remains at the end of a line in the LF file is removed later.)
                var pos = text.IndexOf('\n');
                string nl = (pos > 0 && text[pos - 1] == '\r') ? "\r\n" : "\n";
                string[] rawStrings = text.Split(new string[] { nl }, StringSplitOptions.None);

                var strings = new List<string>(rawStrings);

                return strings;
            }
        }


        /// <summary>
        /// Initializing VariableSet instance using the Section data.
        /// </summary>
        /// <param name="sec">Section</param>
        /// <param name="valset">VariableSet</param>
        private static void parseVariableSet(Section sec, VariableSet valset)
        {
            // number of variables
            if (sec.RawData.Count == 0) throw new InvalidDataException($"The {sec.SectionType} section is broken. (The number of variables is not found.)");
            var count = sec.RawData[0].Equation ?? sec.RawData[0].VariableName;
            if (!tryParse(count, out _)) throw new InvalidDataException($"The {sec.SectionType} section is broken. Can not parse the number of variables ({count})");

            for (int i = 1; i < sec.RawData.Count; i++)
            {

                // equation (the comment begins after the first '!', it may contain '!')
                string equ, comment;
                string[] str = sec.RawData[i].Equation.Split('!', 2);
                if (str.Length == 1)
                {
                    equ = str[0];
                    comment = null;
                }
                else
                {
                    equ = str[0];
                    comment = str[1];
                }

                // connection status
                EnumConnectionStatus status;
                var statusText = sec.RawData[i].Comment.Trim().ToUpperInvariant();
                if (statusText == "CONNECTED") status = EnumConnectionStatus.Connected;
                else if (statusText == "NOTCONNECTED") status = EnumConnectionStatus.NotConnected;
                else throw new InvalidDataException($"Can not parse connection status string({sec.RawData[i].Comment})");


                var variable = new Variable(sec.RawData[i].VariableName, equ, comment, status);
                valset.Variables.Add(variable);
            }
        }
    }
}