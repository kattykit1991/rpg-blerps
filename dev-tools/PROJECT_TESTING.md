# 🧪 PROJECT TESTING

<!-- KAT · DEV TOOLS | Vorlagen-Release: v1.0.0 | 2026-11-03 -->

> Mein Testlabor für DAS DING™.
> Hier sammle ich Tests, die ich während der Planung oder Entwicklung durchführen möchte.
> Codex hilft später beim Prüfen, Dokumentieren und Finden weiterer Testfälle.
> **Geplant ≠ Getestet ≠ Bestanden.**

---

## 🎯 PURPOSE

**Was soll getestet werden – und was funktioniert tatsächlich?**

Hier stehen alle geplanten Testfälle und ihre Ergebnisse.

Tests dürfen jederzeit ergänzt werden:

- während der Projektvorbereitung
- während der Entwicklung
- nach dem Auftreten eines Fehlers
- bei späteren Änderungen

Die Testfälle dürfen in einfacher Alltagssprache beschrieben werden.
Codex kann sie bei der Durchführung technisch präzisieren.

### Aktueller Prüfkontext

RPG Blerps wurde am 30.11.2026 auf eine minimale C#-Projektgrundlage zurückgeführt.

Testergebnisse vor diesem Clean Restart beziehen sich ausschließlich auf die früheren Implementierungen.

Sie sind keine Nachweise für funktionierende Spielmechaniken im aktuellen Projekt.

Historische Testfälle bleiben nachvollziehbar. Weiterhin relevante Tests werden vor einer erneuten Durchführung an den aktuellen Projektumfang angepasst.

Neue Testfälle entstehen passend zur Entwicklungsreihenfolge aus PROJECT_BUILD_GUIDE.md.

Die vollständigen technischen Pflichtanforderungen der eingebundenen WBS-Aufgaben werden anhand der jeweiligen Originalaufgaben geprüft.

<!--
Wenn ein Test zu einer Anforderung aus PROJECT_REQUIREMENTS.md gehört,
kann deren ID angegeben werden, z. B. FR001.

Die Anforderung nicht vollständig kopieren.
PROJECT_REQUIREMENTS.md bleibt die Quelle für die Anforderungen.
Eine Anforderung gilt durch den Testfall allein nicht als geprüft oder bestanden.
Review-Notizen dürfen bei Bedarf auf die Test-ID verweisen, statt das Ergebnis zu kopieren.

Die Platzhalterzeile unten durch echte Tests ersetzen oder entfernen.
-->

---

## 📋 TEST CASES

### 🌱 Stage 01 · Projektgrundlage

| ID   | Added by | Test                             | Expected Result                                               | Status |
| ---- | -------- | -------------------------------- | ------------------------------------------------------------- | ------ |
| T007 | KAT      | Minimales C#-Projekt kompilieren | Das aktive Projekt lässt sich erfolgreich kompilieren.        | Passed |
| T008 | KAT      | Minimales C#-Projekt starten     | Das Programm zeigt die Begrüßung „Willkommen in Eklésia!“ an. | Passed |

### 🎮 Stage 02 · Hauptmenü

| ID   | Added by | Test                                  | Expected Result                                                    | Status |
| ---- | -------- | ------------------------------------- | ------------------------------------------------------------------ | ------ |
| T009 | KAT      | Hauptmenü starten (UI001)             | Beim Programmstart erscheint das gestaltete Hauptmenü.             | Passed |
| T010 | KAT      | Menü mit Pfeiltasten bedienen (UI005) | Die Auswahl lässt sich bewegen und ist eindeutig sichtbar.         | Passed |
| T011 | KAT      | Auswahlgrenzen überprüfen             | Die Auswahl kann keinen ungültigen Menüindex erreichen.            | Passed |
| T012 | KAT      | Auswahl mit Enter bestätigen          | Die ausgewählte Aktion wird ausgeführt.                            | Passed |
| T013 | KAT      | Nicht verfügbare Menüoption auswählen | Das Spiel reagiert verständlich und stürzt nicht ab.               | Passed |
| T014 | KAT      | Unbekannte Tasteneingabe              | Die Eingabe verursacht keinen Absturz und keine unerlaubte Aktion. | Passed |
| T015 | KAT      | Spiel über Hauptmenü beenden          | Das Programm wird regulär beendet.                                 | Passed |
| T043 | KAT      | Spiel über Escape beenden             | Das Programm wird regulär beendet.                                 | Passed |
| T044 | KAT      | Aus Platzhalteranzeigen zurückkehren  | Das Hauptmenü wird nach einem Tastendruck erneut angezeigt.        | Passed |

