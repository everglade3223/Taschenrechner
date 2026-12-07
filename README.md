# Taschenrechner

Ein in C# entwickelter Taschenrechner, der im Laufe des Projekts schrittweise über mehrere Versionen erweitert wurde.

Das Projekt umfasst zwei Konsolenversionen, eine WPF-Oberfläche und eine gemeinsame Klassenbibliothek für die Berechnungslogik.

## Versionen

### V1

Die erste Version ist ein klassischer Konsolentaschenrechner. Die gewünschte Rechenoperation wird über ein Menü ausgewählt.

Unterstützt werden:

- Addition, Subtraktion, Multiplikation und Division
- Potenzen
- Quadratwurzeln
- Fakultäten
- Historie
- Selbstdiagnose

V1 befindet sich unter:

```text
legacy/TaschenrechnerV1
```

### V2

V2 erweitert den Taschenrechner um die Verarbeitung vollständiger Rechenterme.

Unterstützt werden:

- Punkt-vor-Strich
- Klammern und verschachtelte Klammern
- negative Zahlen und Dezimalzahlen
- Potenzen mit `^`
- Quadratwurzeln mit `√`
- Fakultäten mit `!`
- Validierung fehlerhafter Terme
- Historie
- menügesteuerte Selbstdiagnose

Beispiele:

```text
2+3*4        = 14
5*(2+(3*4))  = 70
2*-3         = -6
2^3^2        = 512
√16          = 4
5!           = 120
```

V2 befindet sich unter:

```text
src/TaschenrechnerV2
```

### V3

V3 stellt den Taschenrechner über eine grafische WPF-Oberfläche bereit und verwendet wie V2 die gemeinsame TaschenrechnerBibliothek.

Zusätzlich bietet V3:

- Eingabe über Buttons oder Tastatur
- Berechnung mit `=` oder Enter
- Löschen und Zurücksetzen der Eingabe
- Fehleranzeige über Dialogfenster
- Einlesen von Rechentermen aus `.txt`-Dateien
- Anzeige der Dateiergebnisse in einem DataGrid
- Export der Ergebnisse als `.txt`-Datei

V3 befindet sich unter:

```text
src/TaschenrechnerV3GUI
```

## TaschenrechnerBibliothek

Die gemeinsame Berechnungslogik befindet sich unter:

```text
src/TaschenrechnerBibliothek
```

Die Bibliothek enthält zwei zentrale Klassen:

- `TaschenrechnerBerechnungen` für die einzelnen mathematischen Operationen
- `TermBearbeitung` für die Verarbeitung vollständiger Rechenterme

Ein Term kann beispielsweise so berechnet werden:

```csharp
TermBearbeitung rechner = new();

double ergebnis = rechner.Berechnen("5*(2+3)");
```

Ergebnis:

```text
25
```

## Rechenreihenfolge

Die aktuelle Implementierung verarbeitet vollständige Rechenterme vereinfacht in folgender Reihenfolge:

```text
Klammern
↓
Fakultät
↓
Quadratwurzel
↓
Potenz
↓
Multiplikation / Division
↓
Addition / Subtraktion
```

Potenzketten werden von rechts nach links ausgewertet.

Beispiel:

```text
2^3^2 = 2^(3^2)= 512
```

## Dateiimport

V3 kann mehrere Rechenterme zeilenweise aus einer Textdatei einlesen und berechnen.

Eine Beispieldatei befindet sich unter:

```text
samples/rechnungen.txt
```

Die Ergebnisse können anschließend wieder als `.txt`-Datei gespeichert werden.

## Projektstruktur

```text
Taschenrechner/
├──Taschenrechner.slnx
├── src/
│  ├── TaschenrechnerBibliothek/
│  ├── TaschenrechnerV2/
│  └── TaschenrechnerV3GUI/
├── legacy/
│   └──TaschenrechnerV1/
├── samples/
│   └── rechnungen.txt
├── .gitignore
├── .gitattributes
└── README.md
```

## Technologien

- C#
- .NET
- WPF
- XAML
- Visual Studio
- Git / GitHub

## Build

Die Projektmappe kann über Visual Studio geöffnet und vollständig gebaut werden:

```text
Taschenrechner.slnx
```

Alternativ über die .NET CLI:

```powershell
dotnet build Taschenrechner.slnx
```

Generierte Build- und Laufzeitdateien wie `.vs`, `bin`, `obj`, Historien und Selbstdiagnose-Ausgaben werden nicht versioniert.
```