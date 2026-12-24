using System.Globalization;
using ExchFile.Tests;
using Qcd.TRNSYS.Studio.PlugIn.Component;

namespace ComponentExchFile.Tests;

/// <summary>
/// 地域設定、壊れたファイル、書けない文字、改行を含む値
/// </summary>
[TestClass]
public class ErrorTests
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
    /// 小数点が ',' の地域設定（ドイツ語）、負号や大文字の扱いが違う地域設定（スウェーデン語、トルコ語）
    /// </summary>
    [TestMethod]
    [DataRow("de-DE")]
    [DataRow("sv-SE")]
    [DataRow("tr-TR")]
    [DataRow("ja-JP")]
    public void Numbers_DoNotDependOnTheCulture(string culture)
    {
        var original = CultureInfo.CurrentCulture;
        try
        {
            CultureInfo.CurrentCulture = new CultureInfo(culture);

            var text = TestFile.Sample(Basic);
            var file = Parse(Replace(text, "INPUTS\r\n", "inputs\r\n"));
            Assert.AreEqual(0.9, file.Parameters.Variables[1].Value);

            file.Inputs.Variables[0].Value = -3.14;
            file.Header.UnitNumber = -5;
            var saved = Save(file);
            Assert.Contains("\r\n-3.14     ! Inlet water temperature|", saved);
            Assert.Contains("\r\n201 -5 Simple Heater !", saved);
            Assert.AreEqual(-3.14, Parse(saved).Inputs.Variables[0].Value);
            Assert.AreEqual("1.5", new Variable(1.5, "a|b|0|1").ValueBlock);
        }
        finally
        {
            CultureInfo.CurrentCulture = original;
        }
    }

    /// <summary>
    /// 桁区切りとして読まない
    /// </summary>
    [TestMethod]
    public void CommaIsNotNumeric()
    {
        Assert.IsTrue(new Variable("3,14", "a|b|0|1").IsText());
        Assert.IsFalse(new Variable("3,14", "a|b|0|1").IsNumeric());
    }

    /// <summary>
    /// 単位などは CommentBlock に合わせて変わり、ファイルにも書かれる
    /// </summary>
    [TestMethod]
    public void CommentBlock_UpdatesTheParts()
    {
        var file = Parse(TestFile.Sample(Basic));
        var variable = file.Inputs.Variables[0];
        var changed = new List<string>();
        variable.PropertyChanged += (_, e) => changed.Add(e.PropertyName);

        variable.CommentBlock = " Water|K|0|400|Connected";

        Assert.AreEqual("Water", variable.Comment);
        Assert.AreEqual("K", variable.Unit);
        Assert.AreEqual("0", variable.Min);
        Assert.AreEqual("400", variable.Max);
        CollectionAssert.AreEquivalent(new[] { "CommentBlock", "Comment", "Unit", "Min", "Max" }, changed);
        Assert.AreEqual("K", Parse(Save(file)).Inputs.Variables[0].Unit);
    }

    [TestMethod]
    [DataRow(Basic, "|C|-Inf|+Inf|Connected", "", "INPUTS")]
    [DataRow(Basic, "7200.     ! Rated heating capacity|kJ/hr|0|+Inf", "7200.", "PARAMETERS")]
    [DataRow(Basic, "2         ! [Number of variables]\r\n7200.", "x         ! [Number of variables]\r\n7200.", "PARAMETERS")]
    [DataRow(Cycles, "3 1 2     !", "3 1       !", "PARAMETERS")]
    [DataRow(Cycles, "INPUTS\r\n1         !", "INPUTS\r\n9         !", "INPUTS")]
    [DataRow(Basic, "DERIVATIVES\r\n", "", "PARAMETERS")]
    [DataRow(Basic, "SPECIAL_CARDS\r\n0\r\n", "", "SPECIAL_CARDS")]
    [DataRow(Basic, "SPECIAL_CARDS\r\n0\r\n", "SPECIAL_CARDS\r\n", "SPECIAL_CARDS")]
    [DataRow(Basic, "201 2 Simple Heater ! [TypeNumber UnitNumber TypeName]", "", "header")]
    public void Parse_BrokenFile_IsReported(string sample, string from, string to, string expected)
    {
        var text = Replace(TestFile.Sample(sample), from, to);
        var ex = Assert.ThrowsExactly<InvalidDataException>(() => Parse(text));
        Assert.Contains(expected, ex.Message);
    }

    [TestMethod]
    [DataRow("")]
    [DataRow("\r\n\r\n")]
    [DataRow("INPUTS\r\n")]
    public void Parse_OtherFile_IsReported(string text)
    {
        Assert.ThrowsExactly<InvalidDataException>(() => Parse(text));
    }

    [TestMethod]
    public void Parse_CycleSeparatedBySpaces()
    {
        var file = Parse(Replace(TestFile.Sample(Cycles), "3 1 2     !", "3  1  2   !"));
        Assert.AreEqual(2, file.Parameters.Cycles[0].LastVar);
    }

    [TestMethod]
    public void Save_UnsupportedCharacter_IsReportedAndTheFileIsKept()
    {
        using var file = new TestFile { Text = TestFile.Sample(Basic) };
        var before = file.Text;
        var exchangeFile = Parser.Parse(file.Path);
        exchangeFile.Header.TypeName = "Heater \U0001F600";

        var ex = Assert.ThrowsExactly<InvalidDataException>(() => Writer.Save(exchangeFile, file.Path));

        Assert.Contains("\U0001F600", ex.Message);
        Assert.AreEqual(before, file.Text);
    }

    /// <summary>
    /// 読んだファイルは、ANSI として正しくないバイトがあっても必ず保存できる
    /// </summary>
    [TestMethod]
    public void Save_AnyByteThatWasRead_CanBeWritten()
    {
        var bytes = new List<byte>();
        for (int hi = 0x80; hi <= 0xFF; hi++)
        {
            bytes.Add((byte)hi);
            bytes.Add((byte)' ');
            for (int lo = 0x40; lo <= 0xFC; lo++) { if (lo == '|') continue; bytes.Add((byte)hi); bytes.Add((byte)lo); }
            bytes.Add((byte)' ');
        }
        bytes.RemoveAll(b => b == (byte)'!');
        using var file = new TestFile { Text = Replace(TestFile.Sample(Basic), "COMMENTS\r\n0\r\n", "COMMENTS\r\n1\r\n@@\r\n") };
        var all = File.ReadAllBytes(file.Path).ToList();
        var pos = all.IndexOf((byte)'@');
        all.RemoveRange(pos, 2);
        all.InsertRange(pos, bytes);
        File.WriteAllBytes(file.Path, all.ToArray());

        Writer.Save(Parser.Parse(file.Path), file.Path);
    }

    /// <summary>
    /// 値に改行があっても、1 つの項目は 1 行に書く
    /// </summary>
    [TestMethod]
    public void LineBreaksInValues_AreReplacedWithSpaces()
    {
        var file = Parse(TestFile.Sample(ExternalFiles));
        file.Header.TypeName = "Result\r\nLogger";
        file.SpecialCards.StringVariables[0].Value = "\"Room\r\nA\"";
        file.SpecialCards.StringVariables[1].CommentBlock = "Message\nat the end";
        file.ExternalFiles.StringVariables[0].Value = "C:\\a\rb.csv\r\n";
        file.Inputs.Variables[0].Text = "1\n";

        var saved = Parse(Save(file));

        Assert.AreEqual("Result Logger", saved.Header.TypeName);
        Assert.AreEqual(2, saved.SpecialCards.NumberOfStrings);
        Assert.AreEqual("\"Room A\"", saved.SpecialCards.StringVariables[0].Value);
        Assert.AreEqual("Message at the end", saved.SpecialCards.StringVariables[1].CommentBlock);
        Assert.AreEqual(2, saved.ExternalFiles.NumberOfStrings);
        Assert.AreEqual("C:\\a b.csv", saved.ExternalFiles.StringVariables[0].Value);
        Assert.AreEqual(1.0, saved.Inputs.Variables[0].Value);
    }
}
