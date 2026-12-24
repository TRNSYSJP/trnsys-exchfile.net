using System.Text;

namespace ExchFile.Tests;

/// <summary>
/// テスト用の一時ファイル
/// </summary>
internal sealed class TestFile : IDisposable
{
    public TestFile()
    {
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
    }

    /// <summary>
    /// システムの ANSI コードページ
    /// </summary>
    public static Encoding Ansi => Encoding.GetEncoding(0);

    public string Path { get; } = System.IO.Path.GetTempFileName();

    /// <summary>
    /// ファイルの内容
    /// </summary>
    public string Text
    {
        get => Ansi.GetString(File.ReadAllBytes(this.Path));
        set => File.WriteAllBytes(this.Path, Ansi.GetBytes(value));
    }

    public string[] Lines => this.Text.Split("\r\n");

    /// <summary>
    /// サンプルの内容
    /// </summary>
    public static string Sample(string name) => File.ReadAllText(System.IO.Path.Combine(AppContext.BaseDirectory, "Samples", name));

    /// <summary>
    /// システムの ANSI コードページで表せない文字を使うテストを飛ばす（日本語以外の Windows で実行する場合）
    /// </summary>
    public static void RequireAnsi(string text)
    {
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
        if (Ansi.GetString(Ansi.GetBytes(text)) != text) Assert.Inconclusive($"The ANSI code page of this system ({Ansi.CodePage}) can not represent the text.");
    }

    public void Dispose() => File.Delete(this.Path);
}
