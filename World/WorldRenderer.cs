using System.Text;

public static class WorldRenderer
{
    // =========================
    // COLOR PALETTE
    // =========================

    private const string Reset = "\u001b[0m";

    private const string Copper = "190;132;85";
    private const string Gold = "231;190;112";
    private const string Cream = "224;218;201";
    private const string Cyan = "105;211;208";
    private const string Muted = "112;132;151";

    private const string Dark = "19;26;38";
    private const string Stone = "45;55;70";
    private const string Grass = "31;57;48";
    private const string Wood = "77;54;42";

    // =========================
    // MAIN RENDERER
    // =========================

    public static void Render(GameWorld world)
    {
        GameMap map = world.CurrentMap;

        // Unser gesamtes Bild erstmal zusammensetzen.
        StringBuilder screen = new StringBuilder();

        // =========================
        // HEADER
        // =========================

        screen.AppendLine(Paint(
            " EAvA  /  RPG BLERPS",
            Gold,
            Dark
        ));

        screen.AppendLine(Paint(
            $" {map.Name.ToUpper()}",
            Cyan,
            Dark
        ));

        screen.AppendLine();

        // =========================
        // MAP & CHARACTER SIDEBAR
        // =========================

        for (int y = 0; y < map.Height; y++)
        {
            screen.Append(Paint("│", Copper, Dark));

            for (int x = 0; x < map.Width; x++)
            {
                // Steht unser Abenteurer auf diesem Tile?
                if (x == world.PlayerX && y == world.PlayerY)
                {
                    screen.Append(Paint(
                        "@ ",
                        "255;245;200",
                        "65;105;115"
                    ));
                }
                else
                {
                    char tile = map.GetTile(x, y);

                    screen.Append(RenderTile(tile, x, y, map.Id));
                }
            }

            screen.Append(Paint("│", Copper, Dark));

            // Charakterübersicht neben der Karte.
            screen.Append(RenderSidebar(world, y));

            screen.AppendLine();
        }

        // =========================
        // CHRONICLE
        // =========================

        screen.AppendLine();

        screen.AppendLine(Paint(
            " ─── WERKHOF-CHRONIK ───────────────────",
            Copper,
            Dark
        ));

        string description = world.Quest.HeatingRepaired
            ? "Die Aetherleitungen summen wieder."
            : map.Description;

        screen.AppendLine(Paint(
            $" {description}".PadRight(80),
            Cream,
            Dark
        ));

        // =========================
        // INTERACTION HINT
        // =========================

        string interactionHint = InteractionSystem.GetHint(world);

        screen.AppendLine(Paint(
            $" {interactionHint}".PadRight(80),
            Gold,
            Dark
        ));

        screen.AppendLine();

        screen.AppendLine(Paint(
            " [WASD / Pfeile] Bewegen   [E] Interagieren   [I] Inventar   [P] Speichern   [ESC] Hauptmenü",
            Muted,
            Dark
        ));

        // Fertiges Bild auf einmal ausgeben.
        Console.SetCursorPosition(0, 0);
        Console.Write(screen.ToString());
    }

    // =========================
    // TILE RENDERING
    // =========================

