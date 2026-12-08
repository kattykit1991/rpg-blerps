public static class ConsoleUI
{
    // =========================
    // UI SETTINGS
    // =========================

    public const int Width = 60; // Innenbreite unseres RPG-Rahmens.
    public static ConsoleColor BorderColor = ConsoleColor.DarkGray;

    // =========================
    // FRAME ELEMENTS
    // =========================

    // Oberen Rahmen zeichnen.
    public static void DrawHeader()
    {
        DrawBorder('╔', '═', '╗');
    }

    // Trennlinie innerhalb des Rahmens zeichnen.
    public static void DrawSeparator()
    {
        DrawBorder('╠', '═', '╣');
    }

    // Unteren Rahmen zeichnen.
    public static void DrawFooter()
    {
        DrawBorder('╚', '═', '╝');
    }

    // Kleine Hilfsmethode für unsere Rahmenlinien.
    private static void DrawBorder(char left, char middle, char right)
    {
        Console.ForegroundColor = BorderColor;

        Console.WriteLine($"{left}{new string(middle, Width)}{right}");

        Console.ResetColor();
    }

    // =========================
    // TEXT ELEMENTS
    // =========================

    // Text innerhalb unseres Rahmens anzeigen.
    public static void DrawLine(
        string text = "",
        ConsoleColor color = ConsoleColor.White,
        bool centered = false)
    {
        // Zu lange Texte passen nicht in unseren Rahmen.
        if (text.Length > Width)
        {
            text = text.Substring(0, Width);
        }

        // Text bei Bedarf mittig platzieren.
        if (centered)
        {
            int padding = (Width - text.Length) / 2;
            text = new string(' ', padding) + text;
        }

        // Linker Rahmen.
        Console.ForegroundColor = BorderColor;
        Console.Write("║");

        // Unser eigentlicher Text.
        Console.ForegroundColor = color;
        Console.Write(text.PadRight(Width));

        // Rechter Rahmen.
        Console.ForegroundColor = BorderColor;
        Console.WriteLine("║");

        Console.ResetColor();
    }
    // =========================
    // INPUT ELEMENTS
    // =========================

    // Eingaben innerhalb unseres hübschen Rahmens.
    public static string DrawInput(int x, int y, int maxLength = 30)
    {
        string input = "";

        // Cursor an die gewünschte Stelle teleportieren.
        Console.SetCursorPosition(x, y);
        Console.ForegroundColor = ConsoleColor.Cyan;

        while (true)
        {
            ConsoleKeyInfo key = Console.ReadKey(true);

            // ENTER = Eingabe bestätigen.
            if (key.Key == ConsoleKey.Enter)
            {
                break;
            }

            // BACKSPACE = letztes Zeichen wegknuspern.
            if (key.Key == ConsoleKey.Backspace && input.Length > 0)
            {
                input = input.Substring(0, input.Length - 1);
                Console.Write("\b \b");
            }

            // Normale Zeichen einsammeln, solange noch Platz ist.
            else if (!char.IsControl(key.KeyChar) && input.Length < maxLength)
            {
                input += key.KeyChar;
                Console.Write(key.KeyChar);
            }
        }

        Console.ResetColor();

        return input.Trim();
    }
}