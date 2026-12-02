# 📋 PROJECT REQUIREMENTS

<!-- KAT · DEV TOOLS | Vorlagen-Release: v1.0.0 | 2026-11-03 -->

> Was muss DAS DING™ erfüllen – und was wurde tatsächlich überprüft?
> Anforderungen, Implementierung und Review bleiben getrennt.

---

## 🎯 PURPOSE

Hier stehen die Anforderungen dieses Projekts: **Was muss am Ende funktionieren oder erfüllt sein?**

Die Tabelle zeigt getrennt, ob eine Anforderung bereits **umgesetzt** und ob sie anschließend tatsächlich **geprüft** wurde.

RPG Blerps ist ein kleines, zusammenhängendes ASCII-/ANSI-Terminal-RPG im EAvA-Universum. Es verbindet Dungeon-Crawler-Elemente mit Charakterentwicklung, Erkundung, Quests, Handel und einfachen Rollenspielmechaniken.

Die Anforderungen beschreiben das angestrebte Spiel, nicht die Aufgaben einer einzelnen Kurswoche.

Die technischen Pflichtanforderungen der eingebundenen WBS-Kursaufgaben werden in der privaten Learning Library gepflegt. Sie bleiben vollständig gültig und werden hier nicht dupliziert.

<!--
Falls eine Aufgabenstellung bereits Requirements oder IDs (z. B. FR001) vorgibt:
- Originalformulierungen und Kennzeichnungen möglichst unverändert übernehmen.
- Keine neuen Anforderungen dazuerfinden.
- Wenn noch keine Requirements existieren, können sie später ergänzt werden.
- Die Platzhalterzeile unten durch echte Anforderungen ersetzen oder entfernen.
-->

## 📌 REQUIREMENTS

### 🎨 Benutzeroberfläche & Bedienung

| ID    | Requirement                                                                                                                                                              | Implementation | Review       |
| ----- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------ | -------------- | ------------ |
| UI001 | Das Spiel besitzt ein interaktives Hauptmenü.                                                                                                                            | Done           | Passed       |
| UI002 | Das Spiel verwendet eine farbige ASCII-/ANSI-Terminaldarstellung nach dem visuellen Vorbild von Prototype 002 – Eklésia Visual Lab.                                      | In Progress    | Not Reviewed |
| UI003 | Die Spieloberfläche enthält eine begehbare Karte, eine seitliche Charakterübersicht und eine Spielchronik.                                                               | Open           | Not Reviewed |
| UI004 | Dialoge und Spielinteraktionen werden innerhalb einer einheitlich gestalteten Terminaloberfläche dargestellt, ohne in klassische ungestaltete Konsolenmenüs zu wechseln. | Open           | Not Reviewed |
| UI005 | Das Spiel ist vollständig über die Tastatur bedienbar.                                                                                                                   | In Progress    | Not Reviewed |
| UI006 | Für kleinere Terminalfenster steht eine kompakte Darstellung zur Verfügung.                                                                                              | Open           | Not Reviewed |
| UI007 | Das Inventar besitzt eine niedliche, übersichtliche Darstellung mit Gegenstandssymbolen, Mengen und Gegenstandsinformationen.                                            | Open           | Not Reviewed |
| UI008 | Kleine Interaktionen werden in einfachen Textboxen und umfangreichere Interaktionen in eigenen Terminalansichten dargestellt.                                            | Open           | Not Reviewed |

Die gesamte Darstellung erfolgt innerhalb des Terminals. Echte grafische Fenster oder eine zusätzliche Game Engine sind nicht erforderlich.

### 🧙 Charaktererstellung & Charakterentwicklung

