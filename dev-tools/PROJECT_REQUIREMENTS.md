# 📋 PROJECT REQUIREMENTS

<!-- KAT · DEV TOOLS | Vorlagen-Release: v1.0.0 | 2026-11-03 -->

> Was muss DAS DING™ erfüllen – und was wurde tatsächlich überprüft?
> Anforderungen, Implementierung und Review bleiben getrennt.

---

## 🎯 PURPOSE

Hier stehen die bestätigten Anforderungen an die Lernmodule von RPG Blerps. **Implementation** und **Review** werden getrennt gepflegt.

<!--
Falls eine Aufgabenstellung bereits Requirements oder IDs (z. B. FR001) vorgibt:
- Originalformulierungen und Kennzeichnungen möglichst unverändert übernehmen.
- Keine neuen Anforderungen dazuerfinden.
- Wenn noch keine Requirements existieren, können sie später ergänzt werden.
-->

## 📌 REQUIREMENTS

### Aktive Kursanforderungen

Wenn eine Kursaufgabe in RPG Blerps eingebunden wird, gelten ihre technischen Lernziele und offiziellen Functional Requirements vollständig. Beispieldaten, Szenarien und Anwendungsfälle dürfen an RPG Blerps und EAvA angepasst werden. Der Python Legacy Port überträgt Kats eigene frühere Arbeit. Daraus entstehen keine neuen LMS-Anforderungen oder rückwirkenden Pflichtaufgaben. [PROJECT_BUILD_GUIDE.md](PROJECT_BUILD_GUIDE.md)

Die Learning Library enthält strukturierte LMS-Referenzen und Adaptionen für die lokale Arbeit. Der vollständige inhaltliche Abgleich mit den Originalaufgaben steht aus. Bei der lokalen Zuordnung bleiben Originalformulierungen und IDs erhalten. Solo-Projekt-IDs führen ihr jeweiliges Projektpräfix. Jede erfasste Anforderung erhält getrennte Umsetzungs- und Review-Status.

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

### Historische Arena-Anforderungen

Die ursprünglichen Arena-Anforderungen `SOLO-01/FR001` bis `SOLO-01/FR015` und die EAvA-Ergänzungen `EAVA001–EAVA004` sind im bisherigen Repository-Stand mit ihren ursprünglichen IDs und Formulierungen erhalten. Ihre Gültigkeit für die weitere Entwicklung ist ungeklärt. Die Kampfarena ist eine mögliche spätere Erweiterung. [Historisches Anforderungsregister](https://github.com/kattykit1991/rpg-blerps/blob/393035e6460c1289b5e6848ea9136b02ec43c778/dev-tools/PROJECT_REQUIREMENTS.md)

---

## 🔎 REVIEW NOTES

Kurze Notizen **nur dann ergänzen, wenn tatsächlich eine Prüfung stattgefunden hat**. Keine leeren Review-Protokolle für jede Anforderung nötig.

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
- **Requirements originalgetreu halten.** Die Datei beschreibt *was*, nicht die ausführliche Schrittfolge zur Umsetzung.
- **Keine doppelte Projektpflege.** Entwicklungsschritte gehören in `PROJECT_BUILD_GUIDE.md`; der aktuelle Wiedereinstiegsstand in `PROJECT_STATE.md`.
- **Kompakt bleiben.** Akzeptanzkriterien, Testdetails oder weitere Abschnitte nur ergänzen, wenn das Projekt sie wirklich braucht.
- **Keine zusätzlichen Agentenregeln.** Zuständigkeiten und Schreibrechte regelt `AGENTS.md`.

---

> 👻 Part of **KAT · DEV TOOLS** · katcoded.de  
> See `DEV_TOOLS_README.md` for information about this toolkit.