### 🧙 Stage 03 · Charaktererstellung

| ID   | Added by | Test                                             | Expected Result                                                              | Status |
| ---- | -------- | ------------------------------------------------ | ---------------------------------------------------------------------------- | ------ |
| T016 | KAT      | Charakter mit gültigem Namen erstellen (CHAR001) | Der eingegebene Name wird übernommen.                                        | Open   |
| T017 | KAT      | Leeren Charakternamen eingeben                   | Ein leerer Name wird nicht akzeptiert.                                       | Open   |
| T018 | KAT      | Abenteuerpfad auswählen (CHAR002, CHAR004)       | Der ausgewählte Pfad erhält die vorgesehenen Startwerte.                     | Open   |
| T019 | KAT      | Ungültige Pfadauswahl                            | Es wird kein ungültiger Charakter erstellt.                                  | Open   |
| T020 | KAT      | Lebenspunkte verändern                           | Lebenspunkte bleiben innerhalb des erlaubten Wertebereichs.                  | Open   |
| T021 | KAT      | Erfahrung sammeln und Level aufsteigen (CHAR005) | Erfahrung und Level werden nach der festgelegten Regel korrekt aktualisiert. | Open   |

### 🪙 Stage 04 · AHK Adventurer Ledger

| ID   | Added by | Test                                                 | Expected Result                                                                                          | Status |
| ---- | -------- | ---------------------------------------------------- | -------------------------------------------------------------------------------------------------------- | ------ |
| T022 | KAT      | Bargeld und Kontoguthaben verwalten (ECO001, ECO004) | Beide Geldbestände werden getrennt geführt.                                                              | Open   |
| T023 | KAT      | Gültigen Betrag einzahlen (ECO005)                   | Bargeld sinkt, Kontoguthaben steigt um denselben Betrag.                                                 | Open   |
| T024 | KAT      | Gültigen Betrag abheben (ECO005)                     | Kontoguthaben sinkt, Bargeld steigt um denselben Betrag.                                                 | Open   |
| T025 | KAT      | Ungültigen Betrag übertragen                         | Null und negative Beträge werden abgelehnt.                                                              | Open   |
| T026 | KAT      | Mehr Geld übertragen als vorhanden                   | Die Übertragung wird abgelehnt und beide Geldbestände bleiben unverändert.                               | Open   |
| T027 | KAT      | Gesamtvermögen nach Geldübertragung prüfen           | Das Gesamtvermögen bleibt unverändert.                                                                   | Open   |
| T028 | KAT      | Einnahme erfassen (ECO006)                           | Eine gültige Einnahme wird entsprechend der festgelegten Finanzlogik erfasst.                            | Open   |
| T029 | KAT      | Ausgabe erfassen (ECO006)                            | Eine gültige Ausgabe wird entsprechend der festgelegten Finanzlogik erfasst.                             | Open   |
| T030 | KAT      | Ungültigen Transaktionsbetrag erfassen               | Null und negative Transaktionsbeträge werden abgelehnt.                                                  | Open   |
| T031 | KAT      | Transaktion anhand ihrer ID entfernen                | Die vorgesehene Transaktion wird entsprechend den Originalanforderungen entfernt.                        | Open   |
| T032 | KAT      | Finanzübersicht berechnen (ECO007)                   | Einnahmen, Ausgaben und Saldo werden korrekt berechnet.                                                  | Open   |
| T033 | KAT      | Transaktionen nach Datumsbereich filtern             | Nur die zum gewählten Zeitraum gehörenden Transaktionen werden berücksichtigt.                           | Open   |
| T034 | KAT      | Interne Geldübertragung auswerten                    | Die Übertragung wird nicht fälschlicherweise als Änderung des Gesamtvermögens gewertet.                  | Open   |
| T035 | KAT      | Transaktionen als JSON speichern                     | Die Daten werden im vorgeschriebenen Tagesdateiformat gespeichert.                                       | Open   |
| T036 | KAT      | Gespeicherte Transaktionen erneut laden              | Die gespeicherten Daten stehen nach einem Programmneustart zur Verfügung.                                | Open   |
| T037 | KAT      | Fehlende Speicherdatei behandeln                     | Das Programm reagiert kontrolliert und verständlich.                                                     | Open   |
| T038 | KAT      | Fehlerhafte JSON-Datei behandeln                     | Das Programm behandelt den Fehler, ohne unkontrolliert abzustürzen.                                      | Open   |
| T039 | KAT      | Erfolgreiche Transaktion und Event prüfen            | TransactionAdded wird erst nach erfolgreicher Speicherung ausgelöst.                                     | Open   |
| T040 | KAT      | Fehlgeschlagene Speicherung prüfen                   | Es wird kein erfolgreicher Speichervorgang und kein erfolgreicher TransactionAdded-Vorgang vorgetäuscht. | Open   |
| T041 | KAT      | LoggerService überprüfen                             | Erfolgreiche Transaktionen werden entsprechend der Originalanforderungen protokolliert.                  | Open   |
| T042 | KAT      | Vollständige SOLO-02-Anforderungsprüfung (ECO008)    | Sämtliche verpflichtenden Functional Requirements des Budget Trackers sind erfüllt und überprüft.        | Open   |

