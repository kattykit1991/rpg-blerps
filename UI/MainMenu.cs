public class MainMenu
{
    public static void Show()
    {
        // =========================
        // 1. VARIABLES
        // =========================

        string[] options =
        {
            "Neues Spiel",
            "Weiterspielen",
            "Spiel beenden"
        };

        // Welche Menüoption ist gerade ausgewählt?
        int selectedIndex = 0; // beim Start erstmal "Neues Spiel"
        bool menuRunning = true; // Menü bleibt offen, bis wir es bewusst schließen

        // Kleiner Array-Spickzettel:
        // Index 0 = Neues Spiel
        // Index 1 = Weiterspielen
        // Index 2 = Spiel beenden
        // Arrays zählen ab 0, nicht ab 1!

        // =========================
        // MENU LOOP
        // =========================

        // Solange das Menü offen ist, alles darin wiederholen.
        while (menuRunning)
        {
            Console.Clear(); // alte Anzeige weg, sonst stapeln sich die Menüs

            // =========================
            // 2. TITLE SCREEN
            // =========================

            ConsoleUI.DrawHeader();
            ConsoleUI.DrawLine();

            ConsoleUI.DrawLine("RPG BLERPS", ConsoleColor.Magenta, true); // bisschen fancy
            ConsoleUI.DrawLine("Der Frost in Ader 4-B", ConsoleColor.Cyan, true);

            ConsoleUI.DrawLine();
            ConsoleUI.DrawSeparator();

            // =========================
            // 3. WELCOME SCREEN
            // =========================

            ConsoleUI.DrawLine();
            ConsoleUI.DrawLine("Willkommen in Aeth'Veara.", ConsoleColor.Cyan, true);
            ConsoleUI.DrawLine();

            // =========================
            // 4. MENU DISPLAY
            // =========================

            ConsoleUI.DrawLine("Bitte wähle deine Aktion:", ConsoleColor.White, true);
            ConsoleUI.DrawLine();

            // Alle Optionen aus dem Array nacheinander anzeigen.
            for (int i = 0; i < options.Length; i++)
            {
                // Ist die Option, die wir gerade anzeigen,
                // auch die aktuell ausgewählte Option?
                if (i == selectedIndex)
                {
                    ConsoleUI.DrawLine(
                        "❯ " + options[i].PadRight(16),
                        ConsoleColor.Cyan,
                        true
                    ); // HIER BIN ICH
                }
                else
                {
                    ConsoleUI.DrawLine(
                        "  " + options[i].PadRight(16),
                        ConsoleColor.White,
                        true
                    ); // bisschen Platz statt Pfeil
                }
            }

            ConsoleUI.DrawLine();
            ConsoleUI.DrawSeparator();

            // Kleine Steuerungshilfe für unsere Abenteurer.
            ConsoleUI.DrawLine(
                "[↑↓] Auswählen  [ENTER] Bestätigen  [ESC] Beenden",
                ConsoleColor.DarkGray,
                true
            );

            ConsoleUI.DrawFooter();

            // 👻 FOR-LOOP SPICKZETTEL
            //
            // int i = 0          → beim ersten Array-Eintrag anfangen
            // i < options.Length → solange noch Optionen vorhanden sind
            // i++                → eins weiter
            // options[i]         → Text der aktuellen Option holen
            //
            // i             = welche Option zeige ich GERADE an?
            // selectedIndex = welche Option hat der Spieler ausgewählt?
            //
            // Sind beide gleich, bekommt die Option den kleinen Pfeil.

            // =========================
            // 5. KEYBOARD INPUT
            // =========================

            // Warten, bis der Spieler eine Taste drückt.
            ConsoleKey key = Console.ReadKey(true).Key;

            // ReadKey() = auf einen Tastendruck warten
            // true      = Taste nicht zusätzlich ins Terminal schreiben
            // .Key      = welche Taste wars denn jetzt?

            // =========================
            // 6. MENU NAVIGATION
            // =========================

            // Pfeiltaste nach unten gedrückt?
            if (key == ConsoleKey.DownArrow && selectedIndex < options.Length - 1)
            {
                selectedIndex++; // eins weiter nach unten
            }

            // Pfeiltaste nach oben gedrückt?
            else if (key == ConsoleKey.UpArrow && selectedIndex > 0)
            {
                selectedIndex--; // eins weiter nach oben
            }

            // ESC gedrückt?
            else if (key == ConsoleKey.Escape)
            {
                menuRunning = false; // Menü-Schalter aus, Feierabend :D
            }

            // selectedIndex++ ist die Kurzform von:
            // selectedIndex = selectedIndex + 1;
            //
            // Der Pfeil selbst bewegt sich dadurch noch nicht.
            // Dafür muss das Menü mit dem neuen Index erneut angezeigt werden.

            // =========================
            // 7. MENU ACTIONS
            // =========================

            // Entertaste nach unten gedrückt?
            if (key == ConsoleKey.Enter)
            {
                // 👻 YIPPIE-TEST: Funktioniert die Enter-Abfrage?
                // Console.WriteLine("YIPPIE xD");
                // Console.ReadKey(true);

                switch (selectedIndex)
                {
                    case 0:
                        CharacterCreation.Show(); // Ab zur Charaktererstellung!
                        break;

                    case 1:
                        // Weiterspielen
                        Console.Clear(); // Hauptmenü wegwischen.

                        ConsoleUI.DrawHeader();
                        ConsoleUI.DrawLine();
                        ConsoleUI.DrawLine(
                            "BAUARBEITEN FÜR WEITERSPIELEN",
                            ConsoleColor.Yellow,
                            true
                        ); // Weiter spielen ... also bald.
                        ConsoleUI.DrawLine();
                        ConsoleUI.DrawLine(
                            "Beliebige Taste zum Zurückkehren",
                            ConsoleColor.DarkGray,
                            true
                        );
                        ConsoleUI.DrawFooter();

                        Console.ReadKey(true);
                        break;

                    case 2:
                        // Spiel beenden
                        menuRunning = false;
                        break;
                }
            }

            // =========================
            // 8. TEMPORARY TESTING
            // =========================

            // 👻 Debug/Test: Hat sich selectedIndex durch den Tastendruck verändert?
            // Console.WriteLine(selectedIndex);

            // Nach jedem Tastendruck beginnt die Schleife erneut,
            // solange menuRunning noch true ist.
        }
    }
}