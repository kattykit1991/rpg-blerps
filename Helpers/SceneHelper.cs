namespace RpgBlerps.Helpers;

internal static class SceneHelper
{
    public static void ShowScene(string title, string text)
    {
        string separator = new string('=', 50);
        Console.WriteLine();
        Console.WriteLine(separator);
        Console.WriteLine(title);
        Console.WriteLine(separator);
        Console.WriteLine(text);
        Console.WriteLine();
    }
}
