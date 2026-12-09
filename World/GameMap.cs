public class GameMap
{
    // =========================
    // MAP PROPERTIES
    // =========================

    public string Id { get; }
    public string Name { get; }
    public string Description { get; }

    // Unser digitales Mathe-Karopapier! :D
    private readonly string[] tiles;

    // Größe unseres Karopapiers.
    public int Width => tiles[0].Length;
    public int Height => tiles.Length;

    // Standard-Spawnpunkt dieser Karte.
    public int SpawnX { get; }
    public int SpawnY { get; }

    // =========================
    // CONSTRUCTOR
    // =========================

    // Hier wird eine neue Karte geboren!
    public GameMap(
        string id,
        string name,
        string description,
        string[] tiles,
        int spawnX,
        int spawnY)
    {
        Id = id;
        Name = name;
        Description = description;

        // Sicherheitsblerp: Eine Karte braucht mindestens eine Zeile.
        if (tiles.Length == 0 || tiles[0].Length == 0)
        {
            throw new ArgumentException("Die Karte darf nicht leer sein!");
        }

        // Alle Zeilen müssen gleich breit sein.
        foreach (string row in tiles)
        {
            if (row.Length != tiles[0].Length)
            {
                throw new ArgumentException(
                    "Alle Kartenzeilen müssen gleich lang sein!"
                );
            }
        }

        this.tiles = (string[])tiles.Clone();

        SpawnX = spawnX;
        SpawnY = spawnY;

        // Nicht außerhalb des Karopapiers spawnen!
        if (!IsInside(SpawnX, SpawnY))
        {
            throw new ArgumentException("Ungültiger Spawnpunkt!");
        }
    }

    // =========================
    // MAP METHODS
    // =========================

    // Befindet sich diese Koordinate überhaupt auf unserer Karte?
    public bool IsInside(int x, int y)
    {
        return x >= 0 && x < Width &&
               y >= 0 && y < Height;
    }

    // Welches Tile befindet sich an dieser Koordinate?
    public char GetTile(int x, int y)
    {
        return tiles[y][x];
    }
}