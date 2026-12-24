using ExchFile.Tests;
using Qcd.TRNSYS.Studio.PlugIn.Equation;

namespace EquationExchFile.Tests;

/// <summary>
/// 読み込みと保存
/// </summary>
[TestClass]
public class RoundTripTests
{
    private const string Basic = "Equation_Basic.txt";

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

    [TestMethod]
    public void Save_KeepsTheFile()
    {
        var text = TestFile.Sample(Basic);
        Assert.AreEqual(text, Save(Parse(text)));
    }

    [TestMethod]
    public void Parse_ReadsAllSections()
    {
        var file = Parse(TestFile.Sample(Basic));

        Assert.AreEqual(7, file.Header.UnitNumber);
        Assert.AreEqual("Heating Schedule", file.Header.TypeName);
        CollectionAssert.AreEqual(new[] { "Tout", "Troom" }, file.Inputs.Variables.Select(v => v.Name).ToArray());
        Assert.AreEqual(3, file.Outputs.NumberOfVariables);

        var variable = file.Outputs.Variables[2];
        Assert.AreEqual("HEATER", variable.Name);
        Assert.AreEqual("and(DAYTIME,lt(Troom,20))", variable.Equation);
        Assert.AreEqual("On if the room is cold in the daytime", variable.Comment);
        Assert.AreEqual(EnumConnectionStatus.Connected, variable.ConnectionStatus);
    }

    [TestMethod]
    public void Parse_ReadsLfFile()
    {
        var text = TestFile.Sample(Basic);
        Assert.AreEqual(text, Save(Parse(text.Replace("\r\n", "\n"))));
    }

    [TestMethod]
    [DataRow("My Equations")]
    [DataRow("A  B")]
    [DataRow("A|B")]
    [DataRow("A! [x] | B!c")]
    [DataRow("")]
    public void TypeName_IsKept(string name)
    {
        var file = Parse(Replace(TestFile.Sample(Basic), "7 Heating Schedule!", $"7 {name}!"));
        Assert.AreEqual(name, file.Header.TypeName);
        Assert.AreEqual(name, Parse(Save(file)).Header.TypeName);
    }

    /// <summary>
    /// 式のコメントの ! と |、空の式
    /// </summary>
    [TestMethod]
    [DataRow("mod(TIME,24)!c1!c2|HOD!NotConnected", "mod(TIME,24)", "c1!c2")]
    [DataRow("mod(TIME,24)!heating|cooling|HOD!NotConnected", "mod(TIME,24)", "heating|cooling")]
    [DataRow("!Hour|HOD!NotConnected", "", "Hour")]
    public void EquationComment_IsKept(string line, string equation, string comment)
    {
        var text = Replace(TestFile.Sample(Basic), "mod(TIME,24)!Hour of the day|HOD!NotConnected", line);
        var file = Parse(text);
        Assert.AreEqual(equation, file.Outputs.Variables[0].Equation);
        Assert.AreEqual(comment, file.Outputs.Variables[0].Comment);
        Assert.AreEqual(text, Save(file));
    }

    [TestMethod]
    public void JapaneseText_IsKept()
    {
        const string comment = "暖房期間 表";
        TestFile.RequireAnsi(comment);
        var text = Replace(TestFile.Sample(Basic), "Hour of the day", comment);
        Assert.AreEqual(text, Save(Parse(text)));
    }

    [TestMethod]
    [DataRow("7 Heating Schedule! [UnitNumber TypeName]", "Heating Schedule! [UnitNumber TypeName]")]
    [DataRow("|Tout!Connected", "Tout")]
    [DataRow("|Tout!Connected", "|Tout!Unknown")]
    public void Parse_BrokenLine_IsReported(string from, string to)
    {
        Assert.ThrowsExactly<InvalidDataException>(() => Parse(Replace(TestFile.Sample(Basic), from, to)));
    }
}
