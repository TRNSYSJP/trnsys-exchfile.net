# Exchange File Format

[日本語](ExchangeFile.md) | English

These notes describe the format of the Exchange File, the intermediate file that TRNSYS 18 Simulation Studio uses to exchange settings with plug-ins.

- This is not an official specification. It is based on files written by Simulation Studio and on how Simulation Studio reads them back.
- The behavior of Simulation Studio (“Studio” below) was checked with TRNSYS 18.06. Other versions may behave differently.
- The components in the examples (Type201 to Type203) are fictional. The complete files are in [Samples](../Samples).

## Contents

1. [Overview](#1-overview)
2. [Components](#2-components)
3. [Equations](#3-equations)
4. [Behavior to watch out for](#4-behavior-to-watch-out-for)

## 1. Overview

When you start a plug-in from a component or an equation, the following steps take place.

```mermaid
sequenceDiagram
    participant S as Simulation Studio
    participant F as Exchange File
    participant P as Plug-in
    S->>F: Write the current settings
    S->>P: Start with the file name as an argument
    P->>F: Read
    P->>F: Overwrite with the changed values
    P-->>S: Exit
    S->>F: Read back and update the settings
```

The formats for components and for equations are different.

### Common rules

- The file is a text file with CR+LF line breaks.
- The character encoding is the ANSI code page of the system (for example, Shift-JIS on Japanese Windows). If you write the file in UTF-8 or UTF-16, the text is garbled or Studio reports a read error.
- `!` separates a value from its description.
- The file begins with two comment lines that start with `!`.

## 2. Components

### 2.1 Overall structure

The header is followed by these sections, in this order.

| Section | Contents | Format |
|---|---|---|
| (header) | Type number, unit number and name | 2.2 |
| `INPUTS` | Inputs | Variables (2.3) |
| `PARAMETERS` | Parameters | Variables (2.3) |
| `DERIVATIVES` | Derivatives | Variables (2.3) |
| `EXTERNAL_FILES` | Paths of the external files | Text (2.4) |
| `SPECIAL_CARDS` | Values of the special cards | Text (2.5) |
| `COMMENTS` | Comment of the component | Text (2.6) |
| `OUTPUTS` | Outputs | Variables (2.3) |

### 2.2 Header

```
201 2 Simple Heater ! [TypeNumber UnitNumber TypeName]
```

| Item | Example | Description |
|---|---|---|
| TypeNumber | `201` | Type number |
| UnitNumber | `2` | Unit number |
| TypeName | `Simple Heater` | Title of the component. It may contain spaces and `!` |

Because the title may contain `!`, treat the **last** `!` as the separator.

### 2.3 Variable sections (INPUTS, PARAMETERS, DERIVATIVES and OUTPUTS)

```
PARAMETERS
1         ! [Number of cycles]
3 1 2     ! [CycleRepetition FirstVar LastVar]
7         ! [Number of variables]
3         ! Number of rooms|-|1|10
30.       ! Volume of room-1|m^3|0|+Inf
200.      ! Heat loss coefficient of room-1|kJ/hr.K|0|+Inf
45.       ! Volume of room-2|m^3|0|+Inf
260.      ! Heat loss coefficient of room-2|kJ/hr.K|0|+Inf
60.       ! Volume of room-3|m^3|0|+Inf
310.      ! Heat loss coefficient of room-3|kJ/hr.K|0|+Inf
```

| Line | Description |
|---|---|
| `[Number of cycles]` | Number of cycle definitions. It is followed by that number of cycle lines |
| `[CycleRepetition FirstVar LastVar]` | Cycle definition |
| `[Number of variables]` | Total number of variables, after the cycles are expanded. It is followed by that number of variable lines |

#### Variable lines

Each line has the form `value ! name|unit|minimum|maximum`. In `INPUTS`, the connection status is added at the end.

```
15.0      ! Inlet water temperature|C|-Inf|+Inf|Connected
```

| Item | Example | Description |
|---|---|---|
| Value | `15.0` | A number. It can also be text |
| Name | `Inlet water temperature` | Name of the variable |
| Unit | `C` | Unit. `-` means dimensionless, and `any` means not specified |
| Minimum, maximum | `-Inf`, `+Inf` | Range of the value. `-Inf` and `+Inf` mean no limit |
| Connection status | `Connected` | `Connected` or `NotConnected` (`INPUTS` only) |

#### Cycles

A cycle represents a group of variables whose number can change, such as the number of rooms or data points.

| Item | Description |
|---|---|
| CycleRepetition | Number of repetitions |
| FirstVar | First variable of the repeated range |
| LastVar | Last variable of the repeated range |

FirstVar and LastVar are the positions of the variables in the component definition (Proforma), starting from 0.

In the example above, `3 1 2` means that the group of variables at positions 1 and 2 is repeated 3 times.

| Position in the definition | Variable | Number in the file |
|---|---|---|
| 0 | Number of rooms | 1 |
| 1 | Volume of room | 3 |
| 2 | Heat loss coefficient of room | 3 |

The total is 7, so `[Number of variables]` is 7.

### 2.4 EXTERNAL_FILES

```
EXTERNAL_FILES
2
C:\Projects\Sample\schedule.csv ! Which file contains the schedule?
C:\Projects\Sample\***.log ! Which file should the results be written to?
```

The line after the section name is the number of external files. It is followed by lines of the form `path ! description`.

- You can use the wildcard `***` in a path.
- If a path that includes a folder contains `***`, TRNSYS fails with an error at run time. When saving, this library does not write the part before `***` (in the example above, the path becomes `***.log`).
- Because a file name may contain `!`, treat the first `!` that is preceded by a space as the separator.

### 2.5 SPECIAL_CARDS

```
SPECIAL_CARDS
2
"Room A"  !Title of the record (enclose in double quotes)
"Finished!"!Message at the end (enclose in double quotes)
```

The line after the section name is the number of cards. It is followed by lines of the form `value!description`. Special cards are used for items such as the axis labels of a graph.

Treat a `!` inside double quotes as part of the value.

### 2.6 COMMENTS

```
COMMENTS
3
Records one value at every time step.

Note! This text is free, so "!" and blank lines are kept.
```

The line after the section name is the number of comment lines. The comment that follows is free text, so read each line as a whole without splitting it at `!`.

The files written by Studio have the following characteristics.

- The number of lines is one less than the actual number (0 for a one-line comment). If you return the file as it is, the last line disappears when Studio reads it back.
- When the comment has more than one line, the line breaks inside the comment are CR+CR+LF.

This library saves the actual number of lines and uses CR+LF, so all of the lines are kept.

## 3. Equations

### 3.1 Overall structure

```
! Sample Exchange File (equation) for trnsys-exchfile.net
! The names and the equations are examples.

7 Heating Schedule! [UnitNumber TypeName]

INPUTS
2
|Tout!Connected
|Troom!NotConnected

OUTPUTS
3
mod(TIME,24)!Hour of the day|HOD!NotConnected
and(ge(HOD,7),lt(HOD,22))|DAYTIME!NotConnected
and(DAYTIME,lt(Troom,20))!On if the room is cold in the daytime|HEATER!Connected
```

The header contains the unit number and the title of the equation. There is no Type number. The line after `INPUTS` and `OUTPUTS` is the number of variables.

### 3.2 INPUTS

Each line has the form `|variable name!connection status`.

### 3.3 OUTPUTS

Each line has the form `equation!comment|variable name!connection status`. Without a comment, the form is `equation|variable name!connection status`.

Because the comment may contain `!` and `|`, read the line as follows.

1. Split the line at the **last** `|` into the equation part and the variable name part
2. Split the equation part at the **first** `!` into the equation and the comment

## 4. Behavior to watch out for

### 4.1 Text lost when Studio reads the file back

The following text is lost when Studio reads the file back, even if the plug-in writes the file correctly. The library cannot prevent this.

| Location | Lost part |
|---|---|
| Title of an equation | Everything from the first `!` |
| Comment of an equation | Everything from `\|` |
| Paths in `EXTERNAL_FILES` | Everything from the first `!` |
| Values in `SPECIAL_CARDS` | Everything from the first `!` |

### 4.2 Limitations of this library

- Paths that contain a `!` preceded by a space, and paths that start with `!`, are not supported because the `!` cannot be distinguished from the separator.
- Blank lines at the end of a comment (`COMMENTS`) are not kept because they cannot be distinguished from the blank line between sections.
- Line breaks in values other than `COMMENTS` are replaced with spaces when the file is saved, because each item must be written on one line.
