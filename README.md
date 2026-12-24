# trnsys-exchfile.net

日本語 | [English](README.en.md)

TRNSYS 18 の Simulation Studio がプラグインとの間でやり取りする **Exchange File** を読み書きする .NET のライブラリと、そのサンプルアプリです。

*A .NET library for reading and writing the Exchange Files that TRNSYS 18 Simulation Studio uses to communicate with plug-ins, with sample viewers. See [README.en.md](README.en.md) for the English documentation.*

> このプロジェクトは、TRNSYS の開発元による公式の製品ではありません。TRNSYS は含まれていません。
>
> *This is not an official product of the TRNSYS developers. TRNSYS itself is not included.*

## 構成

| フォルダー | 内容 |
|---|---|
| `Component` | コンポーネント用の Exchange File のライブラリ（ComponentExchFile） |
| `ComponentViewer` | コンポーネント用のプラグインのサンプル（WPF） |
| `EquationExchFile` | Equation 用の Exchange File のライブラリ |
| `EquationViewer` | Equation 用のプラグインのサンプル（WPF） |
| `Doc` | [Exchange File の書式](Doc/ExchangeFile.md) |
| `Samples` | Exchange File の例（架空のコンポーネント） |
| `Tests` | 自動テスト |

## 必要なもの

- Windows
- .NET 10 SDK
- TRNSYS 18（プラグインとして使う場合。18.06 で動作を確認）

ライブラリは `net10.0` で、UI に依存しません。Native AOT で発行するアプリからも使えます。ビューワーは WPF を使うので `net10.0-windows` です。

## ビルド

```
dotnet build ComponentViewer.slnx -c Release
dotnet build EquationViewer.slnx -c Release
```

テストは、`dotnet test ComponentViewer.slnx` と `dotnet test EquationViewer.slnx` で実行します。

## 使い方

使うライブラリのプロジェクトを、アプリから参照します。

```xml
<ProjectReference Include="..\trnsys-exchfile.net\Component\ComponentExchFile.csproj" />
```

### コンポーネント

```csharp
using Qcd.TRNSYS.Studio.PlugIn.Component;

// Simulation Studio は、Exchange File のファイル名を引数に渡してプラグインを起動する
var file = Parser.Parse(args[0]);

// Parameter の名前と値を表示する
foreach (var p in file.Parameters.Variables)
{
    Console.WriteLine($"{p.Comment} = {p.Text} [{p.Unit}]");
}

// 最初の Parameter を変更して保存する
file.Parameters.Variables[0].Text = "3600";
Writer.Save(file, file.Filename);
```

### Equation

```csharp
using Qcd.TRNSYS.Studio.PlugIn.Equation;

var file = Parser.Parse(args[0]);

foreach (var v in file.Outputs.Variables)
{
    Console.WriteLine($"{v.Name} = {v.Equation}");
}

Writer.Save(file, file.Filename);
```

### サンプルアプリ

```
ComponentViewer.exe <Exchange File>
EquationViewer.exe <Exchange File>
```

どちらも、ウィンドウを閉じるときに、**指定したファイルを上書きします**。`Samples` のファイルを試すときは、コピーを使ってください。ComponentViewer は、値の変更の例として、最初の Input が数値なら 3.14 に変えます。

## 文字コードと改行

Exchange File は、Simulation Studio に合わせて、システムの ANSI コードページ（日本語の Windows では Shift-JIS）で読み書きします。

保存するときの改行は、Simulation Studio と同じ CR+LF です。改行が LF に変換されたファイルも読めます。

ANSI コードページで表せない文字があると、保存のときに `InvalidDataException` になります。このとき、元のファイルは変わりません。

## 数値

数値は、Windows の地域設定に関係なく、小数点を `.` として読み書きします。

## 改良の提案

不具合の報告や改良の提案は、Issue と Pull Request で歓迎します。改変して便利になった点があれば、ぜひ Pull Request で送ってください。送っていただいた変更は、このプロジェクトと同じ MIT License で公開します。

*Bug reports and pull requests are welcome. Contributions are accepted under the MIT License.*

## ライセンス

[MIT License](LICENSE) です。著作権とライセンスの文を残せば、商用や非公開のアプリを含めて、自由に使用、改変、配布できます。

Copyright (c) 2018-2026 quattro corporate design Co., Ltd.

このプロジェクトは、[CommunityToolkit.Mvvm](https://github.com/CommunityToolkit/dotnet)（MIT License）を使っています。
