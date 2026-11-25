using RpgBlerps.Helpers;
using RpgBlerps.Models;

namespace RpgBlerps.Adventures;

internal static class FrostInAder4B
{
    private const string Intro = """

    Es ist Abend in Eklésia.

    Die massiven LUMINA-Laternen der Oberstadt werfen ein kaltes,
    blaues Licht. Aber hier unten in den engen Gassen der Handwerker
    ist es dunkel.

    Und kalt. Viel zu kalt.

    Die großen kupfernen Aether-Venen, die sich an den Hauswänden
    entlangschlängeln, sind still.

    Kein Zischen. Keine Wärme.
    Der Frost bildet bereits Eisblumen an den Fenstern.

    """;
    private const string Hanno = """

    Ihr sucht Schutz im kleinen Uhrmacherladen von Meister Hanno,
    einem älteren Veari mit zitternden Händen.

    Der Laden ist voll mit tickenden Uhren, aber es ist eiskalt.
    Hanno sitzt in Decken gehüllt an seiner Werkbank und versucht,
    ein winziges Zahnrad einzusetzen, aber seine Finger sind zu steif.

    Hanno lässt das Zahnrad fallen und flucht leise.

    „Verfluchte Gilde. Oben im Glas-Sanktum sitzen sie im Warmen,
    und wir frieren, weil Ader 4-B mal wieder 'Druckverlust' hat.

    Wenn die Wärme nicht bald zurückkommt, springen die Federn
    meiner Präzisionsuhren durch die Kälte. Das wäre mein Ruin.“

    Er blickt euch an.

    „Ihr seht nicht aus, als würdet ihr schnell frieren.
    Die Gilden-Wache wird erst in Tagen kommen. Aber der Zugang
    zum Wartungsschacht ist gleich hier im Keller.

    Wenn ihr den Blockadenlöser spielt ... ich habe zwar kein Gold,
    aber ich kann euch etwas Feines aus meiner Spezial-Schublade geben.“

    """;

    public static void Run()
    {
        SceneHelper.ShowScene(" - + - Die Gildenstadt Eklésia - + - ", Intro);
        var player = CreatePlayer();
        if (player is null)
        {
            return;
        }

        ShowStats(player);
        SceneHelper.ShowScene(" - + - Die äußeren Gassen - + - ", Hanno);

        Console.Write("""
        "Möchtet ihr mir helfen?"
        Bitte gib Y oder N ein.
        """ + " ");
        string? choice = Console.ReadLine()?.ToUpperInvariant();
        if (choice == "N")
        {
            Console.WriteLine("Du lehnst ab und verlässt den Laden.");
            Console.WriteLine("Ende: Die Kälte bleibt.");
        }
        else if (choice == "Y")
        {
            PlayCellar();
        }
        // Andere Antworten beenden den Abschnitt wie im Python-Original.
    }

    private static Player? CreatePlayer()
    {
        Console.WriteLine("Wer seid ihr?");
        Console.Write("Bitte gebt euren Namen ein. ");
        string? name = Console.ReadLine();
        if (name is null)
        {
            return null;
        }

        // Wie capitalize() wird der Rest des Namens kleingeschrieben.
        name = name.ToLowerInvariant();
        if (name.Length > 0)
        {
            name = $"{char.ToUpperInvariant(name[0])}{name[1..]}";
        }

        while (true)
        {
            Console.Write("""
            Bitte wählt euren Pfad:

            A) Aegis-Ritter (Kampf)
            B) Aether-Evokator (Magie)
            C) Chronik-Schatten (Stealth)

            Pfad:
            """ + " ");
            switch (Console.ReadLine()?.ToUpperInvariant())
            {
                case "A":
                    return new Player(name, "Aegis-Ritter", 15, 20, 10, 6, 7);
                case "B":
                    return new Player(name, "Aether-Evokator", 10, 9, 4, 10, 7);
                case "C":
                    return new Player(name, "Chronik-Schatten", 13, 16, 8, 7, 10);
                case null:
                    return null;
                default:
                    Console.WriteLine("Bitte gib nur A, B, C ein.");
                    break;
            }
        }
    }

    private static void ShowStats(Player player)
    {
        Console.WriteLine(" ");
        Console.WriteLine("Eure Charakter-Stats:");
        Console.WriteLine(" ");
        Console.WriteLine($"Name: {player.Name}");
        Console.WriteLine($"Pfad: {player.Pfad}");
        Console.WriteLine($"Physische Form: {player.PhysischeForm}");
        Console.WriteLine($"Verteidigung: {player.Verteidigung}");
        Console.WriteLine($"Stärke: {player.Staerke}");
        Console.WriteLine($"Wissen: {player.Wissen}");
        Console.WriteLine($"Geschick: {player.Geschick}");
    }

    private static void PlayCellar()
    {
        SceneHelper.ShowScene(
            " - + - Hannos Keller - + - ",
            "\n" +
            "Hanno führt sie in den Keller. Dort ist eine schwere, runde Luke im Boden, beschlagen mit Reif. \n" +
            "Ein Schild warnt: 'Zutritt nur für lizenziertes Gildenpersonal - Lebensgefahr.'\n" +
            "    ");

        while (true)
        {
            Console.Write("""
            Was möchtest du tun?

            1) Schloss vorsichtig untersuchen
            2) Mit Kraft am Rad drehen
            3) Auftrag abbrechen

            Auswahl:
            """ + " ");
            switch (Console.ReadLine())
            {
                case "1":
                    Console.WriteLine(" ");
                    Console.WriteLine("Du arbeitest vorsichtig am alten Mechanismus.");
                    Console.WriteLine("Die Luke öffnet sich leise.");
                    Console.WriteLine(" ");
                    return;
                case "2":
                    Console.WriteLine(" ");
                    Console.WriteLine("Du zwingst das festgerostete Rad herum.");
                    Console.WriteLine("Die Luke öffnet sich mit lautem Krachen.");
                    Console.WriteLine(" ");
                    return;
                case "3":
                    Console.WriteLine(" ");
                    Console.WriteLine("Du kehrst zu Hanno zurück.");
                    Console.WriteLine("Ende: Hanno muss weiter auf die Gilden-Wache warten.");
                    Console.WriteLine(" ");
                    return;
                case null:
                    return;
                default:
                    Console.WriteLine("Bitte gib 1, 2 oder 3 ein.");
                    break;
            }
        }
    }

    // Platzhalter im Python-Original (jeweils pass, ohne Aufruf):
    // Wartungsschacht, Dampf-Krypten, Kampf und Rückkehr.
}
