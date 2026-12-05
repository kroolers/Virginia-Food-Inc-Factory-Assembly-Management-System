using Spectre.Console;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace Virginia_Food_Inc_Management_System_Application;

static class Colors
{
    public static string menu = "\x1b[38;5;102m";
    public static string virginia = "\x1b[38;5;9m";
    public static string border = "\x1b[38;5;185m";
    public static string input = "\x1b[38;5;158m";

    public static string? menunumber(int number)
    {
        string? text = $"{menu}[{input}{number}{menu}]";
        return text;
    }

    public static void Menu()
    {
        Console.Write("\x1b[38;5;102m");
    }

    public static void Error()
    {
        Console.Write("\x1b[38;5;196m");
    }

    public static void ClearTerminal()
    {
        Console.Write("\x1b[3J");
    }

    public static void ShowColorCode()
    {
        for (int i = 0; i <= 255; i++) { Console.WriteLine($"\x1b[38;5;{i}m" + "Colors " + i); } 
        Console.ReadLine();
    }

    public static string green = "\u001b[38;5;119m";

    public static string ON = "\x1b[38;5;10m";

    public static string OFF = "\x1b[38;5;160m";

    public static Color SpectreMenu = new Color(135,135,135);

    public static Color SpectreInput = new Color(175,255,215);
    public static Color SpectreBorder = new Color(215, 215, 95);
    public static Color SpectreVirginia = new Color(231, 72, 86);
}