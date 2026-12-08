public class GameWorld
{
    // =========================
    // WORLD STATE
    // =========================

    // Auf welchem Karopapier wuseln wir gerade herum?
    public GameMap CurrentMap { get; private set; }

    // Unser frisch erstellter Abenteurer.
    public Character Player { get; }

    // Position unseres kleinen @.
    public int PlayerX { get; private set; }
    public int PlayerY { get; private set; }

    // =========================
    // CONSTRUCTOR
    // =========================

    public GameWorld(Character player)
    {
        Player = player;

        // Jedes neue Abenteuer beginnt bei Hanno.
        CurrentMap = HannoStreet.Create();

        // Abenteurer auf den Spawnpunkt setzen.
        PlayerX = CurrentMap.SpawnX;
        PlayerY = CurrentMap.SpawnY;
    }

    // =========================
    // PLAYER MOVEMENT
    // =========================

    public bool TryMove(int deltaX, int deltaY)
    {
        // Wo möchten unsere Beinchen hin?
        int newX = PlayerX + deltaX;
        int newY = PlayerY + deltaY;

        // Nicht vom Karopapier herunterfallen!
        if (!CurrentMap.IsInside(newX, newY))
        {
            return false;
        }

        // Steht uns etwas im Weg?
        char targetTile = CurrentMap.GetTile(newX, newY);

        if (!IsWalkable(targetTile))
        {
            return false;
        }

        // Wuselbewegung erfolgreich!
        PlayerX = newX;
        PlayerY = newY;

        return true;
    }

    // =========================
    // COLLISION
    // =========================

    private bool IsWalkable(char tile)
    {
        // Auf diesen Tiles dürfen wir herumwuseln.
        return tile switch
        {
            '.' => true, // Straße
            'g' => true, // Grünfläche
            's' => true, // Gehweg
            'f' => true, // Innenraumboden
            'D' => true, // Tür

            // Alles andere blockiert uns erstmal.
            _ => false
        };
    }

    // =========================
    // MAP TRANSITION
    // =========================

    public void ChangeMap(GameMap newMap, int spawnX, int spawnY)
    {
        // Nicht versehentlich außerhalb der neuen Map landen.
        if (!newMap.IsInside(spawnX, spawnY))
        {
            throw new ArgumentException("Ungültiger Kartenübergang!");
        }

        if (!IsWalkable(newMap.GetTile(spawnX, spawnY)))
        {
            throw new ArgumentException("Spawnpunkt ist nicht begehbar!");
        }

        // Altes Karopapier gegen neues austauschen.
        CurrentMap = newMap;

        // Abenteurer auf dem neuen Karopapier platzieren.
        PlayerX = spawnX;
        PlayerY = spawnY;
    }
}
