public static class InteractionSystem
{
    // =========================
    // INTERACTION DETECTION
    // =========================

    public static char? FindNearbyInteraction(GameWorld world)
    {
        // Die vier Nachbarkästchen unseres Abenteurers.
        (int X, int Y)[] directions =
        {
            (0, -1), // Oben
            (0, 1),  // Unten
            (-1, 0), // Links
            (1, 0)   // Rechts
        };

        foreach (var direction in directions)
        {
            int x = world.PlayerX + direction.X;
            int y = world.PlayerY + direction.Y;

            // Nicht außerhalb des Karopapiers suchen!
            if (!world.CurrentMap.IsInside(x, y))
            {
                continue;
            }

            char tile = world.CurrentMap.GetTile(x, y);

            // Haben wir etwas Interessantes gefunden?
            if (IsInteractive(tile))
            {
                return tile;
            }
        }

        // Nichts Interessantes in Reichweite.
        return null;
    }

    // =========================
    // INTERACTIVE TILES
    // =========================

    private static bool IsInteractive(char tile)
    {
        return tile switch
        {
            'H' => true, // Hanno
            'T' => true, // Wartungsluke
            'C' => true, // Truhe

            _ => false
        };
    }

    // =========================
    // INTERACTION HINTS
    // =========================

    public static string GetHint(GameWorld world)
    {
        char? tile = FindNearbyInteraction(world);

        return tile switch
        {
            'H' => "[E] Mit Hanno sprechen",
            'T' => "[E] Wartungsluke untersuchen",
            'C' => "[E] Truhe durchsuchen",

            _ => ""
        };
    }
}