public static class MaintenanceShafts
{
    // =========================
    // MAP CREATION
    // =========================

    public static GameMap Create()
    {
        // Unser kleines unterirdisches Aetherleitungssystem.
        //
        // # = Wand
        // f = Begehbarer Boden
        // D = Tür
        // P = Aetherleitung
        // L = Dampfleck
        // V = Hauptventil
        // U = Rückweg zu Hanno
        // C = Truhe

        string[] tiles =
        {
            "##################################################",
            "#PPPPPPPPPPPPPPPPPPPPPPPPPPPPPPPPPPPPPPPPPPPPPPPP#",
            "#PffffffffffffffffffffffffffffffffffffffffffffffP#",
            "#PffffffffffffffffffffffffffffffffffffffffffffffP#",
            "#Pfffffff###########fffffff###########ffffffffffP#",
            "#Pfffffff#fffffffff#fffffff#fffffffff#ffffffffffP#",
            "#Pfffffff#ffffCffff#fffffff#ffffVffff#ffffffffffP#",
            "#Pfffffff#fffffffff#fffffff#fffffffff#ffffffffffP#",
            "#Pfffffff#####D#####fffffff#####D#####ffffffffffP#",
            "#PffffffffffffffffffffffffffffffffffffffffffffffP#",
            "#PffffffffffffffffffffffffffffffffffffffffffffffP#",
            "#PPPPPPffffffffffffLffffffffffffPPPPPPPPPPPPPPPP#",
            "#PffffffffffffffffffffffffffffffffffffffffffffffP#",
            "#PffffffffffffffffffffffffffffffffffffffffffffffP#",
            "#Pfffffff#############################ffffffffffP#",
            "#PffffffffffffffffffffffffffffffffffffffffffffffP#",
            "#PffffffffffffffffffffffffffffffffffffffffffffffP#",
            "#PffffffffffffffffffffffffffffffffffffffffffffffP#",
            "#PffffUfffffffffffffffffffffffffffffffffffffffffP#",
            "#PPPPPPPPPPPPPPPPPPPPPPPPPPPPPPPPPPPPPPPPPPPPPPPP#",
            "##################################################"
        };

        // Alle Kartenzeilen auf dieselbe Breite bringen.
        int mapWidth = tiles.Max(row => row.Length);

        for (int y = 0; y < tiles.Length; y++)
        {
            tiles[y] = tiles[y].PadRight(mapWidth, '#');
        }

        // Unserer unterirdischen Karte einen Steckbrief geben.
        return new GameMap(
            id: "maintenance_shafts",
            name: "Wartungsschächte - Ader 4-B",
            description: "Kalter Dampf zischt aus den alten Aetherleitungen.",
            tiles: tiles,
            spawnX: 6,
            spawnY: 17
        );
    }
}