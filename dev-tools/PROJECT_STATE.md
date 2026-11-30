# 🎮 PROJECT STATE

<!-- KAT · DEV TOOLS | Vorlagen-Release: v1.0.0 | 2026-11-03 -->

> Mein Savegame für dieses Projekt.
> Wenn ich nach einer Pause zurückkomme, soll ich hier schnell sehen:
> **Wo bin ich? Was funktioniert schon? Was ist offen? Was kommt als Nächstes?**

---

**Letzter Savepoint: 30.11.2026 · WBS-Kurswoche 29**

---

## 🎯 CURRENT GOAL

**Woran arbeite ich gerade?**

<!--
Das aktuelle Ziel / die aktuelle Stage.
Nicht die komplette Projektvision – dafür gibt es PROJECT_START.md.
-->

- STAGE 01 · Projektgrundlage abschließen.
- Die KAT DEV TOOLS an den Clean Restart vom 30.11.2026 anpassen.
- Eine stabile Git-Grundlage für die zukünftige Entwicklung über Feature-Branches schaffen.
- Anschließend mit STAGE 02 · Hauptmenü beginnen.
- STAGE 04 · AHK Adventurer Ledger besitzt besondere Priorität, da der Budget Tracker das aktuelle WBS-Wochenprojekt ist.

---

## 📍 CURRENT STATE

**Was funktioniert bereits? Was ist nachweislich fertig oder getestet?**

<!--
Darf ausführlich sein. Genau das macht den Savepoint später nützlich.

Beschreibe den relevanten Projektstand, nicht jede einzelne Implementierungszeile.
Konkrete technische Details nur dann hier festhalten, wenn sie für das Verständnis
des aktuellen Zustands wirklich wichtig sind.
-->

### Aktive Projektgrundlage

- RPG Blerps wurde am 30.11.2026 bewusst auf eine minimale C#-Projektgrundlage zurückgeführt.
- Die bisherige umfangreiche automatische Implementierung befindet sich nicht mehr im aktiven Anwendungscode.
- Die aktive Program.cs enthält aktuell ausschließlich:

  `Console.WriteLine("Willkommen in Eklésia!");`

- RpgBlerps.csproj verwendet weiterhin .NET 10.
- Nullable Reference Types und Implicit Usings sind aktiviert.
- `dotnet build` wurde erfolgreich ausgeführt.
- `dotnet run` wurde erfolgreich ausgeführt und zeigt die erwartete Begrüßung an.
- Aktuell sind noch keine neuen Spielmechaniken implementiert.

### Gesicherte Entwicklungsstände

Der vorherige Entwicklungsstand wurde vollständig gesichert, bevor der aktive Code ausgelagert wurde.

Lokale Sicherungsordner neben dem aktiven Projekt:

- `09_EAvA-RPG-Blerps_BACKUP_2026-11-30/`
  - Vollständige Sicherung des vorherigen Projekts.
  - Enthält auch die Git-Historie, private Dokumentation und ungetrackte Dateien.
  - Die Projektinhalte wurden mit dem Original verglichen.
  - Der Git-Status der Sicherung wurde überprüft.

- `RPG-Blerps_Code-Referenz/`
  - Ausgelagerter bisheriger C#-Anwendungscode.
  - Enthält das ursprüngliche Abenteuer, Modelle, Hilfsmethoden, Spielwelt, Gildenfunktionen und beide technischen Prototypen.
  - Dient als leicht zugängliches Nachschlagewerk.

Die gesicherten Implementierungen sind Referenzen und nicht Teil des aktuell ausgeführten Spiels.

### Technische Prototypen

**Prototype 001 · ASCII Movement Lab**

- Gesichert und weiterhin als technische Referenz verfügbar.
- Enthält Kartenbewegung, Kollisionen und grundlegende Interaktionen.

**Prototype 002 · Eklésia Visual Lab**

- Gesichert und weiterhin als visuelle und technische Referenz verfügbar.
- Bestätigte visuelle Zielrichtung für RPG Blerps.
- Enthält eine farbige Terminalkarte, Charakterübersicht, PLÖPP, Spielchronik und eine kompakte Darstellung.
- Relevante Referenzdateien:
  - VisualLab.cs
  - LabWorld.cs
  - LabRenderer.cs
- Die Beispieldaten und Karteninhalte des Prototyps sind nicht automatisch verbindlicher EAvA-Canon.