| ID      | Requirement                                                                                                   | Implementation | Review       |
| ------- | ------------------------------------------------------------------------------------------------------------- | -------------- | ------------ |
| CHAR001 | Der Spieler kann seinem Charakter einen eigenen Namen geben.                                                  | Open           | Not Reviewed |
| CHAR002 | Der Spieler kann zwischen den drei Abenteuerpfaden Aegis-Ritter, Aether-Evokator und Chronik-Schatten wählen. | Open           | Not Reviewed |
| CHAR003 | Der Spielercharakter ist ein Veari. Eine Speziari-Auswahl ist nicht vorgesehen.                               | Open           | Not Reviewed |
| CHAR004 | Der Charakter besitzt grundlegende und pfadabhängige Charakterwerte.                                          | Open           | Not Reviewed |
| CHAR005 | Der Charakter kann Erfahrungspunkte sammeln und im Level aufsteigen.                                          | Open           | Not Reviewed |

### 🗺️ Spielwelt & Erkundung

| ID       | Requirement                                                                                                   | Implementation | Review       |
| -------- | ------------------------------------------------------------------------------------------------------------- | -------------- | ------------ |
| WORLD001 | Der Spieler kann Eklésia und die zugehörigen Abenteuerbereiche auf zweidimensionalen Terminalkarten erkunden. | Open           | Not Reviewed |
| WORLD002 | Die Spielerfigur kann mit WASD oder den Pfeiltasten bewegt werden.                                            | Open           | Not Reviewed |
| WORLD003 | Hindernisse wie Gebäude und Wände können nicht durchlaufen werden.                                            | Open           | Not Reviewed |
| WORLD004 | Der Spieler kann mit NPCs und interaktiven Gegenständen in der Spielwelt interagieren.                        | Open           | Not Reviewed |
| WORLD005 | Der Spieler kann zwischen miteinander verbundenen Spielbereichen wechseln.                                    | Open           | Not Reviewed |

Die Spielwelt besteht aus kleinen, miteinander verbundenen Karten nach dem Prinzip eines Terminal-Dungeon-Crawlers.

Der aktuelle Schauplatz bleibt Eklésia mit den für das Abenteuer benötigten Bereichen.

### 📜 Abenteuer, Dialoge & Quests

| ID       | Requirement                                                                                                     | Implementation | Review       |
| -------- | --------------------------------------------------------------------------------------------------------------- | -------------- | ------------ |
| QUEST001 | Der Spieler kann Gespräche mit NPCs führen.                                                                     | Open           | Not Reviewed |
| QUEST002 | Der Spieler kann innerhalb von Dialogen Entscheidungen treffen.                                                 | Open           | Not Reviewed |
| QUEST003 | Der Spieler kann Aufträge annehmen und abschließen.                                                             | Open           | Not Reviewed |
| QUEST004 | Entscheidungen und Charakterwerte können den Verlauf von Interaktionen beeinflussen.                            | Open           | Not Reviewed |
| QUEST005 | Ein Questtagebuch zeigt angenommene Aufträge und deren Fortschritt.                                             | Open           | Not Reviewed |
| QUEST006 | Das ursprüngliche Abenteuer „Der Frost in Ader 4-B“ ist spielbar.                                               | Open           | Not Reviewed |
| QUEST007 | Kleine Nebenaufträge können über ein Questbrett angenommen werden.                                              | Open           | Not Reviewed |
| QUEST008 | Questgegenstände können in der Spielwelt gefunden, eingesammelt und gegen eine Belohnung zurückgebracht werden. | Open           | Not Reviewed |

Das ursprüngliche Python-Abenteuer und die vorhandenen EAvA-Quellen dienen als erzählerische Grundlage.

Nebenquests bleiben klein und können mit der Erkundung der bestehenden Abenteuerbereiche verbunden werden.

### 🎒 Inventar & Gegenstände

