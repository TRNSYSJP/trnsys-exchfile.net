# Exchange File の書式

日本語 | [English](ExchangeFile.en.md)

TRNSYS 18 の Simulation Studio が、プラグインとの間で設定値をやり取りするための中間ファイル（Exchange File）の書式をまとめたメモです。

- 公式の仕様書ではありません。Simulation Studio が書き出したファイルと、読み戻したときの動作を調べた結果です。
- 「Studio の動作」と書いた内容は、TRNSYS 18.06 で確認しました。ほかのバージョンでは違うことがあります。
- 例に出てくるコンポーネント（Type201 ～ 203）は架空のものです。ファイル全体は [Samples](../Samples) にあります。

## 目次

1. [概要](#1-概要)
2. [コンポーネント](#2-コンポーネント)
3. [Equation](#3-equation)
4. [注意が必要な動作](#4-注意が必要な動作)

## 1. 概要

コンポーネントや Equation からプラグインを起動すると、次の順に処理されます。

```mermaid
sequenceDiagram
    participant S as Simulation Studio
    participant F as Exchange File
    participant P as プラグイン
    S->>F: 現在の設定値を書き出す
    S->>P: ファイル名を引数に渡して起動する
    P->>F: 読み込む
    P->>F: 変更した値を上書きする
    P-->>S: 終了する
    S->>F: 読み戻して設定に反映する
```

コンポーネント用と Equation 用では、書式が異なります。

### 共通の規則

- テキストファイルで、改行は CR+LF です。
- 文字コードは、システムの ANSI コードページです（日本語の Windows では Shift-JIS）。UTF-8 や UTF-16 で書くと、文字化けするか、読み込みエラーになります。
- `!` は、値と説明の区切りです。
- 先頭には、`!` で始まるコメントが 2 行あります。

## 2. コンポーネント

### 2.1 全体の構成

ヘッダーの後に、次のセクションがこの順に並びます。

| セクション | 内容 | 形式 |
|---|---|---|
| （ヘッダー） | Type 番号、ユニット番号、名前 | 2.2 |
| `INPUTS` | Input | 変数（2.3） |
| `PARAMETERS` | Parameter | 変数（2.3） |
| `DERIVATIVES` | Derivative | 変数（2.3） |
| `EXTERNAL_FILES` | 外部ファイルのパス | 文字列（2.4） |
| `SPECIAL_CARDS` | Special Cards の値 | 文字列（2.5） |
| `COMMENTS` | コンポーネントのコメント | 文字列（2.6） |
| `OUTPUTS` | Output | 変数（2.3） |

### 2.2 ヘッダー

```
201 2 Simple Heater ! [TypeNumber UnitNumber TypeName]
```

| 項目 | 例 | 内容 |
|---|---|---|
| TypeNumber | `201` | Type 番号 |
| UnitNumber | `2` | ユニット番号 |
| TypeName | `Simple Heater` | コンポーネントのタイトル。空白や `!` を含むことがある |

タイトルに `!` が含まれることがあるので、**最後の** `!` を区切りとして読みます。

### 2.3 変数のセクション（INPUTS、PARAMETERS、DERIVATIVES、OUTPUTS）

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

| 行 | 内容 |
|---|---|
| `[Number of cycles]` | 繰り返し（Cycle）の定義の数。次に、この数だけ Cycle の行が続く |
| `[CycleRepetition FirstVar LastVar]` | Cycle の定義 |
| `[Number of variables]` | 変数の総数（繰り返しを展開した後の数）。次に、この数だけ変数の行が続く |

#### 変数の行

`値 ! 名前|単位|最小値|最大値` の形です。`INPUTS` では、最後に接続状態が付きます。

```
15.0      ! Inlet water temperature|C|-Inf|+Inf|Connected
```

| 項目 | 例 | 内容 |
|---|---|---|
| 値 | `15.0` | 数値。文字列のこともある |
| 名前 | `Inlet water temperature` | 変数の名前 |
| 単位 | `C` | 単位。無次元は `-`、指定なしは `any` |
| 最小値、最大値 | `-Inf`、`+Inf` | 値の範囲。`-Inf` と `+Inf` は制限なし |
| 接続状態 | `Connected` | `Connected` または `NotConnected`（`INPUTS` だけ） |

#### Cycle

部屋の数やデータの点数のように、個数が変わる変数の組を表します。

| 項目 | 内容 |
|---|---|
| CycleRepetition | 繰り返しの回数 |
| FirstVar | 繰り返す範囲の最初の変数 |
| LastVar | 繰り返す範囲の最後の変数 |

FirstVar と LastVar は、コンポーネントの定義（Proforma）での変数の位置で、先頭が 0 です。

上の例の `3 1 2` は、位置 1 と 2 の変数の組を 3 回繰り返すという意味です。

| 定義での位置 | 変数 | ファイルに出る数 |
|---|---|---|
| 0 | Number of rooms | 1 |
| 1 | Volume of room | 3 |
| 2 | Heat loss coefficient of room | 3 |

合計が 7 個なので、`[Number of variables]` は 7 になります。

### 2.4 EXTERNAL_FILES

```
EXTERNAL_FILES
2
C:\Projects\Sample\schedule.csv ! Which file contains the schedule?
C:\Projects\Sample\***.log ! Which file should the results be written to?
```

セクション名の次の行は、外部ファイルの数です。その後に `パス ! 説明` の行が続きます。

- パスには `***` というワイルドカードを使えます。
- フォルダー付きのパスに `***` が含まれていると、TRNSYS の実行時にエラーになります。このライブラリは、保存のときに `***` より前を書きません（上の例では `***.log` になります）。
- ファイル名に `!` が含まれることがあるので、前に空白がある最初の `!` を区切りとして読みます。

### 2.5 SPECIAL_CARDS

```
SPECIAL_CARDS
2
"Room A"  !Title of the record (enclose in double quotes)
"Finished!"!Message at the end (enclose in double quotes)
```

セクション名の次の行は、カードの数です。その後に `値!説明` の行が続きます。グラフの軸のラベルなどに使われます。

二重引用符の中の `!` は、値の一部として読みます。

### 2.6 COMMENTS

```
COMMENTS
3
Records one value at every time step.

Note! This text is free, so "!" and blank lines are kept.
```

セクション名の次の行は、コメントの行数です。その後のコメントは自由な文章なので、`!` で分けず、行全体を値として読みます。

Studio が書くファイルには、次の特徴があります。

- 行数が、実際より 1 少なく書かれます（1 行なら 0）。そのまま返すと、読み戻すときに最後の行が消えます。
- コメントが複数行のとき、コメントの中の改行が CR+CR+LF になります。

このライブラリは、保存のときに実際の行数と CR+LF で書くので、すべての行が残ります。

## 3. Equation

### 3.1 全体の構成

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

ヘッダーは、ユニット番号と Equation のタイトルです。Type 番号はありません。`INPUTS` と `OUTPUTS` の次の行は、変数の数です。

### 3.2 INPUTS

`|変数名!接続状態` の形です。

### 3.3 OUTPUTS

`式!コメント|変数名!接続状態` の形です。コメントがないときは、`式|変数名!接続状態` になります。

コメントに `!` や `|` が含まれることがあるので、次のように読みます。

1. **最後の** `|` で、式の側と変数名の側に分ける
2. 式の側を、**最初の** `!` で式とコメントに分ける

## 4. 注意が必要な動作

### 4.1 Studio が読み戻すときに消える文字

次の文字は、プラグインがファイルを正しく書いても、Studio が読み戻すときに消えます。ライブラリでは対処できません。

| 場所 | 消える部分 |
|---|---|
| Equation のタイトル | 最初の `!` から後ろ |
| Equation の式のコメント | `\|` から後ろ |
| `EXTERNAL_FILES` のパス | 最初の `!` から後ろ |
| `SPECIAL_CARDS` の値 | 最初の `!` から後ろ |

### 4.2 このライブラリの制限

- 前に空白がある `!` を含むパスと、`!` で始まるパスは、区切りと見分けられないので使えません。
- コメント（`COMMENTS`）の末尾の空行は、セクションの間の空行と見分けられないので残りません。
- `COMMENTS` 以外の値に改行を入れて保存すると、改行は空白に変わります（1 つの項目は 1 行に書く必要があるため）。