Die Testfälle für das AHK Adventurer Ledger bilden einen ersten Prüfplan.

Sie ersetzen nicht die vollständigen Functional Requirements von SOLO-02.

Weitere Testfälle werden nach Prüfung der Originalaufgabe ergänzt.

### 📦 Historische Testfälle

Die folgenden Testfälle stammen aus dem Entwicklungsstand vor dem Clean Restart.

Ihre bisherigen Ergebnisse gelten nicht für das aktuelle Projekt.

| ID   | Added by | Test                                                  | Expected Result                                                                                           | Status        |
| ---- | -------- | ----------------------------------------------------- | --------------------------------------------------------------------------------------------------------- | ------------- |
| T002 | CODEX    | Werkhof im macOS-Pseudoterminal                       | Charaktererstellung, Bewegung, Kollision, Türen, Dialog, Truhe, PLÖPP und Rückkehr funktionieren.         | Retest Needed |
| T005 | CODEX    | Werkhof visuell im integrierten VS-Code-Terminal      | Darstellung und Größenwechsel im Zielterminal sind nutzbar.                                               | Manual Check  |
| T006 | CODEX    | Zusammenhängende Spielsitzung im macOS-Pseudoterminal | Dieselbe Figur erreicht alle vorgesehenen Orte, behält ihren Zustand und kann zum Titelmenü zurückkehren. | Retest Needed |

T005 kann erst sinnvoll durchgeführt werden, wenn die neue Terminal-Spieloberfläche vorhanden ist.

T002 und T006 werden vor ihrer erneuten Durchführung an den aktuellen Spielumfang angepasst.

T003 und T004 gehören zu historischen Lehrhallen-, Legacy- und Lab-Implementierungen. Sie sind nicht Bestandteil des aktiven Prüfplans.

Historisch vergebene Test-IDs bleiben reserviert und werden nicht erneut vergeben.

### Weitere Entwicklungsstages

Testfälle für die folgenden Bereiche werden während ihrer Entwicklung ergänzt:

- Stage 05 · Terminaloberfläche
- Stage 06 · Spielwelt und Bewegung
- Stage 07 · Inventar und Ausrüstung
- Stage 08 · PLÖPP
- Stage 09 · Handel
- Stage 10 · Dialoge und Quests
- Stage 11 · Kampf
- Stage 12 · Speichern und Laden
- Stage 13 · Der Frost in Ader 4-B
- Stage 14 · Feinschliff

Automatisierte Unit Tests werden ergänzt, sobald geeignete Spielmechaniken und die entsprechenden technischen Grundlagen vorhanden sind.

<!--
TESTFÄLLE

