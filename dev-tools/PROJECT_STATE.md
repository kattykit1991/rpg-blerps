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

- STAGE 02 · Hauptmenü fertigstellen.
- Die bereits funktionierende Pfeiltastennavigation um die Bestätigung mit Enter ergänzen.
- Die Menüaktionen vorbereiten und das Hauptmenü vollständig testen.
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
- STAGE 01 wurde abgeschlossen.
- Die bisherige umfangreiche automatische Implementierung befindet sich nicht mehr im aktiven Anwendungscode.
- RpgBlerps.csproj verwendet weiterhin .NET 10.
- Nullable Reference Types und Implicit Usings sind aktiviert.
- Program.cs dient als Einstiegspunkt und ruft MainMenu.Show() auf.

### STAGE 02 · Hauptmenü

Aktuelle Entwicklungsdatei: `UI/MainMenu.cs`

Bereits implementiert:

- Farbiger Titelbildschirm.
- Begrüßung in Aeth'Veara.
- Drei Menüoptionen: Neues Spiel, Weiterspielen und Spiel beenden.
- String-Array für die Menüoptionen.
- Auswahlvariable selectedIndex.
- Darstellung des Auswahlpfeils mittels for-Schleife und if/else.
- Wiederholte Menüanzeige mittels while-Schleife.
- Navigation mit den Pfeiltasten.
- Begrenzung der Auswahl auf gültige Array-Indizes.
- Vorläufiges Beenden mit Escape.
- Nummerierte Codeabschnitte und persönliche KATCOMMENTS™.

Das Menü wurde erfolgreich gestartet und die Navigation ausprobiert.

Noch offen:

- Auswahl mit Enter bestätigen.
- Menüaktionen mittels switch ausführen.
- Vorläufige Aktionen für noch nicht verfügbare Spielfunktionen.
- Reguläres Beenden über die entsprechende Menüoption.
- Vollständige Prüfung der Menüfunktionen und Auswahlgrenzen.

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
- Aktueller Arbeitsbranch: `feature/main-menu`
- Der Clean Restart wurde erfolgreich per Pull Request in main übernommen.
- Der lokale main-Branch wurde anschließend aktualisiert.
- Branch Protection für main wurde eingerichtet.
- Änderungen an main erfolgen über Pull Requests.
- Eine zusätzliche Freigabe durch andere Personen ist nicht erforderlich.
- Zukünftige Features werden auf eigenen Feature-Branches entwickelt.
- Der erste Entwicklungsstand des Hauptmenüs wurde committed und erfolgreich gepusht.
- Commit-Nachricht: `feat: add main menu with keyboard navigation`
- Der lokale Feature-Branch trackt `origin/feature/main-menu`.
- Für zukünftige Pushes auf diesem Branch genügt `git push`.
- Der Pull Request für das Hauptmenü wird bewusst erst nach dessen vollständiger Fertigstellung und Prüfung erstellt.
- Der main-Branch bleibt bis dahin unverändert.

Historische Referenzen:

- Commit `15eb954`: Ursprünglicher C#-Port des Abenteuers.
- Tag `archive/arena-pre-restart`: Historischer Arena-Stand.

### KAT DEV TOOLS

- AGENTS.md wurde auf die universelle Master-Vorlage zurückgeführt.
- PROJECT_START.md beschreibt den neuen Projektansatz.
- PROJECT_REQUIREMENTS.md enthält die gemeinsam festgelegten Anforderungen an RPG Blerps.
- PROJECT_BUILD_GUIDE.md enthält eine vollständige Entwicklungsroute mit 14 Stages, konkreten Bauschritten und generischen C#-Lernbausteinen.
- PROJECT_TESTING.md wurde an den Clean Restart angepasst.
- README.md wurde aktualisiert.
- Die überarbeiteten Dev Tools wurden committed, gepusht und in main übernommen.
- Der Build Guide wird während der Entwicklung entsprechend dem tatsächlichen Fortschritt gepflegt.
- Die ersten Fortschrittsänderungen am Build Guide wurden gemeinsam mit der Hauptmenünavigation committed und gepusht.
- PROJECT_STATE.md enthält den aktuellen Wiedereinstiegsstand.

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
- Der main-Branch ist geschützt.
- Die vollständige Abgabefrist ist noch nicht bekannt.

---

## ➡️ NEXT STEP

**Was mache ich als Nächstes?**

<!--
Möglichst konkret, damit Future-Kat nicht erst wieder herausfinden muss,
wo sie anfangen wollte.
-->

### STAGE 02 · Hauptmenü fertigstellen

Weiterarbeiten auf dem bestehenden Branch:

`feature/main-menu`

Es ist kein neuer Feature-Branch erforderlich.

Aktuelle Entwicklungsdatei:

`UI/MainMenu.cs`

Nächster konkreter Bauschritt:

Abschnitt 7 · MENU ACTIONS innerhalb der bestehenden while-Schleife ergänzen.

- Enter mittels ConsoleKey.Enter erkennen.
- Mit switch (selectedIndex) zwischen den drei Menüaktionen unterscheiden.
- Für Neues Spiel und Weiterspielen vorläufige Aktionen vorsehen.
- Bei Spiel beenden menuRunning auf false setzen.

