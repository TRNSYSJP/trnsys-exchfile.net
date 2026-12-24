# trnsys-exchfile.net

[日本語](README.md) | English

A .NET library for reading and writing the **Exchange Files** that TRNSYS 18 Simulation Studio uses to communicate with plug-ins, with sample applications.

> This is not an official product of the TRNSYS developers. TRNSYS itself is not included.

## Contents

| Folder | Description |
|---|---|
| `Component` | Library for the Exchange Files of components (ComponentExchFile) |
| `ComponentViewer` | Sample plug-in for components (WPF) |
| `EquationExchFile` | Library for the Exchange Files of equations |
| `EquationViewer` | Sample plug-in for equations (WPF) |
| `Doc` | [Exchange File format](Doc/ExchangeFile.en.md) |
| `Samples` | Sample Exchange Files (fictional components) |
| `Tests` | Automated tests |

## Requirements

- Windows
- .NET 10 SDK
- TRNSYS 18 (to use the applications as plug-ins; tested with 18.06)

The libraries target `net10.0` and do not depend on a UI framework. You can also use them in applications published with Native AOT. The viewers use WPF, so they target `net10.0-windows`.

## Build

```
dotnet build ComponentViewer.slnx -c Release
dotnet build EquationViewer.slnx -c Release
```

To run the tests, use `dotnet test ComponentViewer.slnx` and `dotnet test EquationViewer.slnx`.

## Usage

Reference the project of the library you need from your application.

```xml
<ProjectReference Include="..\trnsys-exchfile.net\Component\ComponentExchFile.csproj" />
```

### Components

```csharp
using Qcd.TRNSYS.Studio.PlugIn.Component;

// Simulation Studio starts the plug-in with the file name of the Exchange File as an argument
var file = Parser.Parse(args[0]);

// Show the names and the values of the parameters
foreach (var p in file.Parameters.Variables)
{
    Console.WriteLine($"{p.Comment} = {p.Text} [{p.Unit}]");
}

// Change the first parameter and save the file
file.Parameters.Variables[0].Text = "3600";
Writer.Save(file, file.Filename);
```

### Equations

```csharp
using Qcd.TRNSYS.Studio.PlugIn.Equation;

var file = Parser.Parse(args[0]);

foreach (var v in file.Outputs.Variables)
{
    Console.WriteLine($"{v.Name} = {v.Equation}");
}

Writer.Save(file, file.Filename);
```

### Sample applications

```
ComponentViewer.exe <Exchange File>
EquationViewer.exe <Exchange File>
```

Both applications **overwrite the specified file** when you close the window. Use a copy when you try them with the files in `Samples`. As an example of changing a value, ComponentViewer changes the first input to 3.14 if it is a number.

## Character encoding and line breaks

Exchange Files are read and written in the ANSI code page of the system (for example, Shift-JIS on Japanese Windows), as Simulation Studio does.

Files are saved with CR+LF line breaks, the same as Simulation Studio. Files whose line breaks have been converted to LF can also be read.

If the text contains characters that cannot be represented in the ANSI code page, saving throws an `InvalidDataException`. The original file is left unchanged.

## Numbers

Numbers are always read and written with `.` as the decimal separator, regardless of the regional settings of Windows.

## Contributing

Bug reports and suggestions are welcome as issues and pull requests. If you have made a useful change, please send a pull request. Contributions are released under the MIT License, the same as this project.

## License

[MIT License](LICENSE). You are free to use, modify and distribute this software, including in commercial and closed-source applications, as long as you keep the copyright and license notice.

Copyright (c) 2018-2026 quattro corporate design Co., Ltd.

This project uses [CommunityToolkit.Mvvm](https://github.com/CommunityToolkit/dotnet) (MIT License).