ID:
- Jeder Test erhält eine eindeutige ID: T001, T002, T003 usw.
- Bereits vergebene IDs nicht wiederverwenden.

Added by:
- KAT: Von Kat vorgegeben oder ausdrücklich beauftragt.
- CODEX: Von Codex selbstständig vorgeschlagen und ergänzt.
- Die ursprüngliche Herkunft bleibt auch nach Bearbeitungen erhalten.

Test:
- Was soll überprüft werden?
- Eine verständliche Beschreibung reicht zunächst.
- Konkrete technische Testschritte dürfen später ergänzt werden.

Expected Result:
- Welches Verhalten wird erwartet?
- Bei Unklarheiten nachfragen oder die Erwartung als ungeklärt markieren.
- Codex darf Erwartungen nicht willkürlich festlegen.

Bei Bedarf zusätzliche Spalten ergänzen, aber die Tabelle kompakt halten.
-->

---

## 🏷️ TEST STATUS

| Status        | Bedeutung                                        |
| ------------- | ------------------------------------------------ |
| Open          | Test geplant, noch nicht ausgeführt              |
| Passed        | Tatsächlich durchgeführt und erfolgreich         |
| Failed        | Durchgeführt, erwartetes Ergebnis nicht erreicht |
| Blocked       | Test aktuell nicht durchführbar                  |
| Manual Check  | Manuelle Überprüfung erforderlich                |
| Retest Needed | Nach einer Änderung erneut zu prüfen             |

<!--
Ein Status beschreibt das aktuelle Prüfergebnis, nicht den Implementierungsstand.

- Open ist auch erlaubt, wenn die Funktion noch nicht implementiert wurde.
- Passed setzt eine tatsächlich erfolgreiche Prüfung voraus.
- Failed bedeutet, dass ein Fehler oder eine Abweichung beobachtet wurde.
- Blocked und Manual Check benötigen eine kurze Begründung.
- Retest Needed wird verwendet, wenn ein früheres Ergebnis nicht mehr
  zuverlässig für den aktuellen Projektstand gilt.

Keine Tests als bestanden markieren, nur weil Code vorhanden ist.
-->

---

## 🔎 TEST RESULTS

**Was wurde tatsächlich geprüft und dabei beobachtet?**

Hier dokumentieren Kat oder Codex die Ergebnisse ausgeführter Tests.

Erfolgreiche Tests brauchen meist nur einen kurzen Nachweis.
Bei Fehlern sollen die Informationen zum Nachvollziehen und Reproduzieren ausreichen.

### T007 · Projekt kompilieren

- Geprüft am: 30.11.2026
- Durchgeführt von: KAT
- Methode: Manuelle Build-Prüfung
- Ausführung: `dotnet build`
- Beobachtet: Das minimale C#-Projekt wurde erfolgreich kompiliert.
- Ergebnis: Passed

### T008 · Projekt starten

- Geprüft am: 30.11.2026
- Durchgeführt von: KAT
- Methode: Manueller Programmstart
- Ausführung: `dotnet run`
- Beobachtet: Das Programm zeigte „Willkommen in Eklésia!“ an.
- Ergebnis: Passed

### T009–T015, T043–T044 · Hauptmenü

- Geprüft am: 02.12.2026
- Durchgeführt von: KAT
- Methode: Manuelle Funktionsprüfung
- Ausführung: `dotnet run`

Beobachtete Ergebnisse:

- T009: Das gestaltete und farbige Hauptmenü wird korrekt angezeigt.
- T010: Die Pfeiltasten verändern die Auswahl. Der Auswahlpfeil zeigt die aktuelle Position eindeutig an.
- T011: Die Auswahl bleibt innerhalb der gültigen Array-Indizes. Die obere und untere Auswahlgrenze funktionieren.
- T012: Enter führt die jeweils ausgewählte Menüaktion aus.
- T013: Neues Spiel und Weiterspielen öffnen ihre vorgesehenen Platzhalteranzeigen, ohne dass das Programm abstürzt.
- T014: Andere Tasteneingaben verursachen weder einen Absturz noch eine unerlaubte Menüaktion.
- T015: Die Menüoption Spiel beenden beendet das Programm regulär.
- T043: Escape beendet das Programm regulär.
- T044: Beide Platzhalteranzeigen ermöglichen nach einem Tastendruck die Rückkehr ins Hauptmenü.

