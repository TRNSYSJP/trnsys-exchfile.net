using ExchFile.Tests;
using Qcd.TRNSYS.Studio.PlugIn.Component;

namespace ComponentExchFile.Tests;

/// <summary>
/// 読み込みと保存
/// </summary>
[TestClass]
public class RoundTripTests
{
    private const string Basic = "Component_Basic.txt";
    private const string Cycles = "Component_Cycles.txt";
    private const string ExternalFiles = "Component_ExternalFiles.txt";

    private static ExchangeFile Parse(string text)
    {
        using var file = new TestFile { Text = text };
        return Parser.Parse(file.Path);
    }

    private static string Save(ExchangeFile exchangeFile)
    {
        using var file = new TestFile();
        Writer.Save(exchangeFile, file.Path);
        return file.Text;
    }

    private static string Replace(string text, string from, string to)
    {
        Assert.Contains(from, text);
        return text.Replace(from, to);
    }

    /// <summary>
    /// COMMENTS の中身を置き換える
    /// </summary>
    private static string WithComments(string body)
    {
        var text = TestFile.Sample(Basic);
        return Replace(text, "COMMENTS\r\n0\r\n", "COMMENTS\r\n" + body + "\r\n");
    }

    [TestMethod]
    [DataRow(Basic)]
    [DataRow(Cycles)]
    public void Save_KeepsTheFile(string name)
    {
        var text = TestFile.Sample(name);
        Assert.AreEqual(text, Save(Parse(text)));
    }

    [TestMethod]
    public void Parse_ReadsAllSections()
    {
        var file = Parse(TestFile.Sample(Cycles));

        Assert.AreEqual(202, file.Header.TypeNumber);
        Assert.AreEqual(3, file.Header.UnitNumber);
        Assert.AreEqual("Three Rooms", file.Header.TypeName);
        Assert.AreEqual(4, file.Inputs.NumberOfVariables);
        Assert.AreEqual(7, file.Parameters.NumberOfVariables);
        Assert.AreEqual(3, file.Derivatives.NumberOfVariables);
        Assert.AreEqual(3, file.Outputs.NumberOfVariables);

        var cycle = file.Parameters.Cycles.Single();
        Assert.AreEqual(3, cycle.CycleRepetition);
        Assert.AreEqual(1, cycle.FirstVar);
        Assert.AreEqual(2, cycle.LastVar);

        var variable = file.Parameters.Variables[1];
        Assert.AreEqual(30.0, variable.Value);
        Assert.AreEqual("Volume of room-1", variable.Comment);
        Assert.AreEqual("m^3", variable.Unit);
        Assert.AreEqual("0", variable.Min);
        Assert.AreEqual("+Inf", variable.Max);
    }

    /// <summary>
    /// Git などで改行が LF に変わったファイル
    /// </summary>
    [TestMethod]
    [DataRow(Basic)]
    [DataRow(Cycles)]
    [DataRow(ExternalFiles)]
    public void Parse_ReadsLfFile(string name)
    {
        var text = TestFile.Sample(name);
        Assert.AreEqual(Save(Parse(text)), Save(Parse(text.Replace("\r\n", "\n"))));
    }

    /// <summary>
    /// パスは *** から後ろだけを書き、読んだ値は変えない
    /// </summary>
    [TestMethod]
    public void Save_WritesWildcardPathWithoutFolder()
    {
        var text = TestFile.Sample(ExternalFiles);
        var file = Parse(text);

        Assert.AreEqual(Replace(text, @"C:\Projects\Sample\***.log !", "***.log   !"), Save(file));
        Assert.AreEqual(@"C:\Projects\Sample\***.log", file.ExternalFiles.StringVariables[1].Value);
    }

    [TestMethod]
    [DataRow("My Weather")]
    [DataRow("Weather!")]
    [DataRow("A! [x] | B!c")]
    [DataRow("")]
    public void TypeName_IsKept(string name)
    {
        var file = Parse(Replace(TestFile.Sample(Basic), "201 2 Simple Heater !", $"201 2 {name} !"));
        Assert.AreEqual(name, file.Header.TypeName);
        Assert.AreEqual(name, Parse(Save(file)).Header.TypeName);
    }

    [TestMethod]
    public void JapaneseText_IsKept()
    {
        const string name = "乾球温度 表";
        TestFile.RequireAnsi(name);
        var text = Replace(TestFile.Sample(Basic), "Inlet water temperature", name);
        Assert.AreEqual(text, Save(Parse(text)));
    }

    [TestMethod]
    [DataRow(@"C:\a!b.txt")]
    [DataRow("")]
    public void ExternalFilePath_IsKept(string path)
    {
        var file = Parse(TestFile.Sample(ExternalFiles));
        file.ExternalFiles.StringVariables[0].Value = path;
        var saved = Parse(Save(file)).ExternalFiles;
        Assert.AreEqual(2, saved.NumberOfStrings);
        Assert.AreEqual(path, saved.StringVariables[0].Value);
        Assert.AreEqual(" Which file contains the schedule?", saved.StringVariables[0].CommentBlock);
    }

    [TestMethod]
    public void SpecialCard_KeepsExclamationInQuotes()
    {
        var card = Parse(TestFile.Sample(ExternalFiles)).SpecialCards.StringVariables[1];
        Assert.AreEqual("\"Finished!\"", card.Value);
        Assert.AreEqual("Message at the end (enclose in double quotes)", card.CommentBlock);
    }

    /// <summary>
    /// Simulation Studio は、コメントの改行を CR+CR+LF と書き、行数を 1 少なく書く
    /// </summary>
    [TestMethod]
    public void Comments_WrittenByStudio()
    {
        var file = Parse(WithComments("4\r\none ! two ! three\r\r\n\r\r\n  indented\r\r\nOUTPUTS\r\r\nlast\r\n"));
        CollectionAssert.AreEqual(
            new[] { "one ! two ! three", "", "  indented", "OUTPUTS", "last" },
            file.Comments.StringVariables.Select(v => v.Value).ToArray());
        Assert.Contains("COMMENTS\r\n5\r\none ! two ! three\r\n\r\n  indented\r\nOUTPUTS\r\nlast\r\n\r\nOUTPUTS\r\n", Save(file));
    }

    [TestMethod]
    public void Comments_WithLineBreaks_AreWrittenAsLines()
    {
        var file = Parse(TestFile.Sample(Basic));
        file.Comments.StringVariables.Add(new StringVariable("a\r\nb\nc", null));
        Assert.Contains("COMMENTS\r\n3\r\na\r\nb\r\nc\r\n", Save(file));
    }

    [TestMethod]
    public void Save_KeepsTheExistingFile_IfTheContentIsBroken()
    {
        using var file = new TestFile { Text = "original" };
        var exchangeFile = Parse(TestFile.Sample(Basic));
        exchangeFile.Outputs = null;

        try { Writer.Save(exchangeFile, file.Path); }
        catch (Exception) { Assert.AreEqual("original", file.Text); return; }
        Assert.Fail("Save must fail.");
    }
}