| ID     | Requirement                                                                  | Implementation | Review       |
| ------ | ---------------------------------------------------------------------------- | -------------- | ------------ |
| INV001 | Gegenstände können in der Spielwelt aufgesammelt werden.                     | Open           | Not Reviewed |
| INV002 | Der Spieler kann seine Gegenstände in einem unbegrenzten Inventar verwalten. | Open           | Not Reviewed |
| INV003 | Gleichartige stapelbare Gegenstände können zusammengefasst werden.           | Open           | Not Reviewed |
| INV004 | Verbrauchsgegenstände können benutzt werden.                                 | Open           | Not Reviewed |
| INV005 | Der Spieler kann eine Rüstung anlegen und ablegen.                           | Open           | Not Reviewed |
| INV006 | Der Spieler kann eine Waffe ausrüsten und ablegen.                           | Open           | Not Reviewed |

Das Ausrüstungssystem bleibt bewusst einfach.

Es gibt maximal eine ausgerüstete Waffe und eine angelegte Rüstung gleichzeitig. Einzelne Rüstungsteile, Gewichtssysteme, Gegenstandshaltbarkeit und Crafting sind nicht Bestandteil des aktuellen Scopes.

### 🪙 Wirtschaft, Handel & AHK

| ID     | Requirement                                                                                              | Implementation | Review       |
| ------ | -------------------------------------------------------------------------------------------------------- | -------------- | ------------ |
| ECO001 | Der Spieler besitzt einen Geldbeutel mit Bargeld in der EAvA-Währung.                                    | Open           | Not Reviewed |
| ECO002 | Der Spieler kann Gegenstände bei Händlern kaufen und verkaufen.                                          | Open           | Not Reviewed |
| ECO003 | Abgeschlossene Quests können Geldbelohnungen gewähren.                                                   | Open           | Not Reviewed |
| ECO004 | Der Spieler besitzt ein vom Bargeld getrenntes Konto bei der AHK.                                        | Open           | Not Reviewed |
| ECO005 | Der Spieler kann Bargeld auf sein AHK-Konto einzahlen und Geld vom Konto abheben.                        | Open           | Not Reviewed |
| ECO006 | Einnahmen und Ausgaben können erfasst und verwaltet werden.                                              | Open           | Not Reviewed |
| ECO007 | Der Spieler kann seine Transaktionshistorie und Finanzübersichten einsehen.                              | Open           | Not Reviewed |
| ECO008 | Das AHK-Kontensystem erfüllt die verpflichtenden technischen Anforderungen von SOLO-02 – Budget Tracker. | Open           | Not Reviewed |

Das Wirtschaftssystem unterscheidet zwischen Bargeld und Kontoguthaben.

Geldübertragungen zwischen Geldbeutel und Konto verändern das Gesamtvermögen nicht. Ungültige Beträge und Übertragungen bei unzureichendem Guthaben werden verhindert.

Zinsen, Kredite, Bankgebühren und verschiedene Kontotypen sind nicht vorgesehen.

Die vollständigen Functional Requirements des Budget Trackers werden in der privaten Learning Library gepflegt und bleiben für dessen Umsetzung maßgeblich.

### ⚔️ Kampfsystem

| ID     | Requirement                                                                | Implementation | Review       |
| ------ | -------------------------------------------------------------------------- | -------------- | ------------ |
| COM001 | Der Spieler kann gegen Gegner kämpfen.                                     | Open           | Not Reviewed |
| COM002 | Kämpfe erfolgen rundenbasiert gegen jeweils einen Gegner gleichzeitig.     | Open           | Not Reviewed |
| COM003 | Der Spieler kann normale Angriffe und pfadabhängige Fähigkeiten einsetzen. | Open           | Not Reviewed |
| COM004 | Verbrauchsgegenstände können im Kampf benutzt werden.                      | Open           | Not Reviewed |
| COM005 | Der Spieler kann aus einem Kampf fliehen.                                  | Open           | Not Reviewed |
| COM006 | Besiegte Gegner können Erfahrungspunkte und Beute gewähren.                | Open           | Not Reviewed |
| COM007 | Das Spiel behandelt eine Niederlage des Spielers.                          | Open           | Not Reviewed |

Mehrere Gegner innerhalb eines Abenteuerabschnitts können nacheinander bekämpft werden.

