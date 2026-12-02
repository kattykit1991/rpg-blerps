# 🎮 PROJECT STATE

<!-- KAT · DEV TOOLS | Vorlagen-Release: v1.0.0 | 2026-11-03 -->

> Mein Savegame für dieses Projekt.
> Wenn ich nach einer Pause zurückkomme, soll ich hier schnell sehen:
> **Wo bin ich? Was funktioniert schon? Was ist offen? Was kommt als Nächstes?**

---

**Letzter Savepoint: 02.12.2026 · WBS-Kurswoche 29**

---

## 🎯 CURRENT GOAL

**Woran arbeite ich gerade?**

<!--
Das aktuelle Ziel / die aktuelle Stage.
Nicht die komplette Projektvision – dafür gibt es PROJECT_START.md.
-->

- STAGE 02 · Hauptmenü wurde technisch abgeschlossen und erfolgreich manuell getestet.
- Die abschließende Projektdokumentation wurde aktualisiert.
- Das fertige Hauptmenü committen, pushen und per Pull Request in main übernehmen.
- Anschließend STAGE 03 · Charaktererstellung beginnen.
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

**Status: Technisch abgeschlossen und erfolgreich manuell getestet.**

Aktuelle Entwicklungsdatei: `UI/MainMenu.cs`

Implementierte Funktionen:

- Farbiger Titelbildschirm.
- Begrüßung in Aeth'Veara.
- Drei Menüoptionen: Neues Spiel, Weiterspielen und Spiel beenden.
- String-Array für die Menüoptionen.
- Auswahlvariable selectedIndex.
- Darstellung des Auswahlpfeils mittels for-Schleife und if/else.
- Wiederholte Menüanzeige mittels while-Schleife.
- Navigation mit den Pfeiltasten.
- Begrenzung der Auswahl auf gültige Array-Indizes.
- Bestätigung der ausgewählten Menüoption mittels Enter.
- Unterscheidung der Menüaktionen mittels switch.
- Vorläufige Anzeige für die Charaktererstellung.
- Vorläufige Anzeige für das Laden eines Spielstands.
- Rückkehr ins Hauptmenü nach beiden vorläufigen Anzeigen.
- Reguläres Beenden über die Menüoption Spiel beenden.
- Beenden über Escape.
- Nummerierte Codeabschnitte und persönliche KATCOMMENTS™.

### Erfolgreiche manuelle Menütests

Am 02.12.2026 wurden sämtliche vorgesehenen Menüfunktionen erfolgreich ausprobiert.

- [x] Hauptmenü wird korrekt angezeigt.
- [x] Navigation mit der Pfeiltaste nach oben funktioniert.
- [x] Navigation mit der Pfeiltaste nach unten funktioniert.
- [x] Die Auswahl bleibt am obersten Eintrag stehen.
- [x] Die Auswahl bleibt am untersten Eintrag stehen.
- [x] Enter wird korrekt erkannt.
- [x] Neues Spiel öffnet die vorgesehene Platzhalteranzeige.
- [x] Weiterspielen öffnet die vorgesehene Platzhalteranzeige.
- [x] Beide Platzhalter ermöglichen die Rückkehr ins Hauptmenü.
- [x] Spiel beenden beendet das Programm.
- [x] Escape beendet das Programm.
- [x] Andere Tasten verursachen keine Fehler.

Bei diesen manuellen Tests wurden keine technischen Fehler festgestellt.

Die tatsächliche Charaktererstellung und das Laden von Spielständen sind bewusst noch nicht implementiert. Diese Funktionen gehören zu ihren jeweiligen Entwicklungsstages.

Die Platzhalter erfüllen die vorgesehenen Anforderungen von STAGE 02.

Die bisherigen auskommentierten Testanweisungen bleiben als nachvollziehbare Lern- und Entwicklungsreferenz erhalten.

Die manuellen Testergebnisse wurden in PROJECT_TESTING.md dokumentiert.

Relevante Test-IDs:

- T009–T015
- T043–T044

