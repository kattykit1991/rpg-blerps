public static class Game
{
    // =========================
    // GAME START
    // =========================

    public static void Start(Character character)
    {
        Start(new GameWorld(character));
    }

    public static void Start(GameWorld world)
    {
        bool gameRunning = true;

        Console.Clear();
        Console.CursorVisible = false;

        try
        {
            // GAME LOOP
            while (gameRunning)
            {
                WorldRenderer.Render(world);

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

                    case ConsoleKey.E:
                        HandleInteraction(world);
                        break;

                    case ConsoleKey.I:
                        ShowInventory(world);
                        break;

                    case ConsoleKey.P:
                        SaveCurrentGame(world);
                        break;

                    case ConsoleKey.Escape:
                        gameRunning = false;
                        break;
                }
            }
        }
        finally
        {
            Console.CursorVisible = true;
            Console.Clear();
        }
    }

    // =========================
    // INVENTORY
    // =========================

    private static void ShowInventory(GameWorld world)
    {
        Character player = world.Player;

        Console.Clear();

        ConsoleUI.DrawHeader();
        ConsoleUI.DrawLine();
        ConsoleUI.DrawLine("INVENTAR", ConsoleColor.Cyan, true);
        ConsoleUI.DrawLine();
        ConsoleUI.DrawSeparator();

        ConsoleUI.DrawLine();
        ConsoleUI.DrawLine($"  Abenteurer: {player.Name}");
        ConsoleUI.DrawLine(
            $"  Aeternus-Kurante: {player.Kurante}",
            ConsoleColor.Yellow
        );
        ConsoleUI.DrawLine();
        ConsoleUI.DrawSeparator();
        ConsoleUI.DrawLine();

        // Unseren gesamten Abenteurerrucksack anzeigen!
        if (player.Inventory.Count == 0)
        {
            ConsoleUI.DrawLine("  Dein Inventar ist leer.");
        }
        else
        {
            foreach (string item in player.Inventory)
            {
                ConsoleUI.DrawLine($"  • {item}");
            }
        }

        ConsoleUI.DrawLine();
        ConsoleUI.DrawSeparator();

        ConsoleUI.DrawLine(
            "[ESC / I] Inventar schließen",
            ConsoleColor.DarkGray,
            true
        );

        ConsoleUI.DrawFooter();

        while (true)
        {
            ConsoleKey key = Console.ReadKey(true).Key;

            if (key == ConsoleKey.Escape || key == ConsoleKey.I)
            {
                break;
            }
        }

        Console.Clear();
    }

    // =========================
    // SAVE GAME
    // =========================

    private static void SaveCurrentGame(GameWorld world)
    {
        if (SaveGameService.Save(world))
        {
            ShowMessage(
                "SPIELSTAND GESPEICHERT",
                "Dein Abenteuer wurde erfolgreich gespeichert!"
            );
        }
        else
        {
            ShowMessage(
                "SPEICHERFEHLER",
                "Dein Abenteuer konnte nicht gespeichert werden."
            );
        }

        Console.Clear();
    }

    // =========================
    // PLAYER INTERACTION
    // =========================

    private static void HandleInteraction(GameWorld world)
    {
        char? tile = InteractionSystem.FindNearbyInteraction(world);

        switch (tile)
        {
            case 'H':
                TalkToHanno(world);
                break;

            case 'T':
                EnterMaintenanceShafts(world);
                break;

            case 'U':
                ReturnToWorkshop(world);
                break;

            case 'L':
                ShowMessage(
                    "DAMPFLECK",
                    "Kalter Dampf entweicht aus einer Leitung.",
                    "",
                    "Der Druck in den Leitungen scheint gestört.",
                    "Vielleicht liegt es am Hauptventil?"
                );
                break;

            case 'V':
                RepairHeating(world);
                break;

            case 'C':
                OpenChest(world);
                break;

            default:
                return;
        }

        Console.Clear();
    }

    // =========================
    // LOOT
    // =========================

    private static void OpenChest(GameWorld world)
    {
        Character player = world.Player;

        // Oberirdische und unterirdische Beute unterscheiden.
        bool underground =
            world.CurrentMap.Id == "maintenance_shafts";

        string item = underground
            ? "Gildensignet"
            : "Mechanische Ersatzteile";

        // Keine unendlich plünderbaren Truhen!
        if (player.Inventory.Contains(item))
        {
            ShowMessage(
                "TRUHE",
                "Diese Truhe wurde bereits geplündert."
            );

            return;
        }

        int kurante = underground ? 35 : 10;

        player.AddItem(item);
        player.AddKurante(kurante);
        player.AddExperience(10);

        ShowMessage(
            "BEUTE GEFUNDEN",
            "Du öffnest vorsichtig die alte Holztruhe.",
            "",
            $"+ {item}",
            $"+ {kurante} Aeternus-Kurante",
            "+ 10 Erfahrung",
            "",
            "Die Beute wurde deinem Inventar hinzugefügt."
        );
    }

    // =========================
    // MAP TRANSITIONS
    // =========================

    private static void EnterMaintenanceShafts(GameWorld world)
    {
        if (!world.Quest.QuestAccepted)
        {
            ShowMessage(
                "WARTUNGSLUKE",
                "Eine metallene Wartungsluke.",
                "Vielleicht solltest du zuerst mit Hanno sprechen."
            );

            return;
        }

        ShowMessage(
            "WARTUNGSSCHÄCHTE",
            "Du öffnest die schwere metallene Luke.",
            "Eine Leiter führt hinab in die Dunkelheit.",
            "",
            "Unter dir hörst du das Zischen alter Leitungen."
        );

        GameMap shafts = MaintenanceShafts.Create();

        world.ChangeMap(
            shafts,
            shafts.SpawnX,
            shafts.SpawnY
        );
    }

    private static void ReturnToWorkshop(GameWorld world)
    {
        GameMap street = HannoStreet.Create();

        // Den Rückkehrpunkt neben Hannos Wartungsluke suchen.
        for (int y = 0; y < street.Height; y++)
        {
            for (int x = 0; x < street.Width; x++)
            {
                if (street.GetTile(x, y) == 'T')
                {
                    if (street.IsInside(x, y + 1) &&
                        street.GetTile(x, y + 1) == 'f')
                    {
                        world.ChangeMap(street, x, y + 1);
                        return;
                    }
                }
            }
        }

        // Notfallblerp!
        world.ChangeMap(
            street,
            street.SpawnX,
            street.SpawnY
        );
    }

    // =========================
    // COMBAT
    // =========================

    private static bool FightRustNager(GameWorld world)
    {
        Character player = world.Player;

        int enemyHealth = 15;

        string combatMessage =
            "Ein Rost-Nager springt hinter dem Ventil hervor!";

        // Unser kleines rundenbasiertes Kampfsystem.
        while (player.Health > 0 && enemyHealth > 0)
        {
            Console.Clear();

            ConsoleUI.DrawHeader();
            ConsoleUI.DrawLine();
            ConsoleUI.DrawLine(
                "KAMPF - ROST-NAGER",
                ConsoleColor.Red,
                true
            );
            ConsoleUI.DrawLine();
            ConsoleUI.DrawSeparator();

            ConsoleUI.DrawLine();
            ConsoleUI.DrawLine(
                $"{player.Name}: {player.Health}/{player.MaxHealth} HP",
                ConsoleColor.Cyan
            );

            ConsoleUI.DrawLine(
                $"Rost-Nager: {enemyHealth}/15 HP",
                ConsoleColor.Red
            );

            ConsoleUI.DrawLine();
            ConsoleUI.DrawLine(combatMessage);
            ConsoleUI.DrawLine();
            ConsoleUI.DrawSeparator();

            ConsoleUI.DrawLine("  [1] Angreifen");
            ConsoleUI.DrawLine("  [2] Pfadfähigkeit einsetzen");
            ConsoleUI.DrawLine("  [3] Fliehen");
            ConsoleUI.DrawLine();

            ConsoleUI.DrawFooter();

            ConsoleKey key = Console.ReadKey(true).Key;

            int damage;

            if (key == ConsoleKey.D1 ||
                key == ConsoleKey.NumPad1)
            {
                damage = Random.Shared.Next(3, 7);

                combatMessage =
                    $"Dein Angriff verursacht {damage} Schaden.";
            }
            else if (key == ConsoleKey.D2 ||
                     key == ConsoleKey.NumPad2)
            {
                // Jeder Pfad bekommt eine eigene Fähigkeit.
                string ability = player.Path switch
                {
                    "Aegis-Ritter" => "Schildschlag",
                    "Aether-Evokator" => "Aetherstoß",
                    "Chronik-Schatten" => "Schattenschlag",
                    _ => "Spezialangriff"
                };

                damage = Random.Shared.Next(4, 9);

                combatMessage =
                    $"{ability} verursacht {damage} Schaden.";
            }
            else if (key == ConsoleKey.D3 ||
                     key == ConsoleKey.NumPad3 ||
                     key == ConsoleKey.Escape)
            {
                ShowMessage(
                    "GEFLOHEN",
                    "Du ziehst dich vom Hauptventil zurück."
                );

                return false;
            }
            else
            {
                continue;
            }

            enemyHealth -= damage;

            // Nur lebende Gegner können zurückschlagen.
            if (enemyHealth > 0)
            {
                int enemyDamage = Random.Shared.Next(1, 5);

                player.Health = Math.Max(
                    0,
                    player.Health - enemyDamage
                );

                combatMessage +=
                    $" Gegenschlag: {enemyDamage} HP.";
            }
        }

        if (player.Health <= 0)
        {
            // Unser Abenteurer soll weiterspielen können.
            player.Health = player.MaxHealth;

            ReturnToWorkshop(world);

            ShowMessage(
                "NIEDERLAGE",
                "Du hast den Kampf verloren.",
                "",
                "Du erwachst wieder in Hannos Werkstatt.",
                "Deine Lebenspunkte wurden wiederhergestellt."
            );

            return false;
        }

        player.AddItem("Rost-Nager-Zahn");
        player.AddExperience(40);

        ShowMessage(
            "KAMPF GEWONNEN",
            "Der Rost-Nager ist besiegt!",
            "",
            "+ Rost-Nager-Zahn",
            "+ 40 Erfahrung"
        );

        return true;
    }

    // =========================
    // HEATING REPAIR
    // =========================

    private static void RepairHeating(GameWorld world)
    {
        if (world.Quest.HeatingRepaired)
        {
            ShowMessage(
                "HAUPTVENTIL",
                "Das Hauptventil funktioniert wieder.",
                "Warmer Aether strömt durch die Leitungen."
            );

            return;
        }

        // Der Rost-Nager bewacht das Hauptventil.
        // Ein bereits besiegter Gegner erscheint nicht erneut.
        if (!world.Player.Inventory.Contains("Rost-Nager-Zahn"))
        {
            if (!FightRustNager(world))
            {
                return;
            }
        }

        Console.Clear();

        ConsoleUI.DrawHeader();
        ConsoleUI.DrawLine();
        ConsoleUI.DrawLine("HAUPTVENTIL", ConsoleColor.Cyan, true);
        ConsoleUI.DrawLine();
        ConsoleUI.DrawSeparator();
        ConsoleUI.DrawLine();

        ConsoleUI.DrawLine("Das Hauptventil ist blockiert.");
        ConsoleUI.DrawLine("Ein Fremdkörper verhindert den Aetherfluss.");
        ConsoleUI.DrawLine();
        ConsoleUI.DrawLine("Du entdeckst einen violetten Kristallsplitter");
        ConsoleUI.DrawLine("zwischen den mechanischen Bauteilen.");

        ConsoleUI.DrawLine();
        ConsoleUI.DrawSeparator();
        ConsoleUI.DrawLine();
        ConsoleUI.DrawLine("  [1] Blockade entfernen.", ConsoleColor.Cyan);
        ConsoleUI.DrawLine("  [2] Ventil in Ruhe lassen.");
        ConsoleUI.DrawLine();
        ConsoleUI.DrawFooter();

        while (true)
        {
            ConsoleKey key = Console.ReadKey(true).Key;

            if (key == ConsoleKey.D1 ||
                key == ConsoleKey.NumPad1)
            {
                world.Quest.HeatingRepaired = true;

                // Der Kristallsplitter landet wirklich im Inventar.
                world.Player.AddItem("Violetter Kristallsplitter");
                world.Player.AddExperience(20);

                ShowMessage(
                    "AETHERFLUSS WIEDERHERGESTELLT",
                    "Du entfernst vorsichtig den Kristallsplitter.",
                    "",
                    "Die Leitungen beginnen leise zu summen.",
                    "Warmer Aether strömt wieder durch Ader 4-B.",
                    "",
                    "+ Violetter Kristallsplitter",
                    "+ 20 Erfahrung",
                    "",
                    "Kehre zu Hanno zurück!"
                );

                return;
            }

            if (key == ConsoleKey.D2 ||
                key == ConsoleKey.NumPad2 ||
                key == ConsoleKey.Escape)
            {
                return;
            }
        }
    }

    // =========================
    // HANNO - QUEST DIALOGUE
    // =========================

    private static void TalkToHanno(GameWorld world)
    {
        if (world.Quest.RewardReceived)
        {
            ShowMessage(
                "HANNO",
                "Endlich wieder warme Finger!",
                "Vielen Dank für deine Hilfe, Abenteurer."
            );

            return;
        }

        if (world.Quest.HeatingRepaired)
        {
            world.Quest.RewardReceived = true;

            // Unsere Questbelohnung wirklich vergeben!
            world.Player.AddItem("Hannos Präzisions-Brille");
            world.Player.AddExperience(50);

            ShowMessage(
                "QUEST ABGESCHLOSSEN",
                "Der Frost in Ader 4-B",
                "",
                "Hanno strahlt dich erleichtert an.",
                "\"Die Heizung funktioniert wieder!\"",
                "",
                "\"Aber dieser Kristallsplitter ... seltsam.\"",
                "\"Das war vielleicht gar kein Unfall.\"",
                "",
                "BELOHNUNG:",
                "+ Hannos Präzisions-Brille",
                "+ 50 Erfahrung",
                "",
                "Vielen Dank für dein Abenteuer!"
            );

            return;
        }

        if (world.Quest.QuestAccepted)
        {
            ShowMessage(
                "HANNO",
                "Hast du schon etwas herausfinden können?",
                "Die Wartungsluke ist hier in meiner Werkstatt.",
                "Pass dort unten gut auf dich auf!"
            );

            return;
        }

        Console.Clear();

        ConsoleUI.DrawHeader();
        ConsoleUI.DrawLine();
        ConsoleUI.DrawLine("HANNO - UHRMACHER", ConsoleColor.Cyan, true);
        ConsoleUI.DrawLine();
        ConsoleUI.DrawSeparator();
        ConsoleUI.DrawLine();

        ConsoleUI.DrawLine("Der alte Uhrmacher reibt seine kalten Hände.");
        ConsoleUI.DrawLine();

        ConsoleUI.DrawLine("\"Seit die Aetherheizung ausgefallen ist,");
        ConsoleUI.DrawLine("friert hier das ganze Viertel.\"");
        ConsoleUI.DrawLine();
        ConsoleUI.DrawLine("\"Unter meiner Werkstatt liegt eine");
        ConsoleUI.DrawLine("Wartungsluke. Sie führt hinunter zu den");
        ConsoleUI.DrawLine("Leitungen von Ader 4-B.\"");
        ConsoleUI.DrawLine();
        ConsoleUI.DrawLine("\"Könntest du nachsehen, was dort los ist?\"");

        ConsoleUI.DrawLine();
        ConsoleUI.DrawSeparator();

        ConsoleUI.DrawLine(
            "QUEST: Der Frost in Ader 4-B",
            ConsoleColor.Yellow,
            true
        );

        ConsoleUI.DrawSeparator();
        ConsoleUI.DrawLine();
        ConsoleUI.DrawLine("  [1] Ich werde nachsehen.", ConsoleColor.Cyan);
        ConsoleUI.DrawLine("  [2] Vielleicht später.");
        ConsoleUI.DrawLine();
        ConsoleUI.DrawFooter();

        while (true)
        {
            ConsoleKey key = Console.ReadKey(true).Key;

            if (key == ConsoleKey.D1 ||
                key == ConsoleKey.NumPad1)
            {
                world.Quest.QuestAccepted = true;

                ShowMessage(
                    "QUEST ANGENOMMEN",
                    "Der Frost in Ader 4-B",
                    "",
                    "Untersuche die Wartungsschächte",
                    "und finde die Ursache der Störung."
                );

                return;
            }

            if (key == ConsoleKey.D2 ||
                key == ConsoleKey.NumPad2 ||
                key == ConsoleKey.Escape)
            {
                return;
            }
        }
    }

    // =========================
    // REUSABLE MESSAGE SCREEN
    // =========================

    private static void ShowMessage(string title, params string[] lines)
    {
        Console.Clear();

        ConsoleUI.DrawHeader();
        ConsoleUI.DrawLine();
        ConsoleUI.DrawLine(title, ConsoleColor.Cyan, true);
        ConsoleUI.DrawLine();
        ConsoleUI.DrawSeparator();
        ConsoleUI.DrawLine();

        foreach (string line in lines)
        {
            ConsoleUI.DrawLine(line);
        }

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