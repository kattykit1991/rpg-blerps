# 🎮 PROJECT STATE

<!-- KAT · DEV TOOLS | Vorlagen-Release: v1.0.0 | 2026-11-03 -->

> Mein Savegame für dieses Projekt.
> Wenn ich nach einer Pause zurückkomme, soll ich hier schnell sehen:
> **Wo bin ich? Was funktioniert schon? Was ist offen? Was kommt als Nächstes?**

---

## 🎯 CURRENT GOAL

**Woran arbeite ich gerade?**

<!--
Das aktuelle Ziel / die aktuelle Stage.
Nicht die komplette Projektvision – dafür gibt es PROJECT_START.md.
-->

- Der lokale Clean-Restart-Savepoint schließt die Einrichtungsphase ab. Die bestätigte Lernroute beginnt mit Quest Journal.

---

## 📍 CURRENT STATE

**Was funktioniert bereits? Was ist nachweislich fertig oder getestet?**

<!--
Darf ausführlich sein. Genau das macht den Savepoint später nützlich.

Beschreibe den relevanten Projektstand, nicht jede einzelne Implementierungszeile.
Konkrete technische Details nur dann hier festhalten, wenn sie für das Verständnis
des aktuellen Zustands wirklich wichtig sind.
-->

- `feature/clean-restart` baut auf `393035e6460c1289b5e6848ea9136b02ec43c778` auf und erhält die drei bisherigen Commits. Der lokale Tag `archive/arena-pre-restart` markiert diesen historischen Arena-Stand.
- Die private Sicherung vor der Git-Anbindung umfasst 88 Arbeitsdateien. Der SHA-256-Abgleich unmittelbar nach dem Mixed Reset bestätigte alle Arbeitsdateien bytegleich.
- Die einzige Projektdatei für die .NET-10-CLI trägt auch in Git die Schreibweise `RpgBlerps.csproj`. Zur Abschlussprüfung lief `dotnet build RpgBlerps.csproj --no-restore` mit SDK `10.0.404`, 0 Buildwarnungen und 0 Fehlern. Vor dem Build meldete die CLI Hinweise zu `CSSM_ModuleLoad()` und zur Workload-Verifizierung. `dotnet run --project RpgBlerps.csproj --no-build` gab `Hello, World!` aus. Beide Befehle endeten mit Exitcode 0.
- Die Learning Library dokumentiert die bestätigte Lernroute, die übrigen Kandidaten und die getrennten Lern- und Implementierungsstände. Die öffentlichen Projektdokumente sind eigenständig lesbar. Die private Bibliothek verweist auf sie.
- Die Learning Library und der Handoff werden lokal geführt. Der Git-Ausschluss aller 41 Paketdateien wurde für den Savepoint geprüft.

---

## ➡️ NEXT STEP

**Was mache ich als Nächstes?**

<!--
Möglichst konkret, damit Future-Kat nicht erst wieder herausfinden muss,
wo sie anfangen wollte.
-->

- Die bestätigte flexible Reihenfolge ist **Quest Journal – File I/O**, **Bestiary – JSON Serialisation** und danach **AHK Adventurer Ledger – Budget Tracker**, aufbauend auf den weiteren Unterrichtsinhalten. Als Nächstes die WBS-Originalaufgabe für Quest Journal mit der Adaption abgleichen und daraus Anforderungen und Bauschritte ableiten.

---

## 🐛 KNOWN PROBLEMS

**Was funktioniert noch nicht richtig oder verhält sich komisch?**

<!--
Nur bekannte, aktuell relevante Probleme.
Technische Mikrodetails dürfen direkt im Code kommentiert oder – wenn sie nur
zwischengespeichert werden sollen – in NOTES.md geparkt werden.
-->

- Der vollständige inhaltliche Abgleich der Learning Library mit den WBS-Originalaufgaben steht aus.

---

## 🐇 PARKED SIDEQUESTS

**Was möchte ich vielleicht machen, aber NICHT jetzt?**

<!--
Hier dürfen die „OH UND MAN KÖNNTE NOCH—“-Blerps sicher geparkt werden,
ohne den aktuellen Build zu entführen.
-->

- **Kampfarena** als mögliche spätere Erweiterung. Die Gültigkeit der alten Arena-Anforderungen ist ungeklärt.
- **Godot** als späterer Lernschritt zur technischen Vorbereitung auf *Pulse of Athera*.

---

## 🧹 CLEANUP LATER

**Was funktioniert, sollte aber später noch aufgeräumt oder verbessert werden?**

<!--
Kein Grund, den aktuellen Flow zu unterbrechen.
Hier landet technischer oder struktureller Cleanup, der gerade nicht wichtig genug ist.
-->

- Keine Aufgaben vorgemerkt.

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

- Der [bisherige Projektstand](https://github.com/kattykit1991/rpg-blerps/tree/393035e6460c1289b5e6848ea9136b02ec43c778) enthält die Arena-Konzepte, Anforderungen und Bauroute.
- Die Learning Library fasst LMS-Aufgaben zusammen und hält bestätigte Adaptionen und Kandidaten fest. Maßgeblich sind die WBS-Originalaufgaben. Die technischen Lernziele und offiziellen Functional Requirements bleiben erhalten. Aus früheren Übungen entstehen keine rückwirkenden Pflichtaufgaben.
- Die bestätigten WBS-Rahmenbedingungen stehen in [PROJECT_START.md](PROJECT_START.md). Der Kurs bestimmt die Modulreihenfolge und die technischen Lernziele.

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
