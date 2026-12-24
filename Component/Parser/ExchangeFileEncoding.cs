using System.Text;

namespace Qcd.TRNSYS.Studio.PlugIn.Component
{
    /// <summary>
    /// Exchange File の文字コード
    /// </summary>
    /// <remarks>
    /// Simulation Studio は ANSI しか想定しておらず、Exchange File をシステムの ANSI コードページ（日本語の Windows では Shift-JIS）で読み書きする。
    /// .NET Framework の Encoding.Default は ANSI コードページだったが、.NET（Core）の Encoding.Default は常に UTF-8 なので使わない（日本語が化ける）。
    /// UTF-8 には変えないこと。日本語を含む Equation の Exchange File を、文字コードを変えて Simulation Studio（TRNSYS 18.06）へ返した結果は、次のとおり。
    /// ・UTF-8（BOM なし）: 日本語が化ける
    /// ・UTF-8（BOM 付き）: エラー（Problem reading equation value）になり、読み込めない
    /// ・UTF-16（BOM 付き）: エラー（Problem reading unit number）になり、読み込めない
    /// </remarks>
    internal static class ExchangeFileEncoding
    {
        /// <summary>
        /// システムの ANSI コードページ（Shift-JIS などに固定せず、Simulation Studio と同じく Windows の設定に従う）
        /// </summary>
        public static Encoding Ansi { get; } = GetAnsiEncoding();

        private static Encoding GetAnsiEncoding()
        {
            // .NET で Shift-JIS などのコードページを使うには、プロバイダーの登録が必要（何度登録してもよい）
            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);

            // 0: システムの ANSI コードページ
            return Encoding.GetEncoding(0);
        }
    }
}
