public class CharacterCreation
{
    public static void Show()
    {
        // =========================
        // NAMENSEINGABE
        // =========================

        string characterName = "";
        bool invalidName = false;

        while (string.IsNullOrWhiteSpace(characterName))
        {
            Console.Clear(); // Hauptmenü wegwischen :D

            ConsoleUI.DrawHeader();
            ConsoleUI.DrawLine();
            ConsoleUI.DrawLine("RPG BLERPS", ConsoleColor.Magenta, true);
            ConsoleUI.DrawLine("Der Frost in Ader 4-B", ConsoleColor.Cyan, true);
            ConsoleUI.DrawLine();
            ConsoleUI.DrawSeparator();

            ConsoleUI.DrawLine();
            ConsoleUI.DrawLine("CHARAKTERERSTELLUNG", ConsoleColor.White, true);
            ConsoleUI.DrawLine();
            ConsoleUI.DrawLine("  Wie heißt dein Abenteurer?");
            ConsoleUI.DrawLine(); // Bisschen Luft zum Atmen.

            // Position unseres Eingabefeldes merken.
            int inputY = Console.CursorTop;

            ConsoleUI.DrawLine("  Name: ");
            ConsoleUI.DrawLine();

            // Namenlose Blerps sind nicht erlaubt.
            if (invalidName)
            {
                ConsoleUI.DrawLine(
                    "  Dein Abenteurer braucht einen Namen!",
                    ConsoleColor.Red
                );
            }
            else
            {
                ConsoleUI.DrawLine();
            }

            ConsoleUI.DrawLine();
            ConsoleUI.DrawSeparator();
            ConsoleUI.DrawLine(
                "[ENTER] Bestätigen",
                ConsoleColor.DarkGray,
                true
            );
            ConsoleUI.DrawFooter();

            // Namen innerhalb des Rahmens einsammeln.
            characterName = ConsoleUI.DrawInput(9, inputY, 30);

            invalidName = string.IsNullOrWhiteSpace(characterName);
        }

        // =========================
        // PFADAUSWAHL
        // =========================

        string[] paths =
        {
            "Aegis-Ritter       (Kampf)",
            "Aether-Evokator    (Magie)",
            "Chronik-Schatten   (Stealth)"
        };

        // Reine Pfadnamen für den Charakterbogen.
        string[] pathNames =
        {
            "Aegis-Ritter",
            "Aether-Evokator",
            "Chronik-Schatten"
        };

        int selectedIndex = 0;
        bool pathSelectionRunning = true;

        while (pathSelectionRunning)
        {
            Console.Clear(); // Screen frisch zeichnen.

            ConsoleUI.DrawHeader();
            ConsoleUI.DrawLine();
            ConsoleUI.DrawLine("RPG BLERPS", ConsoleColor.Magenta, true);
            ConsoleUI.DrawLine("Der Frost in Ader 4-B", ConsoleColor.Cyan, true);
            ConsoleUI.DrawLine();
            ConsoleUI.DrawSeparator();

            ConsoleUI.DrawLine();
            ConsoleUI.DrawLine("CHARAKTERERSTELLUNG", ConsoleColor.White, true);
            ConsoleUI.DrawLine();

            ConsoleUI.DrawLine($"  Name: {characterName}", ConsoleColor.Cyan);
            ConsoleUI.DrawLine();
            ConsoleUI.DrawLine("  Wähle deinen Pfad:");
            ConsoleUI.DrawLine();

            // Unsere drei Pfade anzeigen.
            for (int i = 0; i < paths.Length; i++)
            {
                if (i == selectedIndex)
                {
                    ConsoleUI.DrawLine(
                        $"  ❯ {paths[i]}",
                        ConsoleColor.Cyan
                    );
                }
                else
                {
                    ConsoleUI.DrawLine($"    {paths[i]}");
                }
            }

            ConsoleUI.DrawLine();
            ConsoleUI.DrawSeparator();

            ConsoleUI.DrawLine(
                "[↑↓] Auswählen  [ENTER] Bestätigen",
                ConsoleColor.DarkGray,
                true
            );

            ConsoleUI.DrawFooter();

            // Welche Taste hat Kat gedrückt?
            ConsoleKey key = Console.ReadKey(true).Key;

            switch (key)
            {
                case ConsoleKey.UpArrow:
                    if (selectedIndex > 0)
                        selectedIndex--;
                    break;

                case ConsoleKey.DownArrow:
                    if (selectedIndex < paths.Length - 1)
                        selectedIndex++;
                    break;

                case ConsoleKey.Enter:
                    pathSelectionRunning = false;
                    break;
            }
        }

        // =========================
        // CHARACTER CREATION
        // =========================

        // Unser Abenteurer wird geboren! :D
        Character character = new Character(
            characterName,
            pathNames[selectedIndex]
        );

        // TESTBLERP: Wurde unser Charakter richtig erstellt?
        Console.Clear();

        ConsoleUI.DrawHeader();
        ConsoleUI.DrawLine();
        ConsoleUI.DrawLine("RPG BLERPS", ConsoleColor.Magenta, true);
        ConsoleUI.DrawLine("Der Frost in Ader 4-B", ConsoleColor.Cyan, true);
        ConsoleUI.DrawLine();
        ConsoleUI.DrawSeparator();

        ConsoleUI.DrawLine();
        ConsoleUI.DrawLine("CHARAKTER ERSTELLT!", ConsoleColor.Green, true);
        ConsoleUI.DrawLine();

        ConsoleUI.DrawLine($"  Name: {character.Name}");
        ConsoleUI.DrawLine($"  Pfad: {character.Path}");

        ConsoleUI.DrawLine();
        ConsoleUI.DrawLine("Dein Abenteuer wartet auf dich!", ConsoleColor.Cyan, true);
        ConsoleUI.DrawLine();

        ConsoleUI.DrawSeparator();
        ConsoleUI.DrawLine(
            "Beliebige Taste zum Fortfahren",
            ConsoleColor.DarkGray,
            true
        );

        ConsoleUI.DrawFooter();

        Console.ReadKey(true);

        // Unser Abenteurer betritt endlich Eklésia! :D
        Game.Start(character);
    }
}