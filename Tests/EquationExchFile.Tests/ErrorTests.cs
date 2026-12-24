using System.Globalization;
using ExchFile.Tests;
using Qcd.TRNSYS.Studio.PlugIn.Equation;

namespace EquationExchFile.Tests;

/// <summary>
/// 地域設定、壊れたファイル、書けない文字、改行を含む値
/// </summary>
[TestClass]
public class ErrorTests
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

    [TestMethod]
    [DataRow("sv-SE")]
    [DataRow("tr-TR")]
    public void Text_DoesNotDependOnTheCulture(string culture)
    {
        var original = CultureInfo.CurrentCulture;
        try
        {
            CultureInfo.CurrentCulture = new CultureInfo(culture);
            var file = Parse(TestFile.Sample(Basic).Replace("INPUTS\r\n", "inputs\r\n"));
            file.Header.UnitNumber = -7;
            Assert.Contains("\r\n-7 Heating Schedule!", Save(file));
        }
        finally
        {
            CultureInfo.CurrentCulture = original;
        }
    }

    [TestMethod]
    [DataRow("INPUTS\r\n2\r\n", "INPUTS\r\n", "INPUTS")]
    [DataRow("INPUTS\r\n2\r\n|Tout!Connected\r\n|Troom!NotConnected\r\n", "INPUTS\r\n", "INPUTS")]
    [DataRow("OUTPUTS\r\n3\r\n", "OUTPUTS\r\nx\r\n", "OUTPUTS")]
    [DataRow("7 Heating Schedule! [UnitNumber TypeName]", "", "header")]
    public void Parse_BrokenFile_IsReported(string from, string to, string expected)
    {
        var text = TestFile.Sample(Basic);
        Assert.Contains(from, text);
        var ex = Assert.ThrowsExactly<InvalidDataException>(() => Parse(text.Replace(from, to)));
        Assert.Contains(expected, ex.Message);
    }

    [TestMethod]
    [DataRow("")]
    [DataRow("INPUTS\r\n")]
    [DataRow("7 A! [UnitNumber TypeName]\r\nINPUTS\r\n0\r\n")]
    public void Parse_OtherFile_IsReported(string text)
    {
        Assert.ThrowsExactly<InvalidDataException>(() => Parse(text));
    }

    [TestMethod]
    public void Save_UnsupportedCharacter_IsReportedAndTheFileIsKept()
    {
        using var file = new TestFile { Text = TestFile.Sample(Basic) };
        var before = file.Text;
        var exchangeFile = Parser.Parse(file.Path);
        exchangeFile.Outputs.Variables[0].Comment = "\U0001F600";

        Assert.ThrowsExactly<InvalidDataException>(() => Writer.Save(exchangeFile, file.Path));
        Assert.AreEqual(before, file.Text);
    }

    [TestMethod]
    public void LineBreaksInValues_AreReplacedWithSpaces()
    {
        var file = Parse(TestFile.Sample(Basic));
        file.Outputs.Variables[0].Comment = "Hour\r\nof the day";
        file.Outputs.Variables[1].Equation = "and(ge(HOD,7),\nlt(HOD,22))";

        var saved = Parse(Save(file));

        Assert.AreEqual(3, saved.Outputs.NumberOfVariables);
        Assert.AreEqual("Hour of the day", saved.Outputs.Variables[0].Comment);
        Assert.AreEqual("and(ge(HOD,7), lt(HOD,22))", saved.Outputs.Variables[1].Equation);
    }
}
