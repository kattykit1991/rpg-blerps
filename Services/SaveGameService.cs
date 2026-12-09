using System.Text.Json;

public static class SaveGameService
{
    // =========================
    // SAVE SETTINGS
    // =========================

    private const string FilePath = "savegame.json";

    private static readonly JsonSerializerOptions Options = new()
    {
        WriteIndented = true
    };

    // =========================
    // SAVE GAME
    // =========================

    public static bool Save(GameWorld world)
    {
        try
        {
            // Unseren gesamten Spielstand einsammeln.
            SaveGame saveGame = new SaveGame
            {
                CharacterName = world.Player.Name,
                CharacterPath = world.Player.Path,

                // Charakterwerte.
                Level = world.Player.Level,
                MaxHealth = world.Player.MaxHealth,
                Health = world.Player.Health,
                Experience = world.Player.Experience,
                Kurante = world.Player.Kurante,

                // Abenteurerrucksack.
                Inventory = new List<string>(world.Player.Inventory),

                // Aktuelle Position in unserer Welt.
                MapId = world.CurrentMap.Id,
                PlayerX = world.PlayerX,
                PlayerY = world.PlayerY,

                // Unser Questfortschritt.
                Quest = world.Quest
            };

            // Spielstand in JSON umwandeln.
            string json = JsonSerializer.Serialize(
                saveGame,
                Options
            );

            // JSON in einer Datei speichern.
            File.WriteAllText(FilePath, json);

            return true;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Speicherfehler: {ex.Message}");
            return false;
        }
    }

    // =========================
    // LOAD GAME
    // =========================

    public static SaveGame? Load()
    {
        try
        {
            // Gibt es überhaupt einen Spielstand?
            if (!File.Exists(FilePath))
            {
                return null;
            }

            // JSON-Datei einlesen.
            string json = File.ReadAllText(FilePath);

            // JSON wieder in ein SaveGame-Objekt umwandeln.
            return JsonSerializer.Deserialize<SaveGame>(json);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ladefehler: {ex.Message}");
            return null;
        }
    }

    // =========================
    // SAVE GAME CHECK
    // =========================

    public static bool Exists()
    {
        return File.Exists(FilePath);
    }
}