Die grafische Terminaloberfläche wird zukünftig schrittweise gemeinsam mit den Spielmechaniken entwickelt.

### Git und GitHub

- Repository: `kattykit1991/rpg-blerps`
- Aktueller Arbeitsbranch: `feature/clean-restart`
- Der minimale Clean Restart wurde committed und auf GitHub gepusht.
- Der vorherige Commit `15eb954` enthält den ursprünglichen C#-Port des Abenteuers.
- Der Tag `archive/arena-pre-restart` markiert den historischen Arena-Stand.
- Der Schutz von `main` muss noch überprüft werden.
- Der Clean-Restart-Branch wurde noch nicht in `main` übernommen.
- Zukünftige Features sollen auf eigenen Feature-Branches entwickelt werden.
- Die aktuelle Überarbeitung der Dev Tools ist noch nicht committed.

### KAT DEV TOOLS

- AGENTS.md wurde auf die universelle Master-Vorlage zurückgeführt.
- PROJECT_START.md beschreibt den neuen Projektansatz.
- PROJECT_REQUIREMENTS.md enthält die gemeinsam festgelegten Anforderungen an RPG Blerps.
- PROJECT_BUILD_GUIDE.md enthält eine vollständige Entwicklungsroute mit 14 Stages, konkreten Bauschritten und generischen C#-Lernbausteinen.
- PROJECT_STATE.md wird mit diesem Savepoint aktualisiert.
- PROJECT_TESTING.md und README.md müssen noch an den Neustart angepasst werden.

### Learning Library

Die private Learning Library befindet sich weiterhin unter:

`docs/learning/`

Sie enthält 21 dokumentierte Lernpakete:

- 19 reguläre C#-Übungen.
- 2 Solo-Projekte.

Die Learning Library enthält strukturierte LMS-Digests, EAvA-Adaptionen, technische Anforderungen, Lernziele, Fortschrittsübersichten und Anforderungsverfolgung.

Der Ausschluss der Learning Library durch `.gitignore` wurde überprüft.

Die Überprüfung mit `git ls-files` ergab außerdem, dass die Learning Library und CODEX_HANDOFF.md nicht von Git getrackt werden.

Die dokumentierten Implementierungsstände können teilweise noch den vorherigen Entwicklungsstand beschreiben und müssen vor einer erneuten Verwendung überprüft werden.

### Aktueller WBS-Kontext

- Kurswoche 29.
- Aktuelles Wochenprojekt: SOLO-02 · Budget Tracker.
- Renke hat der Integration des Budget Trackers in RPG Blerps zugestimmt.
- Die vorgesehene EAvA-Adaption ist das AHK Adventurer Ledger.
- Das öffentliche GitHub-Repository soll im vorgesehenen Slack-Kanal geteilt werden.
- Kleine Entwicklungsschritte sollen regelmäßig committed und gepusht werden.
- Der main-Branch soll geschützt sein.
- Die vollständige Abgabefrist ist noch nicht bekannt.

---

## ➡️ NEXT STEP

**Was mache ich als Nächstes?**

<!--
Möglichst konkret, damit Future-Kat nicht erst wieder herausfinden muss,
wo sie anfangen wollte.
-->

### STAGE 01 abschließen

- PROJECT_TESTING.md an den aktuellen Neustart anpassen.
- README.md aktualisieren.
- Die Änderungen an den Dev Tools überprüfen, committen und pushen.
- Branch Protection für main überprüfen.
- Den Clean-Restart-Branch per Pull Request in main übernehmen.

### Danach: STAGE 02 · Hauptmenü

- Einen neuen Feature-Branch auf Grundlage des stabilen main-Branches erstellen.
- Mit Bauschritt 1 aus dem Build Guide beginnen.
- Den Titelbildschirm selbst entwickeln.
- Schrittweise ein interaktives, tastaturgesteuertes Hauptmenü aufbauen.

Die konkrete Bauroute und die benötigten generischen Syntaxbeispiele stehen in:

[PROJECT_BUILD_GUIDE.md](PROJECT_BUILD_GUIDE.md)

---

## 🐛 KNOWN PROBLEMS

**Was funktioniert noch nicht richtig oder verhält sich komisch?**

