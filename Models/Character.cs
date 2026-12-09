public class Character
{
    // =========================
    // CHARACTER IDENTITY
    // =========================

    public string Name { get; set; }
    public string Path { get; set; }

    // =========================
    // CHARACTER STATS
    // =========================

    public int Level { get; set; } = 1;

    public int MaxHealth { get; set; } = 20;
    public int Health { get; set; } = 20;

    public int Experience { get; set; } = 0;
    public int Kurante { get; set; } = 0;

    // =========================
    // INVENTORY
    // =========================

    // Unser kleiner Abenteurerrucksack!
    public List<string> Inventory { get; set; } = new();

    // =========================
    // CONSTRUCTOR
    // =========================

    public Character(string name, string path)
    {
        Name = name;
        Path = path;
    }

    // =========================
    // CHARACTER ACTIONS
    // =========================

    public void AddItem(string item)
    {
        Inventory.Add(item);
    }

    public void AddKurante(int amount)
    {
        Kurante += amount;
    }

    public void AddExperience(int amount)
    {
        Experience += amount;

        // Genug Erfahrung für einen Levelaufstieg?
        while (Experience >= 100)
        {
            Experience -= 100;

            Level++;
            MaxHealth += 5;
            Health = MaxHealth;
        }
    }
}