using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Qcd.TRNSYS.Studio.PlugIn.Component
{
    public class Parser
    {
        public static ExchangeFile Parse(string fname)
        {
            ExchangeFile exchangeFile = new ExchangeFile();
            exchangeFile.Filename = fname;

            // Reading the text file into a string list.
            var strings = loadRawData(fname);

            var sections = new List<Section>();

            // create a new section for the header section.
            var section = new Section(EnumSection.Header);
            sections.Add(section);

            // the comment is free text and may contain the section names,
            // so the COMMENTS section continues until the last "OUTPUTS" (the OUTPUTS section is always at the end of the file).
            var lastOutputs = strings.FindLastIndex(s => s.Trim().ToUpperInvariant() == "OUTPUTS");

            for (int i = 0; i < strings.Count; i++)
            {
                var curLine = strings[i];
                var str = curLine.Trim().ToUpperInvariant();

                if (section.SectionType == EnumSection.COMMENTS && i < lastOutputs)
                {
                    section.Strings.Add(curLine);
                    continue;
                }

                if (str == "INPUTS"
                    || str == "PARAMETERS"
                    || str == "DERIVATIVES"
                    || str == "EXTERNAL_FILES"
                    || str == "SPECIAL_CARDS"
                    || str == "COMMENTS"
                    || str == "OUTPUTS")
                {
                    // create a new section for raw data
                    var secType = Enum.Parse<EnumSection>(str);
                    section = new Section(secType);
                    sections.Add(section);
                    continue;
                }
                section.Strings.Add(curLine);// 生データをそのまま保存する
            }


            // Parsing the raw strings and generate RawDatum instances.
            foreach (var sec in sections)
            {
                foreach (var curLine in sec.Strings)
                {
                    var str = curLine.Trim();

                    // the COMMENTS section is free text, so the line is not split by '!' and the blank lines are kept.
                    // (the Simulation Studio writes "\r\r\n" as a line break of the comment, so '\r' remains at the end of the line.)
                    if (sec.SectionType == EnumSection.COMMENTS)
                    {
                        if (sec.RawData.Count > 0) sec.RawData.Add(new RawDatum(curLine.TrimEnd('\r'), null));
                        else if (!string.IsNullOrEmpty(str)) sec.RawData.Add(new RawDatum(str.Split('!')[0], null)); // number of lines
                        continue;
                    }

                    // skip null data
                    if (string.IsNullOrEmpty(str)) continue;

                    // the str has comment only.
                    // (a line whose value is empty also begins with '!', so this is only for the header.)
                    if (sec.SectionType == EnumSection.Header && str.StartsWith('!'))
                    {
                        sec.RawData.Add(new RawDatum(null, str.Trim()));
                        continue;
                    }

                    // the type name (component title) in the header may contain '!',
                    // so the comment begins after the last '!'.
                    if (sec.SectionType == EnumSection.Header)
                    {
                        var pos = str.LastIndexOf('!');
                        if (pos < 0) throw new InvalidDataException($"Can not parse the raw string({curLine})");
                        sec.RawData.Add(new RawDatum(str.Substring(0, pos), str.Substring(pos + 1)));
                        continue;
                    }

                    // ths str has both of value and comment.
                    var sep = findSeparator(sec.SectionType, str);
                    if (sep < 0) sec.RawData.Add(new RawDatum(str, null));
                    else sec.RawData.Add(new RawDatum(str.Substring(0, sep).TrimEnd(' '), str.Substring(sep + 1))); // the padding before the separator is not a part of the value.
                }

                // remove the separator of the sections (the blank lines at the end of the COMMENTS section).
                // The blank lines at the end of the comment are also removed on purpose, because they can not be distinguished from the separator.
                if (sec.SectionType == EnumSection.COMMENTS)
                {
                    while (sec.RawData.Count > 0 && string.IsNullOrWhiteSpace(sec.RawData[sec.RawData.Count - 1].Val)) sec.RawData.RemoveAt(sec.RawData.Count - 1);
                }
            }

            // create new instances of exchange file classes.
            foreach (var sec in sections)
            {
                switch(sec.SectionType)
                {
                    case EnumSection.Header:

                        var header = new Header();
                        foreach(var raw in sec.RawData)
                        {
                            // comment
                            if (raw.Val == null) header.Comments.Add(raw.Comment);

                            // the rawdata is variables.
                            if(raw.HasBrackets())
                            {
                                // Type No, Unit No and Type name
                                // (the type name is the rest of the value, it may contain spaces or be empty)
                                string[] strs = raw.Val.Split(' ', 3, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
                                if (strs.Length < 2 || !tryParse(strs[0], out int typeNumber) || !tryParse(strs[1], out int unitNumber))
                                    throw new InvalidDataException($"Can not parse the raw string({raw.Val}!{raw.Comment})");
                                header.TypeNumber   = typeNumber;
                                header.UnitNumber   = unitNumber;
                                header.TypeName     = strs.Length > 2 ? strs[2] : "";
                                exchangeFile.Header = header;
                            }
                        }
                        break;

                    case EnumSection.INPUTS:
                        exchangeFile.Inputs = new Inputs();
                        parseVariableSet(sec, exchangeFile.Inputs);
                        break;

                    case EnumSection.PARAMETERS:
                        exchangeFile.Parameters = new Parameters();
                        parseVariableSet(sec, exchangeFile.Parameters);
                        break;

                    case EnumSection.DERIVATIVES:
                        exchangeFile.Derivatives = new Derivatives();
                        parseVariableSet(sec, exchangeFile.Derivatives);
                        break;

                    case EnumSection.OUTPUTS:
                        exchangeFile.Outputs = new Outputs();
                        parseVariableSet(sec, exchangeFile.Outputs);
                        break;
       

                    case EnumSection.EXTERNAL_FILES:
                        exchangeFile.ExternalFiles = new ExternalFiles();
                        parseStringSet(sec, exchangeFile.ExternalFiles);
                        break;

                    case EnumSection.SPECIAL_CARDS:
                        exchangeFile.SpecialCards = new SpecialCards();
                        parseStringSet(sec, exchangeFile.SpecialCards);
                        break;

                    case EnumSection.COMMENTS:
                        exchangeFile.Comments = new Comments();
                        parseStringSet(sec, exchangeFile.Comments);
                        break;

                    default:
                        throw new NotImplementedException("Unsupported section type");
                }
            }


            // All of the sections are necessary to save the file.
            requireSection(exchangeFile.Header, "header line, \"[TypeNumber UnitNumber TypeName]\"");
            requireSection(exchangeFile.Inputs, nameof(EnumSection.INPUTS));
            requireSection(exchangeFile.Parameters, nameof(EnumSection.PARAMETERS));
            requireSection(exchangeFile.Derivatives, nameof(EnumSection.DERIVATIVES));
            requireSection(exchangeFile.ExternalFiles, nameof(EnumSection.EXTERNAL_FILES));
            requireSection(exchangeFile.SpecialCards, nameof(EnumSection.SPECIAL_CARDS));
            requireSection(exchangeFile.Comments, nameof(EnumSection.COMMENTS));
            requireSection(exchangeFile.Outputs, nameof(EnumSection.OUTPUTS));

            return exchangeFile;
        }

        /// <summary>
        /// Find the position of '!' that separates the value and the comment.
        /// </summary>
        /// <remarks>
        /// Basically it is the first '!', as same as the Simulation Studio.
        /// If the line has only one '!', it is always the separator.
        /// The path that contains " !" or begins with '!' is not supported, because it can not be distinguished from the separator.
        /// (the Simulation Studio also cuts the path at the first '!' when it reads the file.)
        /// The line that the Simulation Studio does not write, such as "path! question ! note" or a card with unpaired '"',
        /// may be separated at the wrong '!' if it has two or more '!'.
        /// </remarks>
        /// <param name="secType">Section type</param>
        /// <param name="str">Trimmed line</param>
        /// <returns>Position of the separator, or -1 if the line has no separator.</returns>
        private static int findSeparator(EnumSection secType, string str)
        {
            if (secType == EnumSection.EXTERNAL_FILES)
            {
                // The Simulation Studio writes "path ! question", so '!' without the space before it is a part of the path.
                // (the line is trimmed. the space is added to find the separator of the empty path.)
                var pos = $" {str}".IndexOf(" !", StringComparison.Ordinal);
                if (pos >= 0) return pos;
            }
            else if (secType == EnumSection.SPECIAL_CARDS)
            {
                // The text in the double quotes may contain '!'.
                var quoted = false;
                for (int i = 0; i < str.Length; i++)
                {
                    if (str[i] == '"') quoted = !quoted;
                    else if (str[i] == '!' && !quoted) return i;
                }
            }

            return str.IndexOf('!');
        }

        /// <summary>
        /// Throw an exception if the section is not found.
        /// </summary>
        /// <param name="section">Section</param>
        /// <param name="name">Name for the message</param>
        private static void requireSection(object section, string name)
        {
            if (section == null) throw new InvalidDataException($"This is not an Exchange File of a component, or it is broken. ({name} is not found.)");
        }

        /// <summary>
        /// Convert the text to an integer, regardless of the regional settings of Windows.
        /// </summary>
        private static bool tryParse(string text, out int number)
        {
            return int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out number);
        }

        /// <summary>
        /// Get the number at the specified line of the section. (number of cycles, variables, etc.)
        /// </summary>
        /// <param name="sec">Section</param>
        /// <param name="index">Index of the line</param>
        /// <returns>Number</returns>
        private static int parseCount(Section sec, int index)
        {
            if (index >= sec.RawData.Count) throw new InvalidDataException($"The {sec.SectionType} section is broken. (The number of the items is not found.)");
            if (!tryParse(sec.RawData[index].Val, out int count) || count < 0) throw new InvalidDataException($"The {sec.SectionType} section is broken. Can not parse the number of the items ({sec.RawData[index].Val})");
            return count;
        }

        /// <summary>
        /// Initializing StringSet instance with the Section data.
        /// </summary>
        /// <param name="sec"></param>
        /// <param name="strset"></param>
        private static void parseStringSet(Section sec, StringSet strset)
        {
            // number of ext files, special cards or comments.
            // (only checked, because the Simulation Studio writes the number of the comments less than the actual lines.)
            parseCount(sec, 0);

            // adding the comment block to the StringSet.
            for (int i = 1; i < sec.RawData.Count; i++)
            {
                strset.StringVariables.Add(new StringVariable(sec.RawData[i].Val, sec.RawData[i].Comment));
            }
        }

        /// <summary>
        /// Initializing VariableSet instance using the Section data.
        /// </summary>
        /// <param name="sec">Section</param>
        /// <param name="valset">VariableSet</param>
        private static void parseVariableSet( Section sec, VariableSet valset)
        {

            //[Number of cycles]
            var cycles = parseCount(sec, 0);

            //[CycleRepetition FirstVar LastVar]
            for (int i = 1; i <= cycles; i++)
            {
                if (i >= sec.RawData.Count) throw new InvalidDataException($"The {sec.SectionType} section is broken. (The number of cycles is {cycles}, but there are only {i - 1}.)");

                string[] strs = sec.RawData[i].Val.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                if (strs.Length != 3 || !tryParse(strs[0], out int repetition) || !tryParse(strs[1], out int first) || !tryParse(strs[2], out int last))
                    throw new InvalidDataException($"The {sec.SectionType} section is broken. Can not parse the cycle ({sec.RawData[i].Val})");
                valset.Cycles.Add(new Cycle { CycleRepetition = repetition, FirstVar = first, LastVar = last });
            }

            // [Number of variables]
            int index = 1 + cycles;
            parseCount(sec, index);
            index++;
            for (int i = index; i < sec.RawData.Count; i++)
            {
                // "value ! name|unit|min|max"
                var raw = sec.RawData[i];
                if (raw.Comment == null || raw.Comment.Split('|').Length < 4) throw new InvalidDataException($"The {sec.SectionType} section is broken. Can not parse the variable ({raw})");
                valset.Variables.Add(new Variable(raw.Val.Trim(), raw.Comment));
            }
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
                //string line = "";
                //List<string> list = new List<string>();
                //while ((line = reader.ReadLine()) != null)
                //{
                //    list.Add(line);
                //}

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
    }
}