<!--
Nur bekannte, aktuell relevante Probleme.
Technische Mikrodetails dürfen direkt im Code kommentiert oder – wenn sie nur
zwischengespeichert werden sollen – in NOTES.md geparkt werden.
-->

- Für die minimale aktive Anwendung sind derzeit keine technischen Fehler bekannt.
- Teile der bisherigen Testing-Dokumentation beschreiben noch den ausgelagerten Entwicklungsstand.
- Die Learning Library wurde noch nicht vollständig mit den ursprünglichen WBS-Aufgabenstellungen abgeglichen.
- Die dokumentierten Implementierungsstände der Learning Library müssen vom neuen aktiven Projektstand unterschieden werden.

### Offene technische Entscheidungen

Diese Punkte werden erst entschieden, wenn sie für einen konkreten Entwicklungsschritt relevant sind:

- Money-Modell aus CSH-17 gegenüber decimal Amount aus SOLO-02.
- Abgrenzung interner Geldübertragungen von tatsächlichen Einnahmen und Ausgaben.
- Gemeinsame oder getrennte Katalogmodelle.
- Wiederverwendung von JSON-, Logging- und Event-Techniken.
- Zuordnung der persistenten Finanzdaten zu den beiden zukünftigen Spielständen.

Es besteht aktuell kein Bedarf, sämtliche Architekturfragen vorab zu lösen.

---

## 🐇 PARKED SIDEQUESTS

**Was möchte ich vielleicht machen, aber NICHT jetzt?**

<!--
Hier dürfen die „OH UND MAN KÖNNTE NOCH—“-Blerps sicher geparkt werden,
ohne den aktuellen Build zu entführen.
-->

- PLÖPP könnte nach einer bestimmten Anzahl erfolgreicher Bewegungsschritte gelegentlich einen kleinen Gegenstand oder eine Münze finden.
  - Optionales Stretch Goal STRETCH001.
  - Möglicher Startwert: 20 Schritte.
- Eine eigenständige Kampfarena als spätere Erweiterung.
- Godot als späterer Lernschritt zur technischen Vorbereitung auf Pulse of Athera.
- Weitere Spielorte und Abenteuer außerhalb des aktuellen Eklésia-Scopes.

Diese Ideen sind keine aktuellen Entwicklungsaufgaben.

---

## 🧹 CLEANUP LATER

**Was funktioniert, sollte aber später noch aufgeräumt oder verbessert werden?**

<!--
Kein Grund, den aktuellen Flow zu unterbrechen.
Hier landet technischer oder struktureller Cleanup, der gerade nicht wichtig genug ist.
-->

- Veraltete Implementierungsbelege und Fortschrittsangaben in der privaten Learning Library an den Clean Restart anpassen.
- Den privaten CODEX_HANDOFF.md bei einer späteren Verwendung aktualisieren.
- Die temporäre rpgblerps_ordnerstruktur.txt bei Bedarf archivieren oder entfernen.
- Markdown-Sprunglinks im neuen Build Guide in der verwendeten Preview überprüfen.

Es sind derzeit keine aktiven Code-Refactorings erforderlich.

---

## 🧠 IMPORTANT CONTEXT

**Was darf Future-Kat beim Wiedereinstieg auf keinen Fall vergessen?**

<!--
Entscheidungen, wichtige Zusammenhänge oder Kontext, der nicht offensichtlich
aus dem aktuellen Code hervorgeht.

Nicht jedes technische Detail konservieren:
- Gehört es direkt zu einer Codestelle? → eher Code-Kommentar.
- Ist es ein loser Brainblerps? → eher NOTES.md.
- Ist es wichtig, um den aktuellen Projektstand richtig zu verstehen? → hier.
-->

### Warum der Clean Restart notwendig war

Die vorherige umfangreiche automatische Implementierung erschwerte es, den eigenen Code und die verwendeten C#-Konzepte nachzuvollziehen.

RPG Blerps soll in erster Linie ein persönliches Lernprojekt bleiben.

Deshalb wurde der bisherige Code vollständig gesichert und aus dem aktiven Projekt ausgelagert.

Der Neustart ist eine bewusste Entscheidung für eigenständiges Lernen und verständliche Entwicklung.

### Grundprinzip

**Wir entwickeln ein RPG und lernen dabei C#. Wir entwickeln keine Sammlung von C#-Übungen mit RPG-Dekoration.**

