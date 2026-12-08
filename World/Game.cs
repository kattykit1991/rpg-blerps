public static class Game
{
    // =========================
    // GAME START
    // =========================

    public static void Start(Character character)
    {
        // Unsere Spielwelt mit dem erstellten Charakter erschaffen.
        GameWorld world = new GameWorld(character);

        bool gameRunning = true;

        Console.Clear();

        // Cursor verstecken, damit er nicht über die Map blinkert.
        Console.CursorVisible = false;

        try
        {
            // =========================
            // GAME LOOP
            // =========================

            while (gameRunning)
            {
                // Unsere aktuelle Spielwelt hübschig zeichnen.
                WorldRenderer.Render(world);

                // Welche Taste hat Kat gedrückt?
                ConsoleKey key = Console.ReadKey(true).Key;

                switch (key)
                {
                    // Nach oben wuseln.
                    case ConsoleKey.W:
                    case ConsoleKey.UpArrow:
                        world.TryMove(0, -1);
                        break;

                    // Nach unten wuseln.
                    case ConsoleKey.S:
                    case ConsoleKey.DownArrow:
                        world.TryMove(0, 1);
                        break;

                    // Nach links wuseln.
                    case ConsoleKey.A:
                    case ConsoleKey.LeftArrow:
                        world.TryMove(-1, 0);
                        break;

                    // Nach rechts wuseln.
                    case ConsoleKey.D:
                    case ConsoleKey.RightArrow:
                        world.TryMove(1, 0);
                        break;

                    // Mit unserer Umgebung interagieren.
                    case ConsoleKey.E:
                        HandleInteraction(world);
                        break;

                    // Zurück ins Hauptmenü.
                    case ConsoleKey.Escape:
                        gameRunning = false;
                        break;
                }
            }
        }
        finally
        {
            // Unseren Cursor wieder aus seinem Versteck holen.
            Console.CursorVisible = true;

            Console.Clear();
        }
    }

    // =========================
    // PLAYER INTERACTION
    // =========================

    private static void HandleInteraction(GameWorld world)
    {
        // Was befindet sich neben unserem Abenteurer?
        char? tile = InteractionSystem.FindNearbyInteraction(world);

        // Nüscht gefunden? Dann passiert auch nüscht.
        if (tile == null)
        {
            return;
        }

        // Passende Interaktion auswählen.
        string title = "";
        string message = "";

        switch (tile)
        {
            case 'H':
                title = "HANNO";
                message = "Hanno schaut dich an.";
                break;

            case 'T':
                title = "WARTUNGSLUKE";
                message = "Eine metallene Wartungsluke.";
                break;

            case 'C':
                title = "TRUHE";
                message = "Eine alte Holztruhe.";
                break;

            default:
                return;
        }

        // Unseren kleinen Interaktionsbildschirm öffnen.
        Console.Clear();

        ConsoleUI.DrawHeader();
        ConsoleUI.DrawLine();
        ConsoleUI.DrawLine(title, ConsoleColor.Cyan, true);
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

        // Warten, bis Kat weiterwuseln möchte.
        Console.ReadKey(true);

        // Platz für unsere Welt schaffen.
        Console.Clear();
    }
}