Für das ursprüngliche Abenteuer sind Begegnungen mit dem Nager und dem Scutter vorgesehen.

Komplexe Gegnergruppen, umfangreiche Statuseffekte und Skilltrees sind nicht Bestandteil des aktuellen Scopes.

### 🐉 PLÖPP – Drachenbegleiterin

| ID     | Requirement                                                                  | Implementation | Review       |
| ------ | ---------------------------------------------------------------------------- | -------------- | ------------ |
| PET001 | PLÖPP begleitet den Spieler durch die Spielwelt.                             | Open           | Not Reviewed |
| PET002 | PLÖPP folgt der Spielerfigur auf der Terminalkarte.                          | Open           | Not Reviewed |
| PET003 | PLÖPP besitzt eine kleine Informationsanzeige innerhalb der Spieloberfläche. | Open           | Not Reviewed |
| PET004 | Der Spieler kann mit PLÖPP interagieren.                                     | Open           | Not Reviewed |
| PET005 | Kleine Aktionen von PLÖPP können in der Spielchronik erscheinen.             | Open           | Not Reviewed |

PLÖPP ist eine kleine weibliche Drachenbegleiterin.

Sie dient hauptsächlich als niedliche und atmosphärische Begleitung. Ein eigenes Levelsystem, Bedürfnisse und eine aktive Kampfbeteiligung sind nicht vorgesehen.

### 💾 Speichern & Laden

| ID      | Requirement                                                                                                                  | Implementation | Review       |
| ------- | ---------------------------------------------------------------------------------------------------------------------------- | -------------- | ------------ |
| SAVE001 | Der Spieler kann seinen Spielstand an festgelegten Speicherpunkten speichern.                                                | Open           | Not Reviewed |
| SAVE002 | Das Spiel bietet zwei unabhängige Speicherplätze.                                                                            | Open           | Not Reviewed |
| SAVE003 | Gespeicherte Spielstände können über das Hauptmenü geladen werden.                                                           | Open           | Not Reviewed |
| SAVE004 | Charakterwerte, Inventar, Ausrüstung, Bargeld, Kontoguthaben, Position und Questfortschritt bleiben beim Speichern erhalten. | Open           | Not Reviewed |
| SAVE005 | Persistente Spieldaten werden lokal in Dateien gespeichert.                                                                  | Open           | Not Reviewed |
| SAVE006 | Fehlende oder fehlerhafte Speicherdateien werden sinnvoll behandelt.                                                         | Open           | Not Reviewed |

Das Speichern wird als Teil der Spielwelt gestaltet.

Mögliche Speicherpunkte sind Aetherkristalle oder Lichtsteinkontrollpunkte. Ihre genaue Gestaltung und Position werden bei der Entwicklung festgelegt.

### ✨ Optionale Stretch Goals

Diese Anforderungen sind optional und keine Voraussetzung für die Fertigstellung des aktuellen Projektumfangs.

| ID         | Requirement                                                                                                                                       | Implementation | Review       |
| ---------- | ------------------------------------------------------------------------------------------------------------------------------------------------- | -------------- | ------------ |
| STRETCH001 | PLÖPP hat nach einer bestimmten Anzahl erfolgreich ausgeführter Bewegungsschritte die Chance, einen kleinen Gegenstand oder eine Münze zu finden. | Open           | Not Reviewed |

Ein möglicher Startwert für PLÖPPs kleine Schatzsuche sind 20 Bewegungsschritte. Das genaue Intervall und die Fundwahrscheinlichkeit sind noch nicht festgelegt.

<!--
STATUSWERTE IN V1.0.0 – einfache Ausgangswerte; weitere Zwischenstände bei echtem Bedarf klar benennen:

Implementation:
- Open: Noch nicht begonnen.
- In Progress: In Bearbeitung.
- Done: Implementierung abgeschlossen; sagt noch nichts über den Review aus.