Die Spielmechaniken entstehen innerhalb eines zusammenhängenden Spiels.

Es werden keine isolierten Lehrhallen, künstlichen Demonstrationsbereiche oder separaten Übungsmenüs entwickelt.

Die gesicherten Implementierungen dürfen als Nachschlagewerk dienen.

### Bestätigte Spielrichtung

RPG Blerps ist ein kleines ASCII-/ANSI-Terminal-RPG mit Dungeon-Crawler-Elementen.

- Schauplatz: Eklésia und die benötigten Abenteuerbereiche.
- Abenteuergrundlage: Der Frost in Ader 4-B.
- Spielercharakter: Veari.
- Drei Abenteuerpfade aus dem ursprünglichen Python-Abenteuer.
- Kleine miteinander verbundene Karten.
- Einfache Inventar- und Ausrüstungsmechaniken.
- Geldbeutel und separates AHK-Konto.
- Rundenbasierte Kämpfe gegen jeweils einen Gegner.
- PLÖPP als niedliche Drachenbegleiterin.
- Zwei unabhängige Speicherplätze.
- Speichern an festgelegten Punkten innerhalb der Spielwelt.

Die vollständigen Anforderungen stehen in:

[PROJECT_REQUIREMENTS.md](PROJECT_REQUIREMENTS.md)

### Visuelle Entwicklung

Prototype 002 ist die bestätigte visuelle Referenz.

Die Oberfläche wächst gemeinsam mit den Spielmechaniken.

Es wird keine zusätzliche Game Engine und kein umfangreiches grafisches Fenstersystem benötigt.

Dialoge, Inventar, Handel und weitere Interaktionen sollen sich optisch in das Terminal-RPG einfügen.

Die Darstellung und die eigentliche Spiellogik sollen möglichst getrennt bleiben.

### Lernfortschritt und Kursanforderungen

Die technischen Pflichtanforderungen der WBS-Aufgaben bleiben erhalten.

Die private Learning Library dient als Werkzeugkasten und Nachschlagewerk.

Maßgeblich sind bei Unsicherheiten die tatsächlichen Originalaufgaben.

Dokumentationsstand, Implementierungsstand und persönlicher Lernfortschritt sind unterschiedliche Dinge.

Eine frühere automatische Implementierung bedeutet nicht, dass die dazugehörigen Konzepte selbst programmiert oder vollständig verstanden wurden.

Die konkrete Entwicklungsreihenfolge steht im Build Guide.

### Historische Referenzen

Der [historische Arena-Projektstand](https://github.com/kattykit1991/rpg-blerps/tree/393035e6460c1289b5e6848ea9136b02ec43c778) enthält die früheren Arena-Konzepte, Anforderungen und die damalige Bauroute.

Die ursprünglichen Abenteuerquellen und die gesicherten technischen Prototypen bleiben für die spätere Entwicklung relevant.

Fehlende Abenteuerabschnitte und Lore-Details werden nicht automatisch erfunden oder als Canon behandelt.

---

<!--
KAT-REGELN FÜR PROJECT STATE

- PROJECT_STATE ist ein SAVEGAME, kein Tagebuch.
- Die Datei darf ausführlich sein, wenn das beim Wiedereinstieg hilft.
- Sie muss nicht nach jeder kleinen Änderung aktualisiert werden.
- Gute Savepoint-Momente sind z. B.:
  - vor einer längeren Pause
  - am Ende eines Arbeitstags
  - nach einem größeren Meilenstein
  - wenn sich Ziel oder Projektstand deutlich verändert haben
- Bestehende relevante Informationen bleiben erhalten; veraltete Informationen werden aktualisiert oder entfernt.
- Keine erfundenen Fortschritte: Nur festhalten, was wirklich umgesetzt, geprüft oder bewusst entschieden wurde.
- Ein Agent darf beim Formulieren/Aktualisieren helfen, aber Kat liefert bzw. bestätigt den tatsächlichen Projektkontext.
- Start mit EINER PROJECT_STATE.md. Keine zusätzlichen BUGS-, SIDEQUESTS-, CLEANUP- oder DECISIONS-Dateien erzeugen, solange dafür kein echter Bedarf entsteht.
-->

---

> 👻 Part of **KAT · DEV TOOLS** · katcoded.de  
> See `DEV_TOOLS_README.md` for information about this toolkit.
