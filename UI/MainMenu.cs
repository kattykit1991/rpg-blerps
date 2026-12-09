public static class MainMenu
{
    // =========================
    // MAIN MENU
    // =========================

    public static void Show()
    {
        string[] options =
        {
            "Neues Spiel",
            "Weiterspielen",
            "Spiel beenden"
        };

        int selectedIndex = 0;
        bool menuRunning = true;

        while (menuRunning)
        {
            Console.Clear();

            ConsoleUI.DrawHeader();
            ConsoleUI.DrawLine();
            ConsoleUI.DrawLine("RPG BLERPS", ConsoleColor.Magenta, true);
            ConsoleUI.DrawLine("Der Frost in Ader 4-B", ConsoleColor.Cyan, true);
            ConsoleUI.DrawLine();
            ConsoleUI.DrawSeparator();
            ConsoleUI.DrawLine();
            ConsoleUI.DrawLine("Willkommen, Abenteurer!", ConsoleColor.Cyan, true);
            ConsoleUI.DrawLine();
            ConsoleUI.DrawLine("Was möchtest du tun?", ConsoleColor.White, true);
            ConsoleUI.DrawLine();

            // Unsere Menüoptionen hübschig zeichnen.
            for (int i = 0; i < options.Length; i++)
            {
                if (i == selectedIndex)
                {
                    ConsoleUI.DrawLine(
                        "❯ " + options[i].PadRight(16),
                        ConsoleColor.Cyan,
                        true
                    );
                }
                else
                {
                    ConsoleUI.DrawLine(
                        "  " + options[i].PadRight(16),
                        ConsoleColor.White,
                        true
                    );
                }
            }

            ConsoleUI.DrawLine();
            ConsoleUI.DrawSeparator();

            ConsoleUI.DrawLine(
                "[↑↓] Auswählen  [ENTER] Bestätigen  [ESC] Beenden",
                ConsoleColor.DarkGray,
                true
            );

            ConsoleUI.DrawFooter();

            ConsoleKey key = Console.ReadKey(true).Key;

            // Durch unser Menü wuseln.
            if (key == ConsoleKey.UpArrow)
            {
                selectedIndex--;

                if (selectedIndex < 0)
                {
                    selectedIndex = options.Length - 1;
                }
            }
            else if (key == ConsoleKey.DownArrow)
            {
                selectedIndex++;

                if (selectedIndex >= options.Length)
                {
                    selectedIndex = 0;
                }
            }
            else if (key == ConsoleKey.Escape)
            {
                menuRunning = false;
            }
            else if (key == ConsoleKey.Enter)
            {
                switch (selectedIndex)
                {
                    case 0:
                        CharacterCreation.Show();
                        break;

                    case 1:
                        ContinueGame();
                        break;

                    case 2:
                        menuRunning = false;
                        break;
                }
            }
        }

        Console.Clear();
    }

    // =========================
    // CONTINUE GAME
    // =========================

    private static void ContinueGame()
    {
        // Unseren gespeicherten Abenteurer wieder ausbuddeln!
        SaveGame? save = SaveGameService.Load();

        if (save == null)
        {
            ShowMessage(
                "KEIN SPIELSTAND",
                "Es wurde kein lesbarer Spielstand gefunden."
            );

            return;
        }

        GameWorld world;

        try
        {
            // Die gespeicherte Spielwelt wiederherstellen.
            world = GameWorld.FromSave(save);
        }
        catch (Exception ex)
        {
            // Uppsi! Unser Spielstand enthält ungültige Daten.
            ShowMessage(
                "LADEFEHLER",
                ex.Message
            );

            return;
        }

        // Unser Abenteuer fortsetzen!
        Game.Start(world);
    }

    // =========================
    // MESSAGE SCREEN
    // =========================

    private static void ShowMessage(string title, string message)
    {
        Console.Clear();

        ConsoleUI.DrawHeader();
        ConsoleUI.DrawLine();
        ConsoleUI.DrawLine(title, ConsoleColor.Yellow, true);
        ConsoleUI.DrawLine();
        ConsoleUI.DrawSeparator();
        ConsoleUI.DrawLine();
        ConsoleUI.DrawLine(message);
        ConsoleUI.DrawLine();
        ConsoleUI.DrawSeparator();

        ConsoleUI.DrawLine(
            "[Beliebige Taste] Zurück",
            ConsoleColor.DarkGray,
            true
        );

        ConsoleUI.DrawFooter();

        Console.ReadKey(true);
    }
}