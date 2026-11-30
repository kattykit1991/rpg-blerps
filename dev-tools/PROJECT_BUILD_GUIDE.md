# 🗺️ PROJECT BUILD GUIDE

<!-- KAT · DEV TOOLS | Vorlagen-Release: v1.0.0 | 2026-11-03 -->

> Meine Bauanleitung vom aktuellen Ziel zum funktionierenden DING™.
> Nicht in Stein gemeißelt: Wenn sich beim Bauen ein besserer Weg zeigt, darf der Bauplan mitwachsen.

---

## 🧭 BUILD ROUTE

<!--
Hier kommen die großen Etappen des Projekts als Schnellübersicht hin.
Die Links springen in der Markdown-Preview direkt zur jeweiligen Stage.

Tipp: Die automatisch erzeugten Markdown-Anker einmal in der verwendeten Preview testen,
besonders bei Emojis, Sonderzeichen oder ungewöhnlichen Überschriften.
-->

- [STAGE 01 · Projektgrundlage](#stage-01--projektgrundlage)
- [STAGE 02 · Hauptmenü](#stage-02--hauptmenü)
- [STAGE 03 · Charaktererstellung](#stage-03--charaktererstellung)
- [STAGE 04 · AHK Adventurer Ledger](#stage-04--ahk-adventurer-ledger)
- [STAGE 05 · Terminaloberfläche](#stage-05--terminaloberfläche)
- [STAGE 06 · Spielwelt und Bewegung](#stage-06--spielwelt-und-bewegung)
- [STAGE 07 · Inventar und Ausrüstung](#stage-07--inventar-und-ausrüstung)
- [STAGE 08 · PLÖPP](#stage-08--plöpp)
- [STAGE 09 · Handel](#stage-09--handel)
- [STAGE 10 · Dialoge und Quests](#stage-10--dialoge-und-quests)
- [STAGE 11 · Kampf](#stage-11--kampf)
- [STAGE 12 · Speichern und Laden](#stage-12--speichern-und-laden)
- [STAGE 13 · Der Frost in Ader 4-B](#stage-13--der-frost-in-ader-4-b)
- [STAGE 14 · Feinschliff](#stage-14--feinschliff)

Die Route beschreibt den schrittweisen Aufbau von RPG Blerps nach dem Clean Restart vom 30.11.2026.

Die Spielmechaniken werden selbst entwickelt und verstanden. Die gesicherten früheren Implementierungen und Prototypen dürfen als Referenz verwendet werden.

Prototype 002 – Eklésia Visual Lab ist die bestätigte visuelle Zielreferenz.

Die Anforderungen stehen in [PROJECT_REQUIREMENTS.md](PROJECT_REQUIREMENTS.md).

Die private Learning Library enthält die technischen Anforderungen der eingebundenen WBS-Aufgaben. Vor ihrer Umsetzung werden die jeweiligen Originalanforderungen geprüft.

SOLO-02 – Budget Tracker besitzt aufgrund des aktuellen WBS-Wochenprojekts besondere Priorität.

Die Stages sind Entwicklungsetappen, keine verpflichtenden Tages- oder Wochenziele.

---

# STAGE 01 · Projektgrundlage

## 🎯 ZIEL

Eine minimale, verständliche und funktionierende C#-Projektgrundlage, von der aus RPG Blerps selbstständig entwickelt werden kann.

## 🔨 BAUEN

### 1 · Alten Entwicklungsstand sichern

- [x] Vollständiges lokales Backup erstellen.
- [x] Backup mit dem ursprünglichen Projekt vergleichen.
- [x] Bisherige C#-Implementierungen separat als Referenz sichern.
- [x] Beide technischen Prototypen erhalten.
- [x] Private Learning Library erhalten.

### 2 · Minimale Projektgrundlage herstellen

- [x] Bestehendes Git-Repository behalten.
- [x] .NET-10-Projektdatei behalten.
- [x] Nicht mehr benötigten Anwendungscode aus dem aktiven Projekt auslagern.
- [x] Neue minimale Program.cs erstellen.
- [x] Projekt erfolgreich kompilieren.
- [x] Programm erfolgreich starten.

#### 🧱 DAFÜR BRAUCHST DU

```bash
dotnet build
dotnet run
```

`dotnet build` überprüft, ob der Code kompiliert werden kann.

`dotnet run` startet das Programm.

### 3 · Git-Grundlage sichern

- [x] Private Learning Library auf Git-Tracking überprüfen.
- [x] Minimalen Neustart committen.
- [x] Neustart auf den bestehenden Feature-Branch pushen.
- [ ] Überprüfen, ob main geschützt ist.
- [ ] Clean-Restart-Branch per Pull Request in main übernehmen.
- [ ] Zukünftige Entwicklung über Feature-Branches durchführen.

#### 🧱 DAFÜR BRAUCHST DU

```bash
git status
git diff
git log --oneline
```

Diese Befehle helfen dabei, Änderungen und den aktuellen Entwicklungsstand zu überprüfen.

```bash
git switch -c feature/example
```

Erstellt einen neuen Branch und wechselt direkt zu diesem.

Neue Features beginnen auf Grundlage des aktuellen, stabilen Entwicklungsstands.

### 4 · Dev Tools vorbereiten

- [x] AGENTS.md auf die Master-Vorlage zurückführen.
- [x] PROJECT_START.md anpassen.
- [x] PROJECT_REQUIREMENTS.md ausfüllen.
- [ ] PROJECT_BUILD_GUIDE.md übernehmen.
- [ ] PROJECT_TESTING.md vorbereiten.
- [ ] PROJECT_STATE.md aktualisieren.
- [ ] README.md an den Neustart anpassen.

## ✅ FERTIG, WENN

- [x] Der vorherige Entwicklungsstand sicher erhalten ist.
- [x] Das neue Projekt ohne Kompilierungsfehler startet.
- [x] Die minimale Anwendung auf GitHub gesichert ist.
- [ ] Die Dev Tools den tatsächlichen Neustart beschreiben.
- [ ] Ein geschützter stabiler main-Branch als Grundlage für weitere Features vorhanden ist.

---

# STAGE 02 · Hauptmenü

## 🎯 ZIEL

Ein hübscher, interaktiver Einstieg in RPG Blerps, der vollständig über die Tastatur bedient werden kann.

Bezug: UI001, UI002, UI005.

## 🔨 BAUEN

### 1 · Titelbildschirm gestalten

- [ ] Titel des Spiels anzeigen.
- [ ] Einen passenden Untertitel anzeigen.
- [ ] Einen einfachen Rahmen aus Textzeichen gestalten.
- [ ] Erste passende Konsolenfarben ausprobieren.
- [ ] Titelanzeige in eine eigene Methode auslagern, wenn es übersichtlicher wird.

#### 🧱 DAFÜR BRAUCHST DU

```csharp
Console.ForegroundColor = ConsoleColor.Cyan;
Console.WriteLine("Example");
Console.ResetColor();
```

`Console.ForegroundColor` verändert die Textfarbe.

`Console.ResetColor()` stellt die ursprünglichen Konsolenfarben wieder her.

```csharp
string border = new string('-', 30);
Console.WriteLine(border);
```

Ein Zeichen kann mehrfach wiederholt werden, um horizontale Linien zu erzeugen.

### 2 · Menüoptionen vorbereiten

- [ ] Festlegen, welche Optionen das Hauptmenü enthält.
- [ ] Einen Einstieg für ein neues Abenteuer vorsehen.
- [ ] Einen späteren Einstieg zum Laden eines Spielstands vorsehen.
- [ ] Eine Möglichkeit zum Beenden des Spiels vorsehen.
- [ ] Die Menüoptionen in einer geeigneten Collection speichern.
- [ ] Die Optionen im Terminal ausgeben.

Noch nicht implementierte Optionen dürfen sichtbar als nicht verfügbar gekennzeichnet werden.

#### 🧱 DAFÜR BRAUCHST DU

```csharp
string[] colors = { "Red", "Green", "Blue" };

foreach (string color in colors)
{
    Console.WriteLine(color);
}
```

Ein Array speichert mehrere Werte desselben Datentyps.

Mit `foreach` werden die enthaltenen Werte nacheinander verarbeitet.

### 3 · Menüauswahl über die Tastatur ermöglichen

- [ ] Eine aktuell ausgewählte Menüoption verwalten.
- [ ] Die ausgewählte Option sichtbar hervorheben.
- [ ] Mit den Pfeiltasten durch die Optionen navigieren.
- [ ] Eine Auswahl mit Enter bestätigen.
- [ ] Verhindern, dass die Auswahl außerhalb der vorhandenen Optionen landet.

#### 🧱 DAFÜR BRAUCHST DU

```csharp
ConsoleKey key = Console.ReadKey(true).Key;

if (key == ConsoleKey.UpArrow)
{
    Console.WriteLine("Up");
}
```

`Console.ReadKey(true)` liest eine gedrückte Taste ein, ohne sie im Terminal auszugeben.

```csharp
int index = 0;
index++;

if (index >= 5)
{
    index = 0;
}
```

Ein Index kann verwendet werden, um eine aktuelle Position innerhalb einer Collection zu verwalten.

### 4 · Menüaktionen verbinden

- [ ] Auf die bestätigte Auswahl reagieren.
- [ ] Einen vorläufigen Einstieg für ein neues Abenteuer ermöglichen.
- [ ] Nicht verfügbare Funktionen sinnvoll behandeln.
- [ ] Das Programm über die Menüoption zum Beenden verlassen.

#### 🧱 DAFÜR BRAUCHST DU

```csharp
switch (selection)
{
    case 0:
        Console.WriteLine("First action");
        break;

    case 1:
        Console.WriteLine("Second action");
        break;
}
```

Ein `switch` kann unterschiedliche Aktionen abhängig von einem Wert ausführen.

### 5 · Menü wiederholt anzeigen

- [ ] Das Hauptmenü so lange verfügbar halten, bis das Spiel beendet wird oder in eine andere Ansicht wechselt.
- [ ] Die Anzeige nach einer Navigation aktualisieren.
- [ ] Unbekannte Tasteneingaben sinnvoll ignorieren.

#### 🧱 DAFÜR BRAUCHST DU

```csharp
bool running = true;

while (running)
{
    ConsoleKey key = Console.ReadKey(true).Key;

    if (key == ConsoleKey.Escape)
    {
        running = false;
    }
}
```

Eine `while`-Schleife wiederholt einen Ablauf, solange ihre Bedingung erfüllt ist.

```csharp
Console.Clear();
```

Entfernt die bisherige Konsolenausgabe.

Für die erste Menüversion ist das ausreichend. Eine flackerfreie Aktualisierung kann später über die Rendering-Technik verbessert werden.

## ✅ FERTIG, WENN

- [ ] Beim Programmstart erscheint ein gestaltetes Hauptmenü.
- [ ] Die Auswahl lässt sich mit der Tastatur bewegen.
- [ ] Die aktuelle Auswahl ist eindeutig sichtbar.
- [ ] Enter löst die ausgewählte Aktion aus.
- [ ] Nicht implementierte Optionen verursachen keinen Absturz.
- [ ] Das Spiel kann regulär beendet werden.
- [ ] Ich verstehe den selbst geschriebenen Menücode.

---

# STAGE 03 · Charaktererstellung

## 🎯 ZIEL

Der Spieler kann einen Veari erstellen, einen Namen vergeben und einen der drei Abenteuerpfade auswählen.

Bezug: CHAR001–CHAR005.

## 🔨 BAUEN

### 1 · Charakterdaten modellieren

- [ ] Festlegen, welche grundlegenden Charakterdaten benötigt werden.
- [ ] Eine Klasse für den Spielercharakter erstellen.
- [ ] Name, Lebenspunkte, Level und Erfahrungspunkte abbilden.
- [ ] Zwischen aktuellen und maximalen Lebenspunkten unterscheiden.
- [ ] Den Spielercharakter als Veari behandeln.

#### 🧱 DAFÜR BRAUCHST DU

```csharp
public class Example
{
    public string Name { get; set; } = "";
    public int Value { get; set; }
}
```

Eine Klasse beschreibt die Daten und das mögliche Verhalten eines Objekts.

```csharp
Example example = new Example();
example.Name = "Sample";
```

Mit `new` wird eine konkrete Instanz der Klasse erstellt.

### 2 · Abenteuerpfade definieren

- [ ] Die drei Abenteuerpfade aus dem ursprünglichen Abenteuer übernehmen.
- [ ] Aegis-Ritter abbilden.
- [ ] Aether-Evokator abbilden.
- [ ] Chronik-Schatten abbilden.
- [ ] Die ursprünglichen Charakterwerte und Pfadeigenschaften als Referenz prüfen.

#### 🧱 DAFÜR BRAUCHST DU

```csharp
public enum Direction
{
    North,
    South,
    East,
    West
}
```

Ein Enum beschreibt eine feste Auswahl erlaubter Werte.

### 3 · Charakter erstellen

- [ ] Vom Hauptmenü zur Charaktererstellung wechseln.
- [ ] Einen Charakternamen einlesen.
- [ ] Leere oder ungültige Namen verhindern.
- [ ] Die drei Pfade anzeigen.
- [ ] Eine Pfadauswahl ermöglichen.
- [ ] Die passenden Startwerte zuweisen.
- [ ] Den erstellten Charakter anzeigen.

#### 🧱 DAFÜR BRAUCHST DU

```csharp
string? input = Console.ReadLine();

if (string.IsNullOrWhiteSpace(input))
{
    Console.WriteLine("Invalid input");
}
```

`string.IsNullOrWhiteSpace()` überprüft, ob eine Eingabe leer ist oder nur aus Leerzeichen besteht.

```csharp
public class Example
{
    public string Name { get; }

    public Example(string name)
    {
        Name = name;
    }
}
```

Ein Constructor kann benötigte Startwerte beim Erstellen eines Objekts entgegennehmen.

### 4 · Charakterwerte verändern

- [ ] Lebenspunkte kontrolliert verändern können.
- [ ] Verhindern, dass Lebenspunkte unter null oder über das Maximum gelangen.
- [ ] Erfahrungspunkte hinzufügen können.
- [ ] Eine einfache Levelaufstiegsregel festlegen.
- [ ] Erfahrung und Level korrekt aktualisieren.

#### 🧱 DAFÜR BRAUCHST DU

```csharp
int result = Math.Clamp(120, 0, 100);
```

`Math.Clamp()` begrenzt einen Wert auf einen angegebenen Wertebereich.

```csharp
public int Value { get; private set; }

public void Increase(int amount)
{
    if (amount > 0)
    {
        Value += amount;
    }
}
```

Ein privater Setter schützt einen Wert vor beliebigen Änderungen von außen.

Eine Methode kann die erlaubten Änderungen kontrollieren.

## ✅ FERTIG, WENN

- [ ] Ein neuer Charakter über das Hauptmenü erstellt werden kann.
- [ ] Name und Pfad ausgewählt werden können.
- [ ] Alle drei Pfade ihre vorgesehenen Startwerte erhalten.
- [ ] Der Charakter als gemeinsames Objekt weiterverwendet werden kann.
- [ ] Lebenspunkte und Erfahrung kontrolliert verändert werden können.
- [ ] Ein Levelaufstieg grundsätzlich funktioniert.

---

# STAGE 04 · AHK Adventurer Ledger

## 🎯 ZIEL

Ein funktionierendes AHK-Kontensystem innerhalb von RPG Blerps, das die vollständigen Pflichtanforderungen des WBS-Solo-Projekts Budget Tracker erfüllt.

Bezug: ECO001, ECO004–ECO008.

Diese Stage besitzt aufgrund des Wochenprojekts besondere Priorität.

## 🔨 BAUEN

### 1 · Originalanforderungen überprüfen

- [ ] Die vollständige SOLO-02-Aufgabenstellung lesen.
- [ ] Die zugehörigen Functional Requirements aus der Learning Library überprüfen.
- [ ] Die Anforderungen mit der vorgesehenen AHK-Adaption vergleichen.
- [ ] Die relevanten Überschneidungen mit CSH-15 bis CSH-19 prüfen.
- [ ] Den Modellkonflikt zwischen CSH-17 und SOLO-02 klären, bevor betroffene Modelle implementiert werden.

Relevante private Lernpakete:

- CSH-15 · File I/O
- CSH-16 · JSON Serialisation
- CSH-17 · Modelling Types
- CSH-18 · Delegates, Func and Action
- CSH-19 · Events
- SOLO-02 · Budget Tracker

Die vollständige Originalaufgabe ist maßgeblich. Dieser Bauplan ersetzt keine Functional Requirements.

### 2 · Geldbeutel und Konto abbilden

- [ ] Bargeld und Kontoguthaben getrennt verwalten.
- [ ] Geeignete Datentypen für Geldbeträge verwenden.
- [ ] Geldbeträge kontrolliert verändern.
- [ ] Eine gemeinsame Vermögensübersicht ermöglichen.
- [ ] Festlegen, wie Kontoguthaben und gespeicherte Transaktionen zusammenhängen.

#### 🧱 DAFÜR BRAUCHST DU

```csharp
decimal firstAmount = 100m;
decimal secondAmount = 50m;

decimal total = firstAmount + secondAmount;
```

`decimal` eignet sich für Geldbeträge, da typische dezimale Geldwerte genau dargestellt werden können.

Das `m` kennzeichnet ein Dezimalliteral.

### 3 · Einzahlungen und Abhebungen

- [ ] Geld vom Geldbeutel auf das Konto übertragen können.
- [ ] Geld vom Konto in den Geldbeutel übertragen können.
- [ ] Beträge kleiner oder gleich null verhindern.
- [ ] Unzureichendes Guthaben erkennen.
- [ ] Verhindern, dass durch Übertragungen Geld entsteht oder verschwindet.
- [ ] Interne Übertragungen von tatsächlichen Einnahmen und Ausgaben abgrenzen.

#### 🧱 DAFÜR BRAUCHST DU

```csharp
decimal source = 100m;
decimal destination = 50m;
decimal amount = 20m;

if (amount > 0 && source >= amount)
{
    source -= amount;
    destination += amount;
}
```

Bei einer Übertragung verändert sich der Aufbewahrungsort eines Betrags, nicht seine Gesamtsumme.

### 4 · Transaktionsmodell entwickeln

- [ ] Die verpflichtenden Eigenschaften einer Transaktion aus SOLO-02 übernehmen.
- [ ] Einnahmen und Ausgaben unterscheiden.
- [ ] Eindeutige Transaktions-IDs verwenden.
- [ ] Zeitstempel erfassen.
- [ ] Positive Beträge validieren.
- [ ] Das Modell mit den Anforderungen aus CSH-17 abgleichen.

#### 🧱 DAFÜR BRAUCHST DU

```csharp
Guid id = Guid.NewGuid();

DateTimeOffset timestamp = DateTimeOffset.UtcNow;
```

`Guid.NewGuid()` erzeugt eine eindeutige Kennzeichnung.

`DateTimeOffset.UtcNow` liefert einen aktuellen UTC-Zeitstempel.

```csharp
public record Example(string Name, decimal Amount);
```

Ein Record eignet sich für Datenmodelle, bei denen die enthaltenen Werte im Vordergrund stehen.

```csharp
Example original = new Example("Sample", 10m);
Example updated = original with { Amount = 20m };
```

`with` erstellt eine veränderte Kopie eines Records.

### 5 · Transaktionen verwalten

- [ ] Mehrere Transaktionen speichern können.
- [ ] Neue Transaktionen hinzufügen.
- [ ] Bestehende Transaktionen anhand ihrer ID finden.
- [ ] Transaktionen entsprechend den Originalanforderungen entfernen.
- [ ] Geldbeträge und Eingaben validieren.
- [ ] Den vorgesehenen TransactionService entwickeln.

#### 🧱 DAFÜR BRAUCHST DU

```csharp
List<string> entries = new();

entries.Add("First");
entries.Add("Second");
entries.Remove("First");
```

Eine List ist eine dynamische Collection, deren Anzahl von Einträgen sich verändern kann.

```csharp
bool valid = decimal.TryParse("12.50", out decimal amount);
```

`TryParse()` versucht eine Umwandlung und meldet, ob sie erfolgreich war.

Das erwartete Zahlenformat muss bei Benutzereingaben berücksichtigt werden.

### 6 · Finanzübersichten erstellen

- [ ] Einnahmen und Ausgaben getrennt auswerten.
- [ ] Den Kontostand aus den relevanten Daten ermitteln.
- [ ] Transaktionen nach Datumsbereichen filtern.
- [ ] Eine verständliche Transaktionshistorie anzeigen.
- [ ] Die verpflichtenden Berichte aus SOLO-02 umsetzen.
- [ ] Interne Geldübertragungen korrekt behandeln.

#### 🧱 DAFÜR BRAUCHST DU

```csharp
List<decimal> amounts = new() { 10m, 20m, 30m };

decimal total = amounts.Sum();

var filtered = amounts
    .Where(amount => amount >= 20m)
    .ToList();
```

LINQ ermöglicht es, Collections zu filtern und auszuwerten.

`Sum()` addiert die enthaltenen Werte.

`Where()` filtert anhand einer Bedingung.

### 7 · File I/O vorbereiten

- [ ] Den vorgesehenen StorageService entwickeln.
- [ ] Einen geeigneten lokalen Speicherordner festlegen.
- [ ] Verzeichnisse bei Bedarf erstellen.
- [ ] Dateipfade korrekt zusammensetzen.
- [ ] Das verpflichtende Tagesdateiformat berücksichtigen.
- [ ] Fehlende Dateien sinnvoll behandeln.

#### 🧱 DAFÜR BRAUCHST DU

```csharp
string directory = "example-data";

Directory.CreateDirectory(directory);

string path = Path.Combine(directory, "example.txt");

File.WriteAllText(path, "Hello");
```

`Directory.CreateDirectory()` stellt sicher, dass ein Verzeichnis existiert.

`Path.Combine()` verbindet Bestandteile eines Dateipfads.

`File.WriteAllText()` schreibt einen Text in eine Datei.

### 8 · JSON-Speicherung umsetzen

- [ ] Transaktionen serialisieren.
- [ ] Transaktionen aus JSON-Dateien laden.
- [ ] Die vorgeschriebenen Tagesdateien verwenden.
- [ ] Mehrere relevante Dateien für Berichte berücksichtigen.
- [ ] Fehlende und ungültige JSON-Dateien behandeln.
- [ ] Änderungen zuverlässig speichern.

#### 🧱 DAFÜR BRAUCHST DU

```csharp
using System.Text.Json;

List<string> values = new() { "A", "B" };

string json = JsonSerializer.Serialize(values);

File.WriteAllText("example.json", json);
```

Serialisierung wandelt Daten in eine speicherbare JSON-Darstellung um.

```csharp
string json = File.ReadAllText("example.json");

List<string> values =
    JsonSerializer.Deserialize<List<string>>(json)
    ?? new List<string>();
```

Deserialisierung wandelt JSON wieder in verwendbare C#-Objekte um.

### 9 · Fehlerbehandlung ergänzen

- [ ] Fehler bei Dateioperationen behandeln.
- [ ] Ungültige JSON-Inhalte behandeln.
- [ ] Ungültige Transaktionen verhindern.
- [ ] Bei fehlgeschlagenen Speicheroperationen keine erfolgreiche Transaktion vortäuschen.
- [ ] Verständliche Fehlermeldungen ausgeben.

#### 🧱 DAFÜR BRAUCHST DU

```csharp
try
{
    string text = File.ReadAllText("example.txt");
}
catch (IOException exception)
{
    Console.WriteLine(exception.Message);
}
```

Mit `try` und `catch` können erwartbare Laufzeitfehler behandelt werden.

Weitere passende Exception-Typen werden anhand der tatsächlichen Dateioperationen ergänzt.

### 10 · Events und Logging entwickeln

- [ ] Das verpflichtende TransactionAdded-Event implementieren.
- [ ] Ereignisdaten passend zur Originalaufgabe modellieren.
- [ ] Das Event erst nach erfolgreicher Speicherung auslösen.
- [ ] Den vorgeschriebenen LoggerService entwickeln.
- [ ] Den LoggerService am Event anmelden.
- [ ] Erfolgreiche Transaktionen entsprechend den Anforderungen protokollieren.

#### 🧱 DAFÜR BRAUCHST DU

```csharp
public event EventHandler? SomethingChanged;

protected virtual void OnSomethingChanged()
{
    SomethingChanged?.Invoke(this, EventArgs.Empty);
}
```

Ein Event informiert interessierte Subscriber über ein Ereignis.

```csharp
public void HandleChange(object? sender, EventArgs e)
{
    Console.WriteLine("Something changed");
}
```

Ein Event Handler beschreibt, wie auf ein Ereignis reagiert wird.

```csharp
publisher.SomethingChanged += HandleChange;
publisher.SomethingChanged -= HandleChange;
```

Mit `+=` wird ein Handler angemeldet, mit `-=` wieder abgemeldet.

Eigene EventArgs-Klassen werden ergänzt, wenn Ereignisse zusätzliche Daten transportieren müssen.

### 11 · AHK-Ansicht erstellen

- [ ] Eine einfache, gestaltete AHK-Terminalansicht entwickeln.
- [ ] Bargeld und Kontoguthaben anzeigen.
- [ ] Einzahlungen und Abhebungen ermöglichen.
- [ ] Die verpflichtenden Transaktionsoperationen zugänglich machen.
- [ ] Finanzübersichten und Datumsfilter zugänglich machen.
- [ ] Eine Rückkehr zur vorherigen Ansicht ermöglichen.

Bis die Spielwelt begehbar ist, darf die AHK-Ansicht über einen vorläufigen Einstieg erreichbar sein.

Dieser Einstieg dient als Entwicklungszugang und wird später durch die natürliche Interaktion innerhalb der Spielwelt ersetzt.

### 12 · Budget Tracker vollständig prüfen

- [ ] Sämtliche SOLO-02-Functional-Requirements einzeln überprüfen.
- [ ] Die zugehörigen Tests ausführen.
- [ ] Speicherung über mehrere Programmstarts prüfen.
- [ ] Erfolgreiche und fehlgeschlagene Transaktionen testen.
- [ ] Event- und Logging-Verhalten überprüfen.
- [ ] Persönlichen Lernfortschritt getrennt vom Implementierungsstand dokumentieren.
- [ ] Kleine abgeschlossene Entwicklungsschritte committen und pushen.

## ✅ FERTIG, WENN

- [ ] Bargeld und Kontoguthaben getrennt funktionieren.
- [ ] Einzahlungen und Abhebungen korrekt funktionieren.
- [ ] Transaktionen entsprechend der Originalaufgabe verwaltet werden können.
- [ ] Finanzberichte korrekte Ergebnisse liefern.
- [ ] JSON-Tagesdateien zuverlässig gespeichert und geladen werden.
- [ ] Fehler sinnvoll behandelt werden.
- [ ] Das TransactionAdded-Event erst nach erfolgreicher Speicherung ausgelöst wird.
- [ ] Der LoggerService die vorgesehenen Ereignisse protokolliert.
- [ ] Alle verpflichtenden SOLO-02-Anforderungen überprüft wurden.
- [ ] Das Wochenprojekt über das öffentliche Repository nachvollziehbar ist.

---

# STAGE 05 · Terminaloberfläche

## 🎯 ZIEL

Eine wiederverwendbare, übersichtliche Terminaldarstellung, die sich visuell am Eklésia Visual Lab orientiert.

Bezug: UI002–UI008.

## 🔨 BAUEN

### 1 · Visuelle Referenz untersuchen

- [ ] Prototype 002 aus der gesicherten Code-Referenz ansehen.
- [ ] Den Aufbau der ursprünglichen Terminaldarstellung nachvollziehen.
- [ ] Zwischen Darstellung, Spielzustand und Eingabeverarbeitung unterscheiden.
- [ ] Geeignete visuelle Techniken für das aktive RPG auswählen.

Relevante Referenzdateien:

- VisualLab.cs
- LabWorld.cs
- LabRenderer.cs

Die Beispieldaten des Prototyps sind nicht automatisch verbindlicher EAvA-Canon.

### 2 · Grundlegende Darstellung vorbereiten

- [ ] Einheitliche Farben für wiederkehrende UI-Elemente festlegen.
- [ ] Einfache Rahmen und Trennlinien zeichnen können.
- [ ] Texte an vorgesehenen Positionen ausgeben können.
- [ ] Wiederkehrende Darstellungsschritte sinnvoll zusammenfassen.

#### 🧱 DAFÜR BRAUCHST DU

```csharp
Console.SetCursorPosition(5, 2);
Console.Write("Example");
```

`Console.SetCursorPosition()` setzt die Schreibposition innerhalb des Terminalfensters.

```csharp
string text = "Example";
Console.WriteLine(text.PadRight(20));
```

`PadRight()` ergänzt Leerzeichen bis zu einer gewünschten Textlänge.

### 3 · Spielansicht aufbauen

- [ ] Einen vorgesehenen Bereich für die Karte schaffen.
- [ ] Eine seitliche Charakterübersicht darstellen.
- [ ] Eine Spielchronik am unteren Rand darstellen.
- [ ] Charakterinformationen aus dem tatsächlichen Spielerobjekt beziehen.
- [ ] Einfache Hinweis- und Dialogboxen darstellen können.

#### 🧱 DAFÜR BRAUCHST DU

```csharp
int width = Console.WindowWidth;
int height = Console.WindowHeight;
```

Die Konsolenmaße können verwendet werden, um verfügbare Darstellungsfläche zu ermitteln.

```csharp
string name = "Sample";
int value = 25;

string line = $"{name,-15}{value,5}";
```

String-Interpolation kann Werte innerhalb eines Textes ausrichten.

### 4 · Darstellung und Spiellogik trennen

- [ ] Die Anzeige liest Daten aus dem Spielzustand.
- [ ] Die Darstellung verändert keine Spielregeln.
- [ ] Spielaktionen werden unabhängig von ihrer Anzeige verarbeitet.
- [ ] Änderungen am Spielzustand können anschließend dargestellt werden.

#### 🧱 DAFÜR BRAUCHST DU

```csharp
public static void DisplayValue(int value)
{
    Console.WriteLine(value);
}
```

Eine Darstellungsmethode kann Daten entgegennehmen, ohne für deren Veränderung verantwortlich zu sein.

### 5 · Terminalaktualisierung verbessern

- [ ] Unnötige vollständige Neuzeichnungen erkennen.
- [ ] Geeignete Techniken aus Prototype 002 nachvollziehen.
- [ ] Änderungen gezielt aktualisieren, soweit sinnvoll.
- [ ] Eine kompakte Darstellung für kleinere Terminalfenster ermöglichen.

Die kompliziertere Rendering-Technik darf bei ausdrücklichem Wunsch technisch unterstützt oder aus dem gesicherten Prototyp übernommen werden.

Die eigene Spielmechanik bleibt davon getrennt.

## ✅ FERTIG, WENN

- [ ] Eine einheitliche Terminal-Spielansicht dargestellt wird.
- [ ] Kartenbereich, Charakterübersicht und Spielchronik vorhanden sind.
- [ ] Reale Charakterdaten angezeigt werden.
- [ ] Einfache Interaktionsboxen dargestellt werden können.
- [ ] Die Darstellung ausreichend ruhig und lesbar ist.
- [ ] Kleinere Terminalfenster sinnvoll behandelt werden.

---

# STAGE 06 · Spielwelt und Bewegung

## 🎯 ZIEL

Eine kleine begehbare Spielwelt mit miteinander verbundenen Karten, Hindernissen und Interaktionspunkten.

Bezug: WORLD001–WORLD005, UI003.

## 🔨 BAUEN

### 1 · Erste Karte modellieren

- [ ] Eine kleine Testkarte aus Zeichen erstellen.
- [ ] Begehbare und nicht begehbare Felder unterscheiden.
- [ ] Eine gültige Startposition definieren.
- [ ] Die Karte in der Terminaloberfläche anzeigen.

#### 🧱 DAFÜR BRAUCHST DU

```csharp
char[,] grid =
{
    { '#', '#', '#' },
    { '#', '.', '#' },
    { '#', '#', '#' }
};
```

Ein zweidimensionales Array kann ein Raster aus Zeilen und Spalten darstellen.

```csharp
char tile = grid[1, 1];
```

Ein einzelnes Feld kann über seine beiden Indizes angesprochen werden.

### 2 · Spielerposition verwalten

- [ ] Eine horizontale und vertikale Position speichern.
- [ ] Die Spielerfigur an ihrer aktuellen Position anzeigen.
- [ ] Die Spielerposition unabhängig vom Karteninhalt verwalten.

#### 🧱 DAFÜR BRAUCHST DU

```csharp
int x = 1;
int y = 1;

x++;
```

Eine Position lässt sich durch zwei Koordinaten darstellen.

Bei Karten wird häufig `grid[y, x]` verwendet, weil die erste Dimension die Zeile beschreibt.

### 3 · Bewegung implementieren

- [ ] WASD als Bewegungseingabe verarbeiten.
- [ ] Pfeiltasten als alternative Bewegungseingabe verarbeiten.
- [ ] Eine mögliche nächste Position berechnen.
- [ ] Die tatsächliche Position nur bei erlaubter Bewegung verändern.
- [ ] Nach einer Bewegung die Anzeige aktualisieren.

#### 🧱 DAFÜR BRAUCHST DU

```csharp
int nextX = x + 1;

if (nextX >= 0 && nextX < width)
{
    x = nextX;
}
```

Eine mögliche neue Position wird zunächst überprüft, bevor die gespeicherte Position verändert wird.

### 4 · Kollisionen prüfen

- [ ] Kartenbegrenzungen beachten.
- [ ] Wände und andere Hindernisse erkennen.
- [ ] Bewegungen auf nicht begehbare Felder verhindern.
- [ ] Ungültige Bewegungen ohne Zustandsänderung behandeln.

#### 🧱 DAFÜR BRAUCHST DU

```csharp
if (tile == '#')
{
    Console.WriteLine("Blocked");
}
```

Ein Feldtyp kann verwendet werden, um zu entscheiden, ob eine Aktion erlaubt ist.

### 5 · Interaktionen vorbereiten

- [ ] NPCs und interaktive Gegenstände auf der Karte darstellen.
- [ ] Interaktionsmöglichkeiten in der Nähe des Spielers erkennen.
- [ ] Eine Interaktion über eine Taste auslösen.
- [ ] Eine passende Aktion anhand des Interaktionsobjekts auswählen.

### 6 · Kartenwechsel ermöglichen

- [ ] Mehr als eine Karte verwalten.
- [ ] Übergangspunkte zwischen Karten definieren.
- [ ] Beim Kartenwechsel eine gültige Zielposition verwenden.
- [ ] Beim Verlassen einer Interaktionsansicht zur richtigen Spielposition zurückkehren.

#### 🧱 DAFÜR BRAUCHST DU

```csharp
Dictionary<string, string[]> maps = new();

maps.Add("example", new[] { "###", "#.#", "###" });

if (maps.TryGetValue("example", out string[]? map))
{
    Console.WriteLine(map[0]);
}
```

Ein Dictionary ordnet einem eindeutigen Schlüssel einen Wert zu.

Damit können beispielsweise mehrere benannte Datensätze verwaltet werden.

### 7 · Erste Eklésia-Spielkarte erstellen

- [ ] Die benötigten Bereiche der Werkhöfe festlegen.
- [ ] Die ursprünglichen Lore- und Abenteuerquellen berücksichtigen.
- [ ] Die Karte mit einfachen Gebäuden, Wegen und Interaktionspunkten gestalten.
- [ ] Die AHK-Ansicht über einen passenden Interaktionspunkt erreichbar machen.
- [ ] Den vorläufigen Entwicklungszugang zur AHK ersetzen.

## ✅ FERTIG, WENN

- [ ] Die Spielerfigur auf einer Karte dargestellt wird.
- [ ] WASD und Pfeiltasten funktionieren.
- [ ] Wände und Kartengrenzen nicht durchlaufen werden können.
- [ ] Interaktionspunkte erkannt werden.
- [ ] Mindestens zwei verbundene Karten funktionieren.
- [ ] Die AHK aus der Spielwelt erreichbar ist.

---

# STAGE 07 · Inventar und Ausrüstung

## 🎯 ZIEL

Ein niedliches, übersichtliches Inventar, in dem Gegenstände gesammelt, benutzt und ausgerüstet werden können.

Bezug: INV001–INV006, UI007.

## 🔨 BAUEN

### 1 · Gegenstände modellieren

- [ ] Festlegen, welche grundlegenden Gegenstandsdaten benötigt werden.
- [ ] Gegenstände eindeutig identifizieren können.
- [ ] Namen und Beschreibungen abbilden.
- [ ] Zwischen benötigten Gegenstandsarten unterscheiden.
- [ ] Stapelbare und nicht stapelbare Gegenstände berücksichtigen.

#### 🧱 DAFÜR BRAUCHST DU

```csharp
public enum Category
{
    General,
    Consumable,
    Equipment
}
```

Ein Enum ermöglicht eine feste Auswahl unterschiedlicher Kategorien.

### 2 · Inventar verwalten

- [ ] Eine Collection für vorhandene Gegenstände erstellen.
- [ ] Gegenstände hinzufügen.
- [ ] Gegenstände entfernen.
- [ ] Vorhandene Mengen ermitteln.
- [ ] Gleichartige stapelbare Gegenstände zusammenfassen.
- [ ] Negative oder ungültige Mengen verhindern.

Das Inventar besitzt keine Gewichts- oder Kapazitätsbegrenzung.

#### 🧱 DAFÜR BRAUCHST DU

```csharp
Dictionary<string, int> quantities = new();

if (quantities.TryGetValue("example", out int count))
{
    quantities["example"] = count + 1;
}
else
{
    quantities.Add("example", 1);
}
```

Ein Dictionary kann einem eindeutigen Schlüssel eine vorhandene Menge zuordnen.

Ob dieses Modell für das tatsächliche Inventar ausreicht oder eine List mit eigenen Inventareinträgen sinnvoller ist, wird beim Modellieren entschieden.

### 3 · Gegenstände aufsammeln

- [ ] Einsammelbare Gegenstände auf der Karte darstellen.
- [ ] Eine passende Interaktion ermöglichen.
- [ ] Aufgesammelte Gegenstände dem Inventar hinzufügen.
- [ ] Den Gegenstand erst nach erfolgreichem Einsammeln von der Karte entfernen.
- [ ] Eine passende Meldung in der Spielchronik ausgeben.

### 4 · Verbrauchsgegenstände benutzen

- [ ] Einen Verbrauchsgegenstand auswählen können.
- [ ] Seine vorgesehene Wirkung anwenden.
- [ ] Die vorhandene Menge korrekt reduzieren.
- [ ] Ungültige oder nicht mögliche Benutzungen verhindern.

#### 🧱 DAFÜR BRAUCHST DU

```csharp
if (quantity > 0)
{
    quantity--;
}
```

Eine Mengenprüfung verhindert, dass nicht vorhandene Gegenstände verbraucht werden.

### 5 · Einfache Ausrüstung ermöglichen

- [ ] Eine ausgerüstete Waffe verwalten.
- [ ] Eine angelegte Rüstung verwalten.
- [ ] Ausrüstung anlegen und ablegen.
- [ ] Beim Wechsel bisherige Ausrüstung korrekt behandeln.
- [ ] Relevante Ausrüstungswerte berücksichtigen.

Es gibt keine einzelnen Rüstungsteile.

### 6 · Inventaransicht gestalten

- [ ] Vorhandene Gegenstände übersichtlich anzeigen.
- [ ] Gegenstandssymbole und Mengen anzeigen.
- [ ] Eine Auswahl über die Tastatur ermöglichen.
- [ ] Informationen zum ausgewählten Gegenstand anzeigen.
- [ ] Passende Aktionen anbieten.
- [ ] Die Rückkehr zur Spielwelt ermöglichen.

## ✅ FERTIG, WENN

- [ ] Gegenstände eingesammelt werden können.
- [ ] Das Inventar die korrekten Gegenstände und Mengen enthält.
- [ ] Stapelbare Gegenstände zusammengefasst werden.
- [ ] Verbrauchsgegenstände sinnvoll funktionieren.
- [ ] Eine Waffe und eine Rüstung ausgerüstet werden können.
- [ ] Das Inventar eine eigene verständliche Terminalansicht besitzt.

---

# STAGE 08 · PLÖPP

## 🎯 ZIEL

PLÖPP begleitet die Spielerfigur als kleine weibliche Drachenbegleiterin durch die Spielwelt.

Bezug: PET001–PET005.

## 🔨 BAUEN

### 1 · Begleiterin modellieren

- [ ] Die benötigten Informationen über PLÖPP festlegen.
- [ ] Eine eigene Position verwalten.
- [ ] PLÖPP durch ein passendes Kartensymbol darstellen.
- [ ] Ihre Darstellung von der Spielerfigur unterscheiden.

### 2 · Bewegung der Begleiterin

- [ ] Die vorherige Spielerposition nachvollziehen können.
- [ ] PLÖPP nach erlaubten Spielerbewegungen folgen lassen.
- [ ] Wände und ungültige Positionen berücksichtigen.
- [ ] PLÖPP bei Kartenwechseln sinnvoll mitnehmen.

#### 🧱 DAFÜR BRAUCHST DU

```csharp
int previousX = x;
int previousY = y;

x++;
```

Die vorherige Position kann vor einer Veränderung gespeichert und anschließend für andere Aktionen verwendet werden.

### 3 · PLÖPP-Informationen anzeigen

- [ ] Einen kleinen Bereich für PLÖPP innerhalb der Spieloberfläche gestalten.
- [ ] Ihren Namen und einfache Informationen anzeigen.
- [ ] Eine kleine Interaktionsmöglichkeit ermöglichen.

### 4 · Atmosphärische Aktionen ergänzen

- [ ] Kleine passende Begleiteraktionen festlegen.
- [ ] Gelegentliche Meldungen in der Spielchronik anzeigen.
- [ ] Verhindern, dass Meldungen die Spielchronik überfluten.

#### 🧱 DAFÜR BRAUCHST DU

```csharp
string[] messages =
{
    "First message",
    "Second message",
    "Third message"
};

int index = Random.Shared.Next(messages.Length);

Console.WriteLine(messages[index]);
```

`Random.Shared.Next()` kann einen zufälligen gültigen Index erzeugen.

### 5 · Optionale Schatzsuche

Bezug: STRETCH001.

Dieser Schritt ist optional.

- [ ] Erfolgreiche Spielerbewegungen zählen.
- [ ] Nach einer festgelegten Anzahl von Schritten eine Fundchance prüfen.
- [ ] Kleine zulässige Funde bestimmen.
- [ ] Einen erfolgreichen Fund korrekt dem Inventar oder Geldbeutel hinzufügen.
- [ ] Eine passende Meldung in der Spielchronik anzeigen.

#### 🧱 DAFÜR BRAUCHST DU

```csharp
int counter = 0;

counter++;

if (counter >= 20)
{
    counter = 0;

    bool success = Random.Shared.NextDouble() < 0.25;
}
```

Ein Zähler kann ein wiederkehrendes Ereignis nach einer bestimmten Anzahl erfolgreicher Aktionen auslösen.

`NextDouble()` liefert einen Zufallswert zwischen null und eins.

Die 20 Schritte und die gezeigte Wahrscheinlichkeit sind Beispielwerte, keine verbindlichen Spielwerte.

## ✅ FERTIG, WENN

- [ ] PLÖPP sichtbar in der Spielwelt vorhanden ist.
- [ ] Sie der Spielerfigur folgt.
- [ ] Kartenwechsel funktionieren.
- [ ] Ihre Informationsanzeige vorhanden ist.
- [ ] Kleine Interaktionen und Chronikmeldungen funktionieren.

Die optionale Schatzsuche ist keine Abschlussbedingung.

---

# STAGE 09 · Handel

## 🎯 ZIEL

Der Spieler kann bei einem Händler Gegenstände kaufen und verkaufen.

Bezug: ECO001–ECO003, ECO006–ECO007.

## 🔨 BAUEN

### 1 · Händlerbestand vorbereiten

- [ ] Einen kleinen Warenbestand definieren.
- [ ] Vorhandene Gegenstandsmodelle wiederverwenden.
- [ ] Warenpreise abbilden.
- [ ] Verfügbare Mengen verwalten.
- [ ] Eine geeignete Händlerfigur oder einen Handelsort auswählen.

### 2 · Kaufvorgang entwickeln

- [ ] Einen Gegenstand und eine Kaufmenge auswählen.
- [ ] Verfügbarkeit prüfen.
- [ ] Den Gesamtpreis berechnen.
- [ ] Das vorhandene Bargeld überprüfen.
- [ ] Bei erfolgreichem Kauf den Geldbeutel reduzieren.
- [ ] Den Gegenstand dem Inventar hinzufügen.
- [ ] Den Händlerbestand entsprechend verändern.
- [ ] Relevante Einnahmen- und Ausgabenlogik berücksichtigen.

#### 🧱 DAFÜR BRAUCHST DU

```csharp
decimal unitPrice = 5m;
int quantity = 3;

decimal totalPrice = unitPrice * quantity;
```

Der Gesamtpreis ergibt sich aus Einzelpreis und Menge.

Alle notwendigen Prüfungen erfolgen vor den tatsächlichen Zustandsänderungen.

### 3 · Verkaufsvorgang entwickeln

- [ ] Einen verkaufbaren Inventargegenstand auswählen.
- [ ] Verfügbare Menge überprüfen.
- [ ] Einen einfachen Verkaufspreis bestimmen.
- [ ] Gegenstände aus dem Inventar entfernen.
- [ ] Bargeld hinzufügen.
- [ ] Den Händlerbestand aktualisieren.
- [ ] Relevante Finanzinformationen korrekt erfassen.

### 4 · Suche und Filter ergänzen

- [ ] Waren nach Namen suchen können.
- [ ] Geeignete Warenfilter anbieten.
- [ ] Die Anforderungen der eingebundenen LINQ- und Delegate-Aufgaben prüfen.
- [ ] Vorhandene Such- und Filterlogik wiederverwenden.

#### 🧱 DAFÜR BRAUCHST DU

```csharp
List<string> names = new() { "Alpha", "Beta", "Gamma" };

var results = names
    .Where(name => name.Contains(
        "a",
        StringComparison.OrdinalIgnoreCase))
    .OrderBy(name => name)
    .ToList();
```

LINQ kann Collections durchsuchen, filtern und sortieren.

```csharp
Func<int, bool> filter = number => number > 10;

bool result = filter(15);
```

Ein Delegate kann eine austauschbare Funktion repräsentieren.

`Func<int, bool>` beschreibt eine Funktion, die einen Integer entgegennimmt und einen Boolean zurückgibt.

### 5 · Händlerereignisse ergänzen

- [ ] Relevante Anforderungen aus CSH-18 und CSH-19 prüfen.
- [ ] Die verpflichtenden Katalog- und Preisereignisse bei ihrer Umsetzung berücksichtigen.
- [ ] Subscriber sinnvoll mit den Ereignissen verbinden.
- [ ] Ereignisse nur bei tatsächlich erfolgreichen Änderungen auslösen.

Die Pflichtanforderungen der ursprünglichen Übungen dürfen nicht durch andere Spielereignisse ersetzt werden.

### 6 · Handelsansicht gestalten

- [ ] Warenbestand und Preise darstellen.
- [ ] Geldbeutel anzeigen.
- [ ] Kauf und Verkauf ermöglichen.
- [ ] Fehlgeschlagene Aktionen verständlich darstellen.
- [ ] Nach dem Handel zur Spielwelt zurückkehren.

## ✅ FERTIG, WENN

- [ ] Gegenstände gekauft werden können.
- [ ] Gegenstände verkauft werden können.
- [ ] Inventar, Händlerbestand und Bargeld korrekt bleiben.
- [ ] Ungültige Handelsaktionen keine unerlaubten Änderungen verursachen.
- [ ] Finanzinformationen korrekt berücksichtigt werden.
- [ ] Die Handelsansicht natürlich in die Spielwelt eingebunden ist.

---

# STAGE 10 · Dialoge und Quests

## 🎯 ZIEL

NPCs können angesprochen werden, Aufträge können angenommen und abgeschlossen werden und ein Questtagebuch begleitet den Abenteuerfortschritt.

Bezug: QUEST001–QUEST005, QUEST007–QUEST008.

## 🔨 BAUEN

### 1 · NPC-Interaktionen vorbereiten

- [ ] Relevante NPC-Daten modellieren.
- [ ] NPCs eindeutig identifizieren können.
- [ ] NPCs auf Karten platzieren.
- [ ] Gespräche über eine Interaktion starten.
- [ ] Die ursprünglichen EAvA-Quellen für Namen und Figuren verwenden.

### 2 · Dialoge entwickeln

- [ ] Dialogtexte anzeigen.
- [ ] Einfache Antwortmöglichkeiten anbieten.
- [ ] Auf ausgewählte Antworten reagieren.
- [ ] Bei Bedarf Charakterwerte oder Pfade berücksichtigen.
- [ ] Dialoge beenden und zur Spielwelt zurückkehren.

#### 🧱 DAFÜR BRAUCHST DU

```csharp
if (value >= requiredValue)
{
    Console.WriteLine("Success");
}
else
{
    Console.WriteLine("Alternative");
}
```

Bedingungen ermöglichen unterschiedliche Ergebnisse abhängig von vorhandenen Daten.

### 3 · Questmodell entwickeln

- [ ] Aufträge eindeutig identifizieren können.
- [ ] Namen und Beschreibungen speichern.
- [ ] Questziele und Belohnungen abbilden.
- [ ] Einen einfachen Queststatus verwalten.
- [ ] Mehrere Aufträge in einer Collection verwalten.

#### 🧱 DAFÜR BRAUCHST DU

```csharp
public enum TaskStatus
{
    Available,
    Active,
    Completed
}
```

Ein Enum kann die erlaubten Zustände eines Vorgangs abbilden.

Die tatsächlichen Questzustände werden entsprechend dem benötigten Spielablauf festgelegt.

### 4 · Aufträge annehmen

- [ ] Hannos Auftrag als Hauptquest vorbereiten.
- [ ] Ein einfaches Questbrett gestalten.
- [ ] Kleine verfügbare Nebenaufträge anzeigen.
- [ ] Aufträge annehmen können.
- [ ] Doppelte Annahmen verhindern.

### 5 · Questfortschritt verwalten

- [ ] Relevante Spielaktionen einem Questziel zuordnen.
- [ ] Gefundene Questgegenstände berücksichtigen.
- [ ] Erfüllte Questziele erkennen.
- [ ] Den Queststatus aktualisieren.
- [ ] Fortschritt in der Spielchronik darstellen.

#### 🧱 DAFÜR BRAUCHST DU

```csharp
bool requirementMet = entries.Any(
    entry => entry == "example");
```

`Any()` überprüft, ob mindestens ein Element eine angegebene Bedingung erfüllt.

### 6 · Questabschluss und Belohnungen

- [ ] Prüfen, ob ein Questziel erfüllt wurde.
- [ ] Einen Auftrag abschließen können.
- [ ] Benötigte Questgegenstände korrekt abgeben.
- [ ] Die vorgesehene Belohnung vergeben.
- [ ] Eine doppelte Belohnung verhindern.
- [ ] Erfahrungspunkte und Finanzinformationen berücksichtigen.

### 7 · Questtagebuch entwickeln

- [ ] Angenommene Aufträge anzeigen.
- [ ] Aktuelle Questziele und Fortschritt anzeigen.
- [ ] CSH-15 – File I/O mit dem Questtagebuch verbinden.
- [ ] Die vollständigen Pflichtanforderungen der Diary-App-Aufgabe prüfen.
- [ ] Datierte Tagebucheinträge entsprechend der Aufgabe speichern und abrufen können.
- [ ] Fehler bei Dateioperationen sinnvoll behandeln.

#### 🧱 DAFÜR BRAUCHST DU

```csharp
DateOnly date = DateOnly.FromDateTime(DateTime.Today);

string filename = $"{date:yyyy-MM-dd}.txt";
```

`DateOnly` repräsentiert ein Datum ohne Uhrzeit.

```csharp
File.AppendAllText(path, "New entry" + Environment.NewLine);
```

`AppendAllText()` ergänzt Inhalte am Ende einer Datei.

### 8 · Questansichten gestalten

- [ ] Eine passende Dialogbox darstellen.
- [ ] Ein übersichtliches Questbrett darstellen.
- [ ] Das Questtagebuch zugänglich machen.
- [ ] Zwischen Ansichten und Spielwelt wechseln können.

## ✅ FERTIG, WENN

- [ ] NPC-Gespräche funktionieren.
- [ ] Antwortmöglichkeiten unterschiedliche Ergebnisse ermöglichen.
- [ ] Quests angenommen und abgeschlossen werden können.
- [ ] Mindestens eine kleine Sammelquest vollständig funktioniert.
- [ ] Questbelohnungen korrekt vergeben werden.
- [ ] Das Questtagebuch zuverlässig funktioniert.
- [ ] Die eingebundenen technischen Lernanforderungen überprüft wurden.

---

# STAGE 11 · Kampf

## 🎯 ZIEL

Ein einfaches rundenbasiertes Kampfsystem, in dem der Spieler gegen jeweils einen Gegner gleichzeitig kämpft.

Bezug: COM001–COM007.

## 🔨 BAUEN

### 1 · Gegner modellieren

- [ ] Die benötigten Gegnerdaten festlegen.
- [ ] Die vorhandenen Abenteuer- und Lore-Quellen prüfen.
- [ ] Grundlegende Gegnerwerte abbilden.
- [ ] Nager und Scutter für das Abenteuer vorbereiten.
- [ ] Gemeinsame Eigenschaften von Spieler und Gegnern erkennen.

#### 🧱 DAFÜR BRAUCHST DU

```csharp
public class BaseExample
{
    public string Name { get; set; } = "";
}

public class DerivedExample : BaseExample
{
    public int AdditionalValue { get; set; }
}
```

Inheritance ermöglicht es einer abgeleiteten Klasse, gemeinsame Eigenschaften einer Basisklasse zu übernehmen.

Vererbung wird nur verwendet, wenn die tatsächlichen Modelle eine sinnvolle gemeinsame Grundlage besitzen.

### 2 · Kampfablauf festlegen

- [ ] Einen Kampf starten können.
- [ ] Spieler und Gegner als aktuelle Kampfteilnehmer verwalten.
- [ ] Die Reihenfolge der Aktionen bestimmen.
- [ ] Spieler- und Gegneraktionen nacheinander ausführen.
- [ ] Nach jeder Aktion prüfen, ob der Kampf beendet ist.

#### 🧱 DAFÜR BRAUCHST DU

```csharp
while (firstValue > 0 && secondValue > 0)
{
    // Aktionen verarbeiten.
    // Werte aktualisieren.
    // Abbruchbedingungen prüfen.
}
```

Eine Schleife kann einen wiederkehrenden Ablauf verwalten, bis eine festgelegte Endbedingung erreicht ist.

### 3 · Angriffe und Schaden

- [ ] Eine einfache Schadensberechnung festlegen.
- [ ] Normale Spielerangriffe ermöglichen.
- [ ] Gegnerangriffe ermöglichen.
- [ ] Rüstungswerte berücksichtigen.
- [ ] Lebenspunkte korrekt reduzieren.
- [ ] Negative Lebenspunkte verhindern.

#### 🧱 DAFÜR BRAUCHST DU

```csharp
int result = Math.Max(0, firstValue - secondValue);
```

`Math.Max()` kann verhindern, dass ein berechneter Wert unter eine festgelegte Untergrenze fällt.

### 4 · Pfadfähigkeiten ergänzen

- [ ] Für jeden der drei Pfade eine passende einfache Fähigkeit festlegen.
- [ ] Die ursprünglichen Abenteuerpfade als Grundlage verwenden.
- [ ] Die entsprechende Fähigkeit im Kampf auswählen können.
- [ ] Die Wirkung abhängig vom gewählten Pfad ausführen.

#### 🧱 DAFÜR BRAUCHST DU

```csharp
public class Example
{
    public virtual void Execute()
    {
        Console.WriteLine("Default");
    }
}

public class SpecialExample : Example
{
    public override void Execute()
    {
        Console.WriteLine("Special");
    }
}
```

Polymorphism ermöglicht unterschiedliche Ausführungen derselben grundlegenden Aktion.

Ob Vererbung, Interfaces oder eine einfachere Lösung verwendet werden, ergibt sich aus dem tatsächlichen Bedarf und den Lernzielen.

### 5 · Gegenstände und Flucht

- [ ] Verbrauchsgegenstände im Kampf zugänglich machen.
- [ ] Die vorhandene Inventarlogik wiederverwenden.
- [ ] Eine einfache Fluchtregel festlegen.
- [ ] Erfolgreiche und gegebenenfalls fehlgeschlagene Flucht behandeln.

### 6 · Kampfende behandeln

- [ ] Einen Sieg erkennen.
- [ ] Eine Niederlage erkennen.
- [ ] Erfahrungspunkte vergeben.
- [ ] Vorgesehene Beute vergeben.
- [ ] Doppelte Belohnungen verhindern.
- [ ] Einen passenden Übergang zurück zur Spielwelt ermöglichen.

### 7 · Kampfansicht gestalten

- [ ] Spieler- und Gegnerinformationen anzeigen.
- [ ] Lebenspunkte übersichtlich darstellen.
- [ ] Verfügbare Kampfaktionen anzeigen.
- [ ] Eine Tastaturauswahl ermöglichen.
- [ ] Kampfergebnisse verständlich darstellen.

### 8 · Bestiarium und Lerntransfer prüfen

- [ ] CSH-16 – JSON Serialisation mit der bestehenden Datenarchitektur abgleichen.
- [ ] Prüfen, welche persistenten Kreaturendatensätze für die Bestiarium-Adaption sinnvoll sind.
- [ ] Bei Umsetzung die vollständigen Contact-Book-Anforderungen berücksichtigen.
- [ ] Keine zweite unnötige JSON-Infrastruktur entwickeln.

## ✅ FERTIG, WENN

- [ ] Ein Kampf gegen einen einzelnen Gegner funktioniert.
- [ ] Spieler und Gegner abwechselnd handeln.
- [ ] Alle drei Abenteuerpfade ihre vorgesehenen Fähigkeiten nutzen können.
- [ ] Verbrauchsgegenstände und Flucht funktionieren.
- [ ] Sieg und Niederlage korrekt behandelt werden.
- [ ] Erfahrung und Beute korrekt vergeben werden.
- [ ] Nager und Scutter nacheinander bekämpft werden können.

---

# STAGE 12 · Speichern und Laden

## 🎯 ZIEL

Zwei unabhängige Spielstände, die an festgelegten Speicherpunkten gespeichert und über das Hauptmenü geladen werden können.

Bezug: SAVE001–SAVE006.

## 🔨 BAUEN

### 1 · Speicherbedarf bestimmen

- [ ] Festlegen, welche Daten einen Spielstand vollständig beschreiben.
- [ ] Charakterwerte berücksichtigen.
- [ ] Inventar und Ausrüstung berücksichtigen.
- [ ] Bargeld und AHK-Kontoguthaben berücksichtigen.
- [ ] Transaktionsdaten eindeutig dem richtigen Spielstand zuordnen.
- [ ] Kartenposition und Questfortschritt berücksichtigen.
- [ ] Bereits aufgesammelte Gegenstände und relevante Weltänderungen berücksichtigen.
- [ ] Festlegen, welche Daten abgeleitet und welche tatsächlich gespeichert werden.

### 2 · Speichermodell entwickeln

- [ ] Ein geeignetes Datenmodell für einen Spielstand erstellen.
- [ ] Vorhandene Modelle sinnvoll wiederverwenden.
- [ ] Gespeicherte Daten von reiner Terminaldarstellung trennen.
- [ ] Prüfen, welche Daten problemlos serialisierbar sind.

#### 🧱 DAFÜR BRAUCHST DU

```csharp
public record ExampleData(
    string Name,
    int Value
);
```

Ein separates Datenmodell kann die Informationen beschreiben, die dauerhaft gespeichert werden sollen.

### 3 · Zwei Speicherplätze verwalten

- [ ] Speicherplatz 1 abbilden.
- [ ] Speicherplatz 2 abbilden.
- [ ] Für jeden Speicherplatz eine eindeutige lokale Ablage verwenden.
- [ ] Leere und vorhandene Speicherplätze unterscheiden.
- [ ] Vorhandene Spielstände unabhängig voneinander behandeln.

#### 🧱 DAFÜR BRAUCHST DU

```csharp
int slot = 1;

string filename = $"slot-{slot}.json";

string path = Path.Combine("saves", filename);
```

Ein Wert kann verwendet werden, um unterschiedliche Speicherdateien eindeutig zu benennen.

### 4 · Spielstand speichern

- [ ] Den aktuellen Spielzustand in speicherbare Daten übertragen.
- [ ] Die vorhandene JSON-Technik wiederverwenden.
- [ ] Den gewählten Speicherplatz speichern.
- [ ] Beim Überschreiben eine Bestätigung ermöglichen.
- [ ] Fehler beim Schreiben sinnvoll behandeln.
- [ ] Einen erfolgreichen Speichervorgang erst nach tatsächlicher Speicherung melden.

### 5 · Spielstand laden

- [ ] Vorhandene Speicherplätze im Hauptmenü anzeigen.
- [ ] Einen Speicherplatz auswählen.
- [ ] Gespeicherte Daten laden.
- [ ] Den Spielzustand vollständig wiederherstellen.
- [ ] Die gespeicherte Karte und Position wiederherstellen.
- [ ] Fehlerhafte oder fehlende Daten sinnvoll behandeln.

#### 🧱 DAFÜR BRAUCHST DU

```csharp
if (File.Exists(path))
{
    string content = File.ReadAllText(path);
}
```

`File.Exists()` überprüft, ob eine Datei am angegebenen Pfad vorhanden ist.

Eine vorhandene Datei ist nicht automatisch eine gültige Speicherdatei. Ihr Inhalt muss ebenfalls überprüft werden.

### 6 · Speicherpunkte integrieren

- [ ] Geeignete Speicherpunkte innerhalb der Spielwelt festlegen.
- [ ] Die genaue Ausgestaltung anhand der EAvA-Lore bestimmen.
- [ ] Eine Interaktion zum Speichern ermöglichen.
- [ ] Die beiden Speicherplätze innerhalb einer passenden Ansicht anzeigen.
- [ ] Die Rückkehr zur Spielwelt ermöglichen.

Mögliche Speicherpunkte sind Aetherkristalle oder Lichtsteinkontrollpunkte.

## ✅ FERTIG, WENN

- [ ] An festgelegten Speicherpunkten gespeichert werden kann.
- [ ] Zwei unabhängige Speicherplätze existieren.
- [ ] Spielstände nach einem Programmneustart geladen werden können.
- [ ] Charakter, Inventar, Geld, Position und Questfortschritt erhalten bleiben.
- [ ] Spielstände und Finanzdaten nicht vermischt werden.
- [ ] Fehlende oder beschädigte Dateien keinen unkontrollierten Absturz verursachen.

---

# STAGE 13 · Der Frost in Ader 4-B

## 🎯 ZIEL

Das ursprüngliche Abenteuer ist innerhalb des selbst entwickelten Terminal-RPGs vollständig spielbar.

Bezug: QUEST006 sowie die beteiligten Spielmechaniken.

## 🔨 BAUEN

### 1 · Abenteuerquellen vorbereiten

- [ ] Das ursprüngliche Python-Abenteuer erneut ansehen.
- [ ] Den gesicherten C#-Port als Referenz ansehen.
- [ ] Die ursprünglichen Handlungsschritte identifizieren.
- [ ] Vorhandene EAvA-Lore berücksichtigen.
- [ ] Fehlende Abenteuerabschnitte bewusst ausarbeiten, bevor sie als verbindlich umgesetzt werden.

### 2 · Abenteuerablauf vorbereiten

- [ ] Eine passende Einführung in Eklésia gestalten.
- [ ] Die Charaktererstellung mit dem Abenteuer verbinden.
- [ ] Meister Hanno an seinem vorgesehenen Ort integrieren.
- [ ] Hannos Auftrag vollständig abbilden.
- [ ] Den Zugang zum Keller und zur Luke gestalten.
- [ ] Die ursprünglichen Entscheidungsmöglichkeiten berücksichtigen.

### 3 · Wartungsschacht gestalten

- [ ] Die benötigten Karten für den Aether-Venen-Schacht erstellen.
- [ ] Passende Hindernisse und Interaktionspunkte integrieren.
- [ ] Relevante Questgegenstände platzieren.
- [ ] Eine kleine Sammelnebenquest integrieren.
- [ ] Geeignete Speicherpunkte berücksichtigen.

### 4 · Gegner integrieren

- [ ] Die Begegnung mit dem Nager vorbereiten.
- [ ] Die Begegnung mit dem Scutter vorbereiten.
- [ ] Beide Begegnungen als aufeinanderfolgende Einzelkämpfe gestalten.
- [ ] Kampfresultate mit dem Abenteuerfortschritt verbinden.

### 5 · Abenteuerabschluss gestalten

- [ ] Die verbleibenden ursprünglichen Handlungsschritte umsetzen.
- [ ] Den Abschluss der Hauptquest ermöglichen.
- [ ] Relevante Belohnungen vergeben.
- [ ] Einen verständlichen Abschluss oder Übergang gestalten.
- [ ] Offene Nebenaufträge sinnvoll behandeln.

### 6 · Spielsysteme gemeinsam überprüfen

- [ ] Charaktererstellung und Spielwelt funktionieren zusammen.
- [ ] Dialoge verändern den Questfortschritt korrekt.
- [ ] Inventar und Questgegenstände funktionieren zusammen.
- [ ] Handel und AHK verwenden die vorgesehenen Finanzdaten.
- [ ] Kampf und Charakterentwicklung funktionieren zusammen.
- [ ] Speicherpunkte erhalten den tatsächlichen Abenteuerfortschritt.
- [ ] PLÖPP begleitet den Spieler durch die vorgesehenen Bereiche.

#### 🧱 DAFÜR BRAUCHST DU

In dieser Stage werden hauptsächlich bereits entwickelte Systeme wiederverwendet.

Es sollen keine parallelen Implementierungen derselben Spielmechanik entstehen.

## ✅ FERTIG, WENN

- [ ] Ein neues Abenteuer vom Hauptmenü aus gestartet werden kann.
- [ ] Das Abenteuer mit einer selbst erstellten Figur spielbar ist.
- [ ] Hannos Hauptquest abgeschlossen werden kann.
- [ ] Nager und Scutter innerhalb des vorgesehenen Ablaufs bekämpft werden können.
- [ ] Mindestens eine kleine Nebenquest abgeschlossen werden kann.
- [ ] Die beteiligten Spielsysteme zusammenhängend funktionieren.
- [ ] Der Abenteuerablauf einen nachvollziehbaren Abschluss besitzt.

---

# STAGE 14 · Feinschliff

## 🎯 ZIEL

Ein verständliches, stabiles und liebevoll gestaltetes kleines Terminal-RPG, das präsentiert und weiterentwickelt werden kann.

## 🔨 BAUEN

### 1 · Gesamtes Spiel ausprobieren

- [ ] Ein vollständiges neues Abenteuer beginnen.
- [ ] Die drei Abenteuerpfade ausprobieren.
- [ ] Unterschiedliche Entscheidungen testen.
- [ ] Handel und AHK-Kontensystem testen.
- [ ] Inventar und Kampf testen.
- [ ] Beide Speicherplätze testen.
- [ ] Erkannte Fehler in PROJECT_TESTING.md dokumentieren.

### 2 · Automatisierte Tests ergänzen

- [ ] Geeignete unabhängig testbare Spielregeln identifizieren.
- [ ] Die aktuellen WBS-Anforderungen zu Unit Tests berücksichtigen.
- [ ] Die verwendete Testbibliothek passend zum Unterricht auswählen.
- [ ] Tests für wichtige Finanzberechnungen schreiben.
- [ ] Tests für ungültige Transaktionen schreiben.
- [ ] Tests für Inventar- und Charakterwerte schreiben.
- [ ] Weitere Tests anhand tatsächlicher Fehler ergänzen.

#### 🧱 DAFÜR BRAUCHST DU

Ein Unit Test überprüft eine einzelne abgegrenzte Funktion oder Verhaltensregel.

Typischer Aufbau:

```text
Arrange
    Testdaten vorbereiten.

Act
    Die zu prüfende Aktion ausführen.

Assert
    Erwartetes und tatsächliches Ergebnis vergleichen.
```

Die konkrete Testsyntax richtet sich nach dem im Unterricht verwendeten Framework.

```bash
dotnet test
```

Führt die Tests eines entsprechend eingerichteten .NET-Testprojekts aus.

Tests dürfen bereits während früherer Stages ergänzt werden. Sie müssen nicht bis zum Feinschliff warten.

### 3 · Fehler und Verständlichkeit verbessern

- [ ] Reproduzierbare Fehler einzeln untersuchen.
- [ ] Unverständliche Fehlermeldungen verbessern.
- [ ] Unnötige Wiederholungen im eigenen Code erkennen.
- [ ] Verständliche Verbesserungen vornehmen.
- [ ] Nach Änderungen erneut testen.
- [ ] Funktionierenden Code nicht ohne konkreten Grund umschreiben.

### 4 · Visuellen Feinschliff durchführen

- [ ] Farben und Kontraste überprüfen.
- [ ] Rahmen und Abstände vereinheitlichen.
- [ ] Menüauswahl gut sichtbar gestalten.
- [ ] Dialoge und Spielchronik lesbar halten.
- [ ] Inventar, Handel und AHK optisch abstimmen.
- [ ] Kleine Terminalfenster testen.
- [ ] Atmosphäre durch passende kleine Details ergänzen.

### 5 · Requirements überprüfen

- [ ] Die Requirements einzeln mit dem tatsächlichen Spielstand vergleichen.
- [ ] Abgeschlossene Implementierungen korrekt markieren.
- [ ] Nur tatsächlich geprüfte Anforderungen als Passed markieren.
- [ ] Die relevanten WBS-Originalanforderungen überprüfen.
- [ ] Optional gebliebene Stretch Goals getrennt behandeln.

### 6 · Dokumentation und Präsentation vorbereiten

- [ ] README.md auf den tatsächlichen Spielumfang abstimmen.
- [ ] Startanleitung ergänzen.
- [ ] Verwendete Technologien beschreiben.
- [ ] Einen kurzen Überblick über das eigene Lernprojekt geben.
- [ ] Die private Learning Library vom öffentlichen Repository getrennt halten.
- [ ] Geeignete Screenshots der Anwendung erstellen.
- [ ] Einen verständlichen Präsentationsablauf vorbereiten.
- [ ] Den stabilen Entwicklungsstand über Git sichern.

## ✅ FERTIG, WENN

- [ ] Das Spiel als zusammenhängendes Abenteuer funktioniert.
- [ ] Die verpflichtenden Anforderungen überprüft wurden.
- [ ] Bekannte kritische Fehler behoben sind.
- [ ] Das Spiel verständlich gestartet und bedient werden kann.
- [ ] Das öffentliche Repository den tatsächlichen Projektstand nachvollziehbar zeigt.
- [ ] Ich meinen eigenen Code erklären kann.
- [ ] Ich weiß, was ich bei der Entwicklung gelernt habe.
- [ ] Ich Spaß daran habe, mein eigenes RPG zu spielen.

---

<!--
WEITERE STAGES

Für jede weitere Stage denselben Aufbau verwenden:

# STAGE XX · Name

## 🎯 ZIEL

## 🔨 BAUEN

### 1 · Bauschritt
- [ ] konkrete Aufgabe

#### 🧱 DAFÜR BRAUCHST DU
generische Syntax / Technik + kurze Erklärung

### 2 · Bauschritt
...

## ✅ FERTIG, WENN
- [ ] konkret prüfbares Ergebnis


KAT-REGELN FÜR DEN BAUPLAN

- Die BUILD ROUTE oben bleibt als schnelle Gesamtübersicht erhalten.
- Der Guide wird von oben nach unten benutzt. Seine Reihenfolge soll deshalb der echten Bearbeitungsreihenfolge entsprechen.
- Erst steht, WAS ich konkret bauen soll. Direkt danach kommt, WAS ich dafür technisch brauchen könnte.
- CODE-BAUSTEINE sind generische Lernmuster, keine fertigen Lösungen für das aktuelle Projekt.
- Nicht jeder Bauschritt braucht zwingend einen Code-Baustein.
- Planungslücken sind erlaubt. Wenn das echte Bauen einen fehlenden Schritt zeigt, darf der Bauplan angepasst werden.
- Der Bauplan ist eine Route, kein Vertrag.
-->

---

> 👻 Part of **KAT · DEV TOOLS** · katcoded.de  
> See `DEV_TOOLS_README.md` for information about this toolkit.