Für das Hauptmenü wurden bisher keine automatisierten Unit Tests implementiert.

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
- Das Hauptmenü wurde am 02.12.2026 technisch fertiggestellt und erfolgreich manuell getestet.
- Die zugehörige Projektdokumentation wurde aktualisiert.
- Der abschließende Commit und Push des vollständigen Hauptmenüs stehen noch aus.
- Der Pull Request für das Hauptmenü wurde noch nicht erstellt.
- Der main-Branch bleibt bis zur Übernahme des abgeschlossenen Features unverändert.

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
- STAGE 02 wurde im Build Guide vollständig abgehakt.
- PROJECT_STATE.md enthält den aktuellen Wiedereinstiegsstand vom 02.12.2026.
- Die erfolgreichen manuellen Menütests wurden in PROJECT_TESTING.md übernommen.
- PROJECT_REQUIREMENTS.md wurde auf erforderliche Statusaktualisierungen überprüft und aktualisiert.

Aktualisierte Anforderungsstände:

| Requirement | Implementation | Review       |
| ----------- | -------------- | ------------ |
| UI001       | Done           | Passed       |
| UI002       | In Progress    | Not Reviewed |
| UI005       | In Progress    | Not Reviewed |

UI002 und UI005 wurden bisher nur teilweise durch das Hauptmenü umgesetzt. Die vollständige Umsetzung erfolgt gemeinsam mit den weiteren Spielmechaniken.

### Learning Library

Die private Learning Library befindet sich weiterhin unter:

`docs/learning/`

Sie enthält 23 dokumentierte Lernpakete:

- 21 C#-Übungen, davon CSH-20 als optionale Übung.
- 2 Solo-Projekte.

Die Learning Library enthält strukturierte LMS-Digests, EAvA-Adaptionen, technische Anforderungen, Lernziele, Fortschrittsübersichten und Anforderungsverfolgung.

Am 02.12.2026 wurden die beiden neuen Lernpakete CSH-20 und CSH-21 ergänzt.

Die folgenden Übersichten wurden entsprechend aktualisiert:

- README.md
- LEARNING_MAP.md
- LEARNING_PROGRESS.md
- REQUIREMENT_TRACEABILITY.md

Der Ausschluss der Learning Library durch `.gitignore` wurde überprüft.

Die Überprüfung mit `git ls-files` ergab außerdem, dass die Learning Library und CODEX_HANDOFF.md nicht von Git getrackt werden.

Die dokumentierten Implementierungsstände älterer Lernpakete können teilweise noch den vorherigen Entwicklungsstand beschreiben und müssen vor einer erneuten Verwendung überprüft werden.

### Neue WBS-Lernaufgaben

Am 01.12.2026 wurden weitere Aufgaben bereitgestellt und besprochen.

Am 02.12.2026 wurden beide Aufgaben anhand der vollständigen englischen Originalaufgaben in die private Learning Library aufgenommen.

**CSH-20 · Generics and Constraints**

- Optionale Übung.
- Generische Klassen und Methoden.
- Generische Repository-Klasse mit Constraints.
- Generische Pair-Klasse und positional Record.
- Generische Swap-Methode mit ref.
- Generische FindMax-Methode mit IComparable<T>.
- Mögliche EAvA-Adaption: Generic Game Repositories & Utilities.
- Lernstatus: Introduced.
- Implementierung: Not started.
- EAvA-Integration: Noch nicht entschieden.

**CSH-21 · Async/Await**

- Reguläre Übung.
- Asynchrone Methoden und Task<T>.
- Vergleich sequenzieller und nebenläufiger asynchroner Operationen.
- Task.WhenAll.
- Zeitmessung mit Stopwatch.
- Asynchrone Fehlerbehandlung.
- Optionaler Console Spinner.
- Mögliche EAvA-Adaption: Asynchronous Game Data Loading.
- Lernstatus: Introduced.
- Implementierung: Not started.
- EAvA-Integration: Noch nicht entschieden.

Für beide Aufgaben existieren ein LMS-Digest und eine separate EAvA-Adaptionsdatei.

Die möglichen Adaptionen sind vorläufige Lernmöglichkeiten und keine bestätigten neuen Spielanforderungen.

Die abschließende Adaptionsprüfung und die Implementierungsprüfung stehen noch aus.

Die mögliche Integration der jeweiligen Lernkonzepte wird erst bei passenden Spielmechaniken konkret geplant.

Es werden keine künstlichen Spielbereiche ausschließlich zur Demonstration dieser Konzepte entwickelt.

### Aktueller WBS-Kontext

