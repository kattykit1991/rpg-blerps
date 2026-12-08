public class Character
{
    // =========================
    // CHARACTER PROPERTIES
    // =========================

    public string Name { get; set; }
    public string Path { get; set; }

    // =========================
    // CONSTRUCTOR
    // =========================

    public Character(string name, string path)
    {
        Name = name; // Wie heißt unser Abenteurer?
        Path = path; // Welchen Pfad hat er gewählt?
    }
}