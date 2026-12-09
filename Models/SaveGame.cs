public class SaveGame
{
    // =========================
    // CHARACTER DATA
    // =========================

    public string CharacterName { get; set; } = "";
    public string CharacterPath { get; set; } = "";

    // =========================
    // CHARACTER STATS
    // =========================

    public int Level { get; set; } = 1;
    public int MaxHealth { get; set; } = 20;
    public int Health { get; set; } = 20;
    public int Experience { get; set; } = 0;
    public int Kurante { get; set; } = 0;

    // Unser Abenteurerrucksack!
    public List<string> Inventory { get; set; } = new();

    // =========================
    // WORLD DATA
    // =========================

    public string MapId { get; set; } = "";
    public int PlayerX { get; set; }
    public int PlayerY { get; set; }

    // =========================
    // QUEST DATA
    // =========================

    public QuestState Quest { get; set; } = new QuestState();
}