Ergebnis: Alle neun Testfälle bestanden (Passed).

Bei der manuellen Prüfung wurden keine technischen Fehler festgestellt.

Die Charaktererstellung und das Laden von Spielständen sind bewusst noch nicht implementiert. Die Prüfung bezieht sich ausschließlich auf die Menüfunktionen und ihre vorgesehenen Platzhalter.

Es wurden keine automatisierten Unit Tests durchgeführt.

### Historische Ergebnisse vor dem Clean Restart

Die nachfolgenden Ergebnisse stammen aus dem früheren Entwicklungsstand.

Sie werden als historische Nachweise erhalten und dürfen nicht als erfolgreiche Prüfungen der aktuellen Anwendung gewertet werden.

#### Frühere Learning Foundation · 26.11.2026 · CODEX

- T002: Geskriptete Tastenfolgen im macOS-Pseudoterminal mit 80×24 und 55×19 Zellen. Geprüft wurden leere Namenseingabe, ungültige Pfadwahl, die tatsächlichen Pfadwerte, WASD/Pfeile, blockierte und geöffnete Tür, PLÖPP in der Tür, beide Dialoge, einmalige Truhe, Ausgang und Esc.
- T003 (historisch): Lehrhalle und ihre Vorführungen wurden im früheren Stand geprüft. Der Spielablauf enthält diese Menüs nach der Integration nicht mehr.
- T004: Neun Legacy-Transkripte stimmten mit dem Python-Vergleich einschließlich der bestehenden Hanno-Textrevision überein. Beide unveränderten Labs liefen im Pseudoterminal. `dotnet build --no-restore --disable-build-servers` meldete 0 Warnungen und 0 Fehler.
- T005: Die tatsächliche Darstellung und Live-Größenwechsel im integrierten VS-Code-Terminal wurden für den regulären Werkhof in diesem Durchgang nicht geprüft.

#### Integrierte Spielsitzung · 26.11.2026 · CODEX

- T002/T006: Der Ablauf startete im Titelmenü. Bei 80×24 Terminalzellen wurden Charaktererstellung mit Retry, Pfeiltasten und WASD, Kollision, Türen, PLÖPP, beide Aufträge, Bibliotheks-CRUD, Kauf, zwei abgelehnte Käufe, Truhe, Hanno mit bestehender Figur, Esc, Wiederaufnahme und Ausgang geprüft. Die Werte und Änderungen blieben beim Ortswechsel erhalten. Ein neues Spiel startete mit frischem Zustand. Bei 55×19 wurden Charakter, Status, Bewegung und Rückkehr aus der Kompaktansicht geprüft.
- T004: Neun Abläufe des Legacy-Einstiegs wurden in einem temporären Prüfharness erneut mit Python einschließlich bestehender Hanno-Textrevision verglichen. Der Einstieg aus der Karte mit derselben Figur wurde zusätzlich in T006 geprüft. Beide unveränderten Labs liefen erneut im Pseudoterminal.
- Der abschließende Build meldete 0 Warnungen und 0 Fehler. Die reservierten Pakete sind außerhalb des Spielablaufs geblieben.

Der vollständige frühere Projektstand einschließlich seiner Testing-Dokumentation befindet sich zusätzlich im lokalen Backup vom 30.11.2026.

<!--
BEISPIELSTRUKTUR – KEIN ECHTES TESTERGEBNIS

### T001 · [Testname]

- Geprüft am: [Datum]
- Durchgeführt von: [KAT / CODEX]
- Methode: [Unit Test / Integration / E2E / Browser / Manuell / ...]
- Ausführung: [Befehl, Testdatei oder Prüfschritte]
- Erwartet: [Falls weitere Details nötig sind]
- Beobachtet: [Tatsächliches Ergebnis]
- Ergebnis: [Passed / Failed / Blocked / ...]
- Fehler / Follow-up: [Nur falls nötig]

Bei fehlgeschlagenen Tests möglichst dokumentieren:
- Was ist schiefgelaufen?
- Welche Fehlermeldung gab es?
- Wie lässt sich das Problem reproduzieren?
- Was sollte als Nächstes untersucht werden?

