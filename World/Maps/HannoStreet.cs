public static class HannoStreet
{
    // =========================
    // MAP CREATION
    // =========================

    public static GameMap Create()
    {
        // Unser kleines Fantasy-Stadtviertel! :D
        //
        // # = Wand
        // g = Natürlicher Untergrund
        // . = Einfacher Pfad
        // s = Schneefleck
        // f = Innenraumboden
        //
        // Keine Asphaltstraße, keine Bürgersteige!

        string[] tiles =
        {
            "##################################################",
            "#gggggggggggggggggggggggggggggggggggggggggggggggg#",
            "#g######################ggggg#################ggg#",
            "#g#WWuuuuuWWuuuuuuuWWu#ggggg#WWfffffffffffWW#ggg#",
            "#g#ufffffffffffffffffu#ggggg#ffffffffffffffB#ggg#",
            "#g#uffHffffffffffTfffu#ggggg#fffffffffffffff#ggg#",
            "#g#ufffffffffffffffffu#ggggg#ffCffffffffffff#ggg#",
            "#g#########D############ggggg########D########ggg#",
            "#gggsssggg...gggggggggggggggggggggg...gggggggggg#",
            "#ggsssgggg...ggggggggggggggggggggg...ggggggggggg#",
            "#ggggggggg...........................ggggggggggg#",
            "#gggggggg..............................ggggggggg#",
            "#ggggggggg........ggggggggg......................>",
            "#ggggggggg...ggggggggggggggggggggg...............>",
            "#gggggggg...gggggggggggggggggggggggggggggggggggg#",
            "#g#######D########ggggggggggggggggggggggggggggggg#",
            "#g#ffffffffffffff#ggggggggggggggggggggggggggggggg#",
            "#g#fCffffffffffRf#ggggggggggggggggggggggsssgggggg#",
            "#g#fCffffffffffRf#gggggggggggggggggggggssssgggggg#",
            "#g################ggggggggggggggggggggggssggggggg#",
            "##################################################"
        };

        // Alle Zeilen auf dieselbe Breite bringen.
        int mapWidth = tiles.Max(row => row.Length);

        for (int y = 0; y < tiles.Length; y++)
        {
            tiles[y] = tiles[y].PadRight(mapWidth, '#');
        }

        // Unser bemaltes Karopapier bekommt seinen Steckbrief.
        return new GameMap(
            id: "hanno_street",
            name: "Eklésia - Untere Tiegel",
            description: "Frost liegt auf den Wegen. Die Aetherleitungen sind verstummt.",
            tiles: tiles,
            spawnX: 11,
            spawnY: 11
        );
    }
}