    private static string RenderTile(
        char tile,
        int x,
        int y,
        string mapId)
    {
        bool underground = mapId == "maintenance_shafts";

        return tile switch
        {
            // Unterirdische Steinmauern.
            '#' when underground =>
                Paint("▓▓", "91;101;113", "40;46;54"),

            // Alte Mauern mit klaren Bronzekonturen.
            '#' => Paint("══", "155;119;83", "65;57;51"),

            // Fenster mit schwachem Aetherlicht.
            'W' => Paint("▪▪", "153;219;230", "37;76;91"),

            // Schwere Holztüren.
            'D' => Paint("▥ ", Gold, Wood),

            // Einfacher Erdpfad.
            '.' => Paint("· ", "115;105;87", "78;70;59"),

            // Schneeflecken.
            's' => Paint("  ", "170;195;208", "139;163;177"),

            // Frostiger Naturboden.
            'g' => Paint(
                (x * 3 + y * 7) % 29 == 0 ? "♣ " : "  ",
                "108;137;126",
                "34;49;47"
            ),

            // Kalter Steinboden.
            'f' when underground =>
                Paint("· ", "73;86;99", "35;42;51"),

            // Warme Holzdielen.
            'f' => Paint("─ ", "110;80;57", "66;47;37"),

            // Hannos Uhrmacherinventar.
            'u' => Paint("▤ ", Gold, "83;57;40"),

            // Unser frierender Uhrmacher.
            'H' => Paint("H ", Cyan, Wood),

            // Metallene Wartungsluke.
            'T' => Paint("▣ ", "145;193;208", "42;55;68"),

            // Loot-Truhe.
            'C' => Paint("▣ ", Gold, Wood),

            // Bett mit Stoffdecke.
            'B' => Paint("▰ ", "173;146;191", Wood),

            // Alte Holzfässer.
            'R' => Paint("○ ", Copper, Wood),

            // Übergang zum Marktplatz.
            '>' => Paint("» ", Cyan, "78;70;59"),

            // =========================
            // UNDERGROUND TILES
            // =========================

            'P' => Paint("══", Copper, "54;43;36"),

            'L' => Paint("≈≈", "175;225;240", Stone),

            'V' => Paint("⊕ ", Gold, Stone),

            'U' => Paint("▥ ", Cyan, Stone),

            // Unbekanntes Tile? Kleiner Fehlerblerp!
            _ => Paint("? ", "255;80;80", Dark)
        };
    }

    // =========================
    // CHARACTER SIDEBAR
    // =========================

    private static string RenderSidebar(GameWorld world, int row)
    {
        Character player = world.Player;

        string text = row switch
        {
            0 => "  ── ABENTEURER ──",

            2 => $"  {player.Name}",
            3 => $"  {player.Path}",
            4 => $"  Level {player.Level}",

            6 => "  LEBEN",
            7 => $"  {CreateBar(player.Health, player.MaxHealth)}",
            8 => $"  {player.Health}/{player.MaxHealth} HP",

            10 => "  ERFAHRUNG",
            11 => $"  {CreateBar(player.Experience, 100)}",
            12 => $"  {player.Experience}/100 XP",

            14 => $"  KURANTE: {player.Kurante}",

            16 => "  ── INVENTAR ──",

            // Die ersten vier Gegenstände unseres Rucksacks.
            17 => GetInventoryLine(player, 0),
            18 => GetInventoryLine(player, 1),
            19 => GetInventoryLine(player, 2),
            20 => GetInventoryLine(player, 3),

            _ => ""
        };

        string color = row switch
        {
            0 or 16 => Gold,
            2 => Cyan,
            6 or 10 => Copper,
            7 => "210;100;110",
            11 => Cyan,
            14 => Gold,
            _ => Cream
        };

        // Lange Texte dürfen unsere Sidebar nicht sprengen.
        if (text.Length > 32)
        {
            text = text.Substring(0, 29) + "...";
        }

        return Paint(text.PadRight(32), color, Dark);
    }

    // =========================
    // INVENTORY DISPLAY
    // =========================

    private static string GetInventoryLine(
        Character player,
        int index)
    {
        if (index < player.Inventory.Count)
        {
            return $"  • {player.Inventory[index]}";
        }

        if (index == 0)
        {
            return "  (Leer)";
        }

        return "";
    }

    // =========================
    // PROGRESS BAR
    // =========================

    private static string CreateBar(int current, int maximum)
    {
        // Unsere kleinen Lebens- und Erfahrungsbalken.
        const int barWidth = 20;

        if (maximum <= 0)
        {
            return new string('░', barWidth);
        }

        double percentage = (double)current / maximum;

        int filled = Math.Clamp(
            (int)(percentage * barWidth),
            0,
            barWidth
        );

        return new string('█', filled)
             + new string('░', barWidth - filled);
    }

    // =========================
    // ANSI COLOR HELPER
    // =========================

    private static string Paint(
        string text,
        string foreground,
        string background)
    {
        string fg = $"\u001b[38;2;{foreground}m";

        string bg = $"\u001b[48;2;{background}m";

        return $"{fg}{bg}{text}{Reset}";
    }
}