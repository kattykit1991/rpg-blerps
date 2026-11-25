using RpgBlerps.Adventures;

while (true)
{
    Console.WriteLine("""
    ╔══════════════════════════════════╗
             EAvA · RPG BLERPS
    ╚══════════════════════════════════╝

    Willkommen, Abenteurer!

    [1] Neues Abenteuer
    [2] Abenteuer fortsetzen
    [0] Spiel verlassen
    """);

    Console.Write("Auswahl: ");
    switch (Console.ReadLine())
    {
        case "1":
            FrostInAder4B.Run();
            break;
        case "2":
            Console.WriteLine("Abenteuer fortsetzen ist noch nicht implementiert.");
            break;
        case "0":
        case null:
            return;
        default:
            Console.WriteLine("Bitte gib 1, 2 oder 0 ein.");
            break;
    }
}
