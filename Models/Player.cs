namespace RpgBlerps.Models;

internal sealed class Player
{
    public Player(string name, string pfad, int physischeForm, int verteidigung, int staerke, int wissen, int geschick)
    {
        Name = name;
        Pfad = pfad;
        PhysischeForm = physischeForm;
        Verteidigung = verteidigung;
        Staerke = staerke;
        Wissen = wissen;
        Geschick = geschick;
    }

    public string Name { get; }
    public string Pfad { get; }
    public int PhysischeForm { get; }
    public int Verteidigung { get; }
    public int Staerke { get; }
    public int Wissen { get; }
    public int Geschick { get; }
}
