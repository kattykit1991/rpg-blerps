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

                    screen.Append(RenderTile(tile, x, y));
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

        screen.AppendLine(Paint(
            $" {map.Description}",
            Cream,
            Dark
        ));

        // =========================
        // INTERACTION HINT
        // =========================

        // Gibt es etwas Interessantes in unserer Nähe?
        string interactionHint = InteractionSystem.GetHint(world);

        // Passenden Hinweis anzeigen.
        // Leere Zeichen überschreiben den alten Hinweis,
        // wenn unser Abenteurer wieder wegwuselt.
        screen.AppendLine(Paint(
            $" {interactionHint}".PadRight(70),
            Gold,
            Dark
        ));

        screen.AppendLine();

        screen.AppendLine(Paint(
            " [WASD / Pfeile] Bewegen   [E] Interagieren   [ESC] Hauptmenü",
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

    private static string RenderTile(char tile, int x, int y)
    {
        // Ruhige Farben statt Pixelkonfetti! :D

        return tile switch
        {
            // Alte Mauern mit klaren Bronzekonturen.
            '#' => Paint("══", "155;119;83", "65;57;51"),

            // Fenster mit schwachem Aetherlicht.
            'W' => Paint("▪▪", "153;219;230", "37;76;91"),

            // Schwere Holztüren.
            'D' => Paint("▥ ", Gold, Wood),

            // Einfacher, festgetretener Erdpfad.
            '.' => Paint("· ", "115;105;87", "78;70;59"),

            // Bewusst platzierte Schneeflecken.
            's' => Paint("  ", "170;195;208", "139;163;177"),

            // Ruhiger, frostiger Naturboden.
            // Nur vereinzelt kleine Pflanzen.
            'g' => Paint(
                (x * 3 + y * 7) % 29 == 0 ? "♣ " : "  ",
                "108;137;126",
                "34;49;47"
            ),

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

            // Unbekanntes Tile? Kleiner Fehlerblerp!
            _ => Paint("? ", "255;80;80", Dark)
        };
    }

    // =========================
    // CHARACTER SIDEBAR
    // =========================

    private static string RenderSidebar(GameWorld world, int row)
    {
        string text = row switch
        {
            0 => "  ── ABENTEURER ──",
            2 => $"  {world.Player.Name}",
            3 => $"  {world.Player.Path}",

            5 => "  LEBEN",
            6 => "  Noch nicht verfügbar",

            8 => "  ERFAHRUNG",
            9 => "  Noch nicht verfügbar",

            11 => "  KURANTE",
            12 => "  Noch nicht verfügbar",

            14 => "  ── STEUERUNG ──",
            16 => "  WASD / Pfeiltasten",
            17 => "  Bewegen",
            18 => "  E - Interagieren",
            19 => "  ESC - Hauptmenü",

            _ => ""
        };

        string color = row switch
        {
            0 or 14 => Gold,
            2 => Cyan,
            5 or 8 or 11 => Copper,
            _ => Cream
        };

        return Paint(text.PadRight(32), color, Dark);
    }

    // =========================
    // ANSI COLOR HELPER
    // =========================

    private static string Paint(
        string text,
        string foreground,
        string background)
    {
        // Vordergrundfarbe setzen.
        string fg = $"\u001b[38;2;{foreground}m";

        // Hintergrundfarbe setzen.
        string bg = $"\u001b[48;2;{background}m";

        // Text einfärben und danach Farben zurücksetzen.
        return $"{fg}{bg}{text}{Reset}";
    }
}