Review:
- Not Reviewed: Noch keine Prüfung durchgeführt.
- In Review: Prüfung läuft.
- Passed: Tatsächlich geprüft; Anforderung erfüllt.
- Changes Required: Prüfung hat Korrekturbedarf ergeben.

Andere Zwischenstände bei Bedarf klar benennen; keine künstlichen Häkchen setzen.
-->

---

## 🔎 REVIEW NOTES

Kurze Notizen **nur dann ergänzen, wenn tatsächlich eine Prüfung stattgefunden hat**. Keine leeren Review-Protokolle für jede Anforderung nötig.

### UI001 · Interaktives Hauptmenü

- Geprüft am: 02.12.2026
- Geprüft durch: KAT
- Geprüft: Manuelle Funktionsprüfung des Hauptmenüs.
- Nachweis: PROJECT_TESTING.md – T009–T015, T043–T044.
- Ergebnis: Passed.
- Die vorgesehenen Platzhalter für Charaktererstellung und Spielstandladen funktionieren. Die eigentlichen Spielmechaniken werden in späteren Stages implementiert.

### UI002 · Farbige Terminaldarstellung

- Geprüft am: 02.12.2026
- Geprüft durch: KAT
- Geprüft: Farbige Darstellung des Hauptmenüs.
- Nachweis: PROJECT_TESTING.md – T009.
- Ergebnis: Teilfunktion erfolgreich geprüft.
- Follow-up: Die vollständige Spieloberfläche nach Prototype 002 wird in späteren Stages umgesetzt.
- Die Gesamtanforderung bleibt In Progress / Not Reviewed.

### UI005 · Tastaturbedienung

- Geprüft am: 02.12.2026
- Geprüft durch: KAT
- Geprüft: Tastaturbedienung innerhalb des Hauptmenüs.
- Nachweis: PROJECT_TESTING.md – T010–T015, T043–T044.
- Ergebnis: Teilfunktion erfolgreich geprüft.
- Follow-up: Die Tastaturbedienung weiterer Spielbereiche wird während ihrer Entwicklung umgesetzt und geprüft.
- Die Gesamtanforderung bleibt In Progress / Not Reviewed.

<!--
BEISPIELSTRUKTUR (kein echtes Review-Ergebnis):

### [ID]
- Geprüft: [Code / Verhalten / Tests / Anforderungen]
- Ergebnis: [Beobachtungen und Nachweise]
- Korrekturen / Follow-up: [Was ist noch offen?]

Falls die Prüfung Probleme findet, den Review nicht als Passed markieren.
Falls konkrete Testfälle in PROJECT_TESTING.md den Review belegen, bei Bedarf ihre IDs angeben – keine Testergebnisse doppelt dokumentieren.
Nach einer Korrektur erneut prüfen, bevor Passed eingetragen wird.
-->

---

## 🧭 KAT-REGELN FÜR REQUIREMENTS

- **Implementation ≠ Review.** Fertig programmiert ist nicht automatisch erfolgreich geprüft.
- **Nur belegte Ergebnisse eintragen.** Keine bestandenen Tests oder Reviews behaupten, die nicht durchgeführt wurden.
- **Requirements originalgetreu halten.** Die Datei beschreibt _was_, nicht die ausführliche Schrittfolge zur Umsetzung.
- **Keine doppelte Projektpflege.** Entwicklungsschritte gehören in `PROJECT_BUILD_GUIDE.md`; der aktuelle Wiedereinstiegsstand in `PROJECT_STATE.md`.
- **Kompakt bleiben.** Akzeptanzkriterien, Testdetails oder weitere Abschnitte nur ergänzen, wenn das Projekt sie wirklich braucht.
- **Keine zusätzlichen Agentenregeln.** Zuständigkeiten und Schreibrechte regelt `AGENTS.md`.

---

> 👻 Part of **KAT · DEV TOOLS** · katcoded.de  
> See `DEV_TOOLS_README.md` for information about this toolkit.
