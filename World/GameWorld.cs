public class GameWorld
{
    // =========================
    // WORLD STATE
    // =========================

    public GameMap CurrentMap { get; private set; }

    public Character Player { get; }

    public int PlayerX { get; private set; }
    public int PlayerY { get; private set; }

    // Unser kleiner Quest-Spickzettel.
    public QuestState Quest { get; private set; } = new QuestState();

    // =========================
    // CONSTRUCTOR
    // =========================

    public GameWorld(Character player)
    {
        Player = player;

        CurrentMap = HannoStreet.Create();

        PlayerX = CurrentMap.SpawnX;
        PlayerY = CurrentMap.SpawnY;
    }

    // =========================
    // RESTORE SAVED WORLD
    // =========================

    public static GameWorld FromSave(SaveGame save)
    {
        // Unseren gespeicherten Abenteurer wiederherstellen.
        Character character = new Character(
            save.CharacterName,
            save.CharacterPath
        )
        {
            Level = save.Level,
            MaxHealth = save.MaxHealth,
            Health = save.Health,
            Experience = save.Experience,
            Kurante = save.Kurante,

            Inventory = save.Inventory ?? new List<string>()
        };

        // Die Spielwelt wiederherstellen.
        GameWorld world = new GameWorld(character);

        GameMap map = save.MapId switch
        {
            "hanno_street" => HannoStreet.Create(),

            "maintenance_shafts" => MaintenanceShafts.Create(),

            _ => throw new ArgumentException("Unbekannte Karte!")
        };

        // Zur gespeicherten Position zurückkehren.
        world.ChangeMap(
            map,
            save.PlayerX,
            save.PlayerY
        );

        // Questfortschritt wiederherstellen.
        world.Quest = save.Quest ?? new QuestState();

        return world;
    }

    // =========================
    // PLAYER MOVEMENT
    // =========================

    public bool TryMove(int deltaX, int deltaY)
    {
        int newX = PlayerX + deltaX;
        int newY = PlayerY + deltaY;

        // Nicht aus unserer Welt herauswuseln!
        if (!CurrentMap.IsInside(newX, newY))
        {
            return false;
        }

        char targetTile = CurrentMap.GetTile(newX, newY);

        // Nicht durch Wände wuseln!
        if (!IsWalkable(targetTile))
        {
            return false;
        }

        PlayerX = newX;
        PlayerY = newY;

        return true;
    }

    // =========================
    // COLLISION CHECK
    // =========================

    private bool IsWalkable(char tile)
    {
        return tile switch
        {
            '.' => true,
            'g' => true,
            's' => true,
            'f' => true,
            'D' => true,

            _ => false
        };
    }

    // =========================
    // MAP TRANSITIONS
    // =========================

    public void ChangeMap(
        GameMap newMap,
        int spawnX,
        int spawnY)
    {
        if (!newMap.IsInside(spawnX, spawnY))
        {
            throw new ArgumentException(
                "Ungültiger Kartenübergang!"
            );
        }

        if (!IsWalkable(newMap.GetTile(spawnX, spawnY)))
        {
            throw new ArgumentException(
                "Spawnpunkt ist nicht begehbar!"
            );
        }

        CurrentMap = newMap;

        PlayerX = spawnX;
        PlayerY = spawnY;
    }
}