Bei Blocked oder Manual Check:
- Warum konnte der Test nicht ausgeführt werden?
- Was wird benötigt, um ihn durchzuführen?

Bei einem erneuten Test:
- Aktuellen Status und Nachweis aktualisieren.
- Wichtige frühere Fehlerbefunde bei Bedarf erhalten.
- Keine endlosen Testlauf-Protokolle sammeln.

Keine leeren Detailabschnitte für jeden geplanten Test erstellen.
-->

---

## 🤖 CODEX TEST WORKFLOW

**Wenn Kat Codex ausdrücklich mit dem Testen beauftragt:**

1. Lies die vorhandenen Testfälle und untersuche den tatsächlichen Projektstand.
2. Prüfe, welche Tests aktuell durchgeführt werden können.
3. Führe die möglichen Tests aus und nutze vorhandene Testwerkzeuge.
4. Aktualisiere die Statuswerte anhand der tatsächlichen Ergebnisse.
5. Dokumentiere Beobachtungen, Fehler und relevante Nachweise unter TEST RESULTS.
6. Ergänze sinnvolle fehlende Testfälle und kennzeichne sie mit `CODEX`.
7. Markiere nicht ausführbare Tests als `Blocked` oder `Manual Check`.
8. Gib Kat abschließend eine verständliche Zusammenfassung der Ergebnisse.

<!--
WICHTIG FÜR CODEX

- Ein Testauftrag erlaubt die Durchführung geeigneter vorhandener Tests
  und die Aktualisierung dieser PROJECT_TESTING.md.
- Zusätzliche Testfälle dürfen in der Markdown-Datei ergänzt werden.
- Neue ausführbare Testdateien, Testskripte oder zusätzliche Dependencies
  benötigen eine entsprechende Autorisierung.
- Anwendungscode nicht ungefragt ändern oder reparieren.
- Fehlgeschlagene Tests nicht löschen, abschwächen oder überspringen,
  um ein erfolgreiches Ergebnis zu erzeugen.
- Kats Tests nicht stillschweigend entfernen oder inhaltlich umdeuten.
- Statische Codeanalyse nicht als bestandenen Verhaltenstest ausgeben.
- Nicht ausgeführte Prüfungen niemals als Passed markieren.
- AGENTS.md und Kats ausdrückliche Anweisungen bleiben maßgeblich.

TESTING ≠ FIXING

Fehler finden und dokumentieren ist der Auftrag.
Fehler beheben ist ein separater Auftrag.
-->

---

## 🧭 KAT-REGELN FÜR TESTING

- **Planung ≠ Ausführung ≠ Erfolg.** Ein eingetragener Test ist noch kein Testnachweis.
- **Tests dürfen jederzeit entstehen.** Auch spontan und ohne technische Fachsprache.
- **CODEX-Ergänzungen bleiben erkennbar.** Neue Tests werden eindeutig als CODEX markiert.
- **Nur belegte Ergebnisse eintragen.** Keine erfundenen Testläufe, Prüfungen oder Erfolge.
- **Fehler sind hilfreiche Ergebnisse.** Failed bedeutet: Hier haben wir etwas herausgefunden.
- **Testing ≠ Fixing.** Keine ungefragten Änderungen am Anwendungscode.
- **Keine doppelten Wahrheiten.** Anforderungen gehören in PROJECT_REQUIREMENTS.md, Bauschritte in PROJECT_BUILD_GUIDE.md und der aktuelle Wiedereinstiegsstand in PROJECT_STATE.md.
- **Keine zusätzlichen Agentenregeln.** Zuständigkeiten und Schreibrechte regelt AGENTS.md.
- **Kompakt bleiben.** Ausführliche Details nur dort, wo sie beim Verstehen oder Beheben eines Problems helfen.
- **Eine Datei reicht.** Keine weiteren Testmanagement-Dokumente erzeugen, solange kein echter Bedarf besteht.

---

> 👻 Part of **KAT · DEV TOOLS** · katcoded.de  
> See `DEV_TOOLS_README.md` for information about this toolkit.