- Kurswoche 29.
- Aktuelles Wochenprojekt: SOLO-02 · Budget Tracker.
- Renke hat der Integration des Budget Trackers in RPG Blerps zugestimmt.
- Die vorgesehene EAvA-Adaption ist das AHK Adventurer Ledger.
- Das öffentliche GitHub-Repository soll im vorgesehenen Slack-Kanal geteilt werden.
- Kleine Entwicklungsschritte sollen regelmäßig committed und gepusht werden.
- Der main-Branch ist geschützt.
- Die vollständige Abgabefrist ist noch nicht bekannt.

Aktuelle Unterrichtsthemen der Kurswoche:

- Dienstag: Generics und Async/Await.
- Mittwoch: Unit Tests.
- Donnerstag: REST, Minimal API und Endpoints.
- Freitag: Dependency Injection und Minimal Blog API.

Die neuen Lernkonzepte werden bei passenden Entwicklungsschritten berücksichtigt, ohne den aktuellen Projektumfang unnötig zu erweitern.

---

## ➡️ NEXT STEP

**Was mache ich als Nächstes?**

<!--
Möglichst konkret, damit Future-Kat nicht erst wieder herausfinden muss,
wo sie anfangen wollte.
-->

### STAGE 02 · Hauptmenü abschließen

Weiterarbeiten auf dem bestehenden Branch:

`feature/main-menu`

Es ist kein neuer Feature-Branch erforderlich.

Die Implementierung des Hauptmenüs ist abgeschlossen.

Es sind keine weiteren funktionalen Änderungen am Hauptmenü erforderlich, um STAGE 02 abzuschließen.

Abschlusscheckliste:

- [x] Sämtliche Menüoptionen ausprobieren.
- [x] Navigation nach oben und unten überprüfen.
- [x] Verhalten an den Auswahlgrenzen überprüfen.
- [x] Bestätigung mittels Enter überprüfen.
- [x] Rückkehr aus den Platzhalteranzeigen überprüfen.
- [x] Reguläres Beenden des Menüs überprüfen.
- [x] Beenden mittels Escape überprüfen.
- [x] Verhalten bei anderen Tasteneingaben überprüfen.
- [x] PROJECT_BUILD_GUIDE.md aktualisieren.
- [x] PROJECT_STATE.md aktualisieren.
- [x] PROJECT_TESTING.md aktualisieren.
- [x] PROJECT_REQUIREMENTS.md auf erforderliche Statusaktualisierungen überprüfen.
- [x] CSH-20 und CSH-21 in die private Learning Library aufnehmen.
- [x] Übersichten der privaten Learning Library aktualisieren.
- [ ] Git-Status überprüfen.
- [ ] Abschließende Änderungen committen.
- [ ] Änderungen pushen.
- [ ] Pull Request von feature/main-menu nach main erstellen.
- [ ] Das abgeschlossene Feature in main übernehmen.
- [ ] Den lokalen main-Branch aktualisieren.

### Danach: STAGE 03 · Charaktererstellung

Die Charaktererstellung wird auf einem eigenen Feature-Branch entwickelt.

Vor der Implementierung wird der vollständige Zusammenhang der Charaktererstellung betrachtet:

- Welche Informationen benötigt ein Spielercharakter?
- Welche Auswahlmöglichkeiten erhält der Spieler?
- Welche Daten müssen gespeichert werden?
- Welche Dateien und Codeabschnitte werden dafür benötigt?
- Wie wird die Charaktererstellung mit dem bestehenden Hauptmenü verbunden?

Anschließend erfolgt die eigenständige Implementierung in kleinen, nachvollziehbaren Bauschritten.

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

- Für den aktuellen aktiven Menüstand sind nach den erfolgreichen manuellen Tests keine technischen Fehler bekannt.
- Charaktererstellung und Spielstandladen sind bewusst noch nicht implementiert und stellen keine Fehler des Hauptmenüs dar.
- Historische Testergebnisse sind entsprechend gekennzeichnet und gelten nicht für das neue aktive Spiel.
- Die Learning Library wurde noch nicht vollständig mit sämtlichen ursprünglichen WBS-Aufgabenstellungen abgeglichen.
- Die dokumentierten Implementierungsstände älterer Lernpakete müssen vom neuen aktiven Projektstand unterschieden werden.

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
- Historische Testkommentare im Hauptmenü bei Bedarf deutlicher als frühere Entwicklungsstände kennzeichnen.

Die auskommentierten Testanweisungen dürfen als Lernreferenz erhalten bleiben.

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

Die Aufnahme einer neuen Übung in die Learning Library bedeutet nicht, dass diese sofort im Spiel implementiert werden muss.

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