Die vollständige Charaktererstellung und das Laden von Spielständen werden erst in ihren jeweiligen Entwicklungsstages umgesetzt.

Die bereits funktionierende Menüanzeige und Pfeiltastennavigation müssen für diesen Bauschritt nicht umgebaut werden.

Die bestehende KATCOMMENTS™-Struktur bleibt erhalten.

### STAGE 02 abschließen

- Sämtliche Menüoptionen ausprobieren.
- Navigation nach oben und unten überprüfen.
- Verhalten an den Auswahlgrenzen überprüfen.
- Bestätigung mittels Enter überprüfen.
- Reguläres Beenden des Menüs überprüfen.
- Requirements, Build Guide und Testing-Dokumentation entsprechend dem tatsächlichen Ergebnis aktualisieren.
- Änderungen committen und pushen.
- Erst nach Fertigstellung und Prüfung des Hauptmenüs einen Pull Request erstellen.
- Das abgeschlossene Feature in main übernehmen.
- Den lokalen main-Branch aktualisieren.

### Danach: STAGE 03 · Charaktererstellung

Die Charaktererstellung wird auf einem eigenen Feature-Branch entwickelt.

STAGE 04 · AHK Adventurer Ledger behält aufgrund des aktuellen WBS-Wochenprojekts besondere Priorität.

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

- Für den bisherigen Menüstand sind derzeit keine technischen Fehler bekannt.
- Die Enter-Auswahl ist noch nicht implementiert.
- Die vollständige systematische Prüfung des Hauptmenüs steht noch aus.
- Historische Testergebnisse sind entsprechend gekennzeichnet und gelten nicht für das neue aktive Spiel.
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

### Persönliche Codeorganisation und KATCOMMENTS™

Für die weitere Entwicklung wird der persönliche KATCOMMENTS™-Standard v0.2 verwendet.

Die eigene Codeorganisation ist ein wichtiger Bestandteil des Lernprozesses und soll nicht zugunsten einer fremden, weniger verständlichen Arbeitsweise aufgegeben werden.

Der Code darf innerhalb der gültigen C#-Sprachregeln so organisiert werden, wie er für Kat verständlich und gut navigierbar ist.

Wichtige Bestandteile:

- Nummerierte und deutlich erkennbare Codeabschnitte.
- Variablen möglichst übersichtlich am Anfang ihres jeweiligen Gültigkeitsbereichs.
- Logisch gruppierte Methoden und zusammengehörige Anweisungen.
- Persönliche Kommentare direkt am relevanten Code.
- Kommentare oberhalb komplexerer Logik.
- Kleine technische Spickzettel für neue oder schwierige Konzepte.
- Verständlichkeit vor unnötiger Kürze.
- Natürlicher Humor und English-to-Kat-Erklärungen.

Die bestehenden persönlichen KATCOMMENTS™-Regeln sind maßgeblich.

### Vorgehensweise bei neuen Spielmechaniken

Vor Beginn eines neuen Bauschritts soll der Gesamtzusammenhang verständlich sein.

Die bevorzugte Reihenfolge lautet:

1. Verstehen, was die fertige Spielmechanik leisten soll.
2. Verstehen, welche Bestandteile dafür benötigt werden.
3. Bestimmen, in welche Dateien und Codeabschnitte diese Bestandteile gehören.
4. Die einzelnen Bestandteile selbst programmieren.
5. Zusammengehörige Funktionen sinnvoll testen.
6. Den erreichten Fortschritt dokumentieren und sichern.

Kleine Bauschritte sollen aufeinander aufbauen und keine vermeidbare Doppelarbeit verursachen.

Der vollständige Zusammenhang darf vorab erklärt werden, ohne die gesamte Implementierung vorwegzunehmen.

Bekannte Dateiverantwortlichkeiten werden möglichst von Anfang an sinnvoll getrennt.

Keine unnötigen Refactorings, keine ungefragten Logikänderungen und keine künstliche Verkomplizierung des Codes.

Bei reinen Kommentar- oder Formatierungsaufgaben bleibt die vorhandene Programmlogik unverändert.

Der Code soll auch nach einer längeren Pause verständlich und leicht navigierbar sein.

Kat programmiert selbst. Unterstützende Agenten erklären, begleiten, helfen bei Fehlern und liefern bei Bedarf verständliche Syntaxbeispiele.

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

### Git-Workflow

Kleine, nachvollziehbare Entwicklungsschritte dürfen einzeln committed und gepusht werden.

Ein Feature-Branch kann mehrere Zwischenstände und Commits enthalten.

Ein Pull Request wird nicht nach jedem einzelnen Commit erstellt, sondern für RPG Blerps bewusst erst dann, wenn das zugehörige Feature vollständig umgesetzt und ausreichend geprüft wurde.

Dadurch bleiben Zwischenstände auf GitHub gesichert, während main einen stabilen Entwicklungsstand enthält.

Agenten führen keine eigenständigen Commits, Pushes, Merges oder Resets durch.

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
