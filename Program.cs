using System.Formats.Asn1;
using System.Numerics;
using System.Runtime;
using Spectre.Console;

namespace Virginia_Food_Inc_Management_System_Application;

internal class Program
{
    internal static void Main(string[] args)
    {
        FileHandling.CreateAndCheckFolders();
        
        List<AdminAccount> admins = FileHandling.AdminAccountsReader();

        if (admins.FindIndex(x => x.Username == "admin") == -1)
            admins.Add(new AdminAccount("admin", "admin123", "01.19.2007"));

        FileHandling.AdminAccountsWriter(admins);

        string? time = DateTime.Now.ToString("MM.dd.yyyy HH:mm:ss.fff");
        Console.WriteLine(Colors.green + $"Admin list read positive [{time}]" + Colors.menu);
        Thread.Sleep(50);

        List<StandardAccount> standards = FileHandling.StandardAccountsReader();;

        FileHandling.StandardAccountsWriter(standards);

        time = DateTime.Now.ToString("MM.dd.yyyy HH:mm:ss.fff");
        Console.WriteLine(Colors.green + $"Standard list read positive [{time}]" + Colors.menu);
        Thread.Sleep(50);

        FileHandling.SupervisorProductsReader(ref standards);

        time = DateTime.Now.ToString("MM.dd.yyyy HH:mm:ss.fff");
        Console.WriteLine(Colors.green + $"Products list read positive [{time}]" + Colors.menu);
        Thread.Sleep(50);

        bool running = true;
        while (running)
        {
            StartMenu();
            int[] TypeAndIndex = Authentication.LogIn(ref admins, ref standards);
            int type = TypeAndIndex[0];
            int index = TypeAndIndex[1];

            switch (type)
            {
                case 1:
                    AdminAccountMenu.AdminMenu(ref admins, ref standards, index);
                    break;
                case 2:
                    StandardAccountMenu.StandardMenu(ref standards, index);
                    break;
                case 3:
                    break;
            }
        }
    }
    internal static void StartMenu()
        {
            try
            {
                Console.Clear();
                Colors.ClearTerminal();

                Virginia.Menu();

                Console.Write(Colors.menu +
                              $"╒════════════╕\r\n" +
                              $"│ {Colors.input}Start Menu {Colors.menu}│\r\n" +
                              $"╞════════════╡\r\n" +
                              $"│ {Colors.menunumber(1)}{Colors.input} Log In {Colors.menu}│\r\n" +
                              $"│ {Colors.menunumber(2)}{Colors.input} Exit   {Colors.menu}│\r\n" +
                              $"╘════════════╛\r\n" +
                              $"Input: " + Colors.input);
                byte option = byte.Parse(Console.ReadLine()!.Trim());

                switch (option)
                {
                    case 1:
                        return;
                    case 2:
                        Console.Write(Colors.green + $"\nProgram exit successful {DateTime.Now.ToString("[MM.dd.yyyy HH:mm:ss.fff]")}");
                        Environment.Exit(0);
                        break;
                default:
                        throw new Exception();
                }
            }
            catch (Exception)
            {
                Colors.Error();
                Console.WriteLine("Invalid input. Press 'Enter' to try again.");
                Console.ReadLine();
                StartMenu();
            }

        }
}

internal static class Formats
{
    internal static string? FormatMoney(this double amount)
    {
        double temp = amount;
        byte index = 0;
        while (temp >= 1000 && index < 6)
        {
            temp /= 1000;
            index++;
        }

        switch (index)
        {
            case 0:
                return amount.ToString("C");
            case 1:
                return "$" + temp.ToString("F2") + "K";
            case 2:
                return "$" + temp.ToString("F2") + "M";
            case 3:
                return "$" + temp.ToString("F2") + "B";
            case 4:
                return "$" + temp.ToString("F2") + "T";
            case 5:
                return "$" + temp.ToString("F2") + "Q";
            default:
                throw new Exception();
        }
    }

    internal static string? ShortenString(this string? line, int maxlength)
    {
        if (line!.Length > maxlength)
        {
            string? modifiedLine = line.Remove(maxlength - 4, line.Length-maxlength+4);
            modifiedLine += "...";
            return modifiedLine;
        }
        else
        {
            return line;
        }
    }

    internal static string? FormatAmount(this double amount)
    {
        double temp = amount;
        byte index = 0;
        while (temp >= 1000 && index < 6)
        {
            temp /= 1000;
            index++;
        }

        switch (index)
        {
            case 0:
                return $"{amount}";
            case 1:
                return temp.ToString("F2") + "K";
            case 2:
                return temp.ToString("F2") + "M";
            case 3:
                return temp.ToString("F2") + "B";
            case 4:
                return temp.ToString("F2") + "T";
            case 5:
                return temp.ToString("F2") + "Q";
            default:
                throw new Exception();
        }
    }
    internal static string? FormatAmount(this double amount, string? unit)
    {
        double temp = amount;
        byte index = 0;
        while (temp >= 1000 && index < 6)
        {
            temp /= 1000;
            index++;
        }

        switch (index)
        {
            case 0:
                return $"{amount}" + unit;
            case 1:
                return temp.ToString("F2") + "K " + unit;
            case 2:
                return temp.ToString("F2") + "M " + unit;
            case 3:
                return temp.ToString("F2") + "B " + unit;
            case 4:
                return temp.ToString("F2") + "T " + unit;
            case 5:
                return temp.ToString("F2") + "Q " + unit;
            default:
                throw new Exception();
        }
    }

    internal static string? FormatAmount(this uint amount)
    {
        double temp = amount;
        byte index = 0;
        while (temp >= 1000 && index < 6)
        {
            temp /= 1000;
            index++;
        }

        switch (index)
        {
            case 0:
                return $"{amount}";
            case 1:
                return temp.ToString("F2") + "K";
            case 2:
                return temp.ToString("F2") + "M";
            case 3:
                return temp.ToString("F2") + "B";
            case 4:
                return temp.ToString("F2") + "T";
            case 5:
                return temp.ToString("F2") + "Q";
            default:
                throw new Exception();
        }
    }
    internal static string? FormatAmount(this uint amount, string? unit)
    {
        double temp = amount;
        byte index = 0;
        while (temp >= 1000 && index < 6)
        {
            temp /= 1000;
            index++;
        }

        switch (index)
        {
            case 0:
                return $"{amount}" + unit;
            case 1:
                return temp.ToString("F2") + "K " + unit;
            case 2:
                return temp.ToString("F2") + "M " + unit;
            case 3:
                return temp.ToString("F2") + "B " + unit;
            case 4:
                return temp.ToString("F2") + "T " + unit;
            case 5:
                return temp.ToString("F2") + "Q " + unit;
            default:
                throw new Exception();
        }
    }
}

internal static class Month
{
    internal static byte January = 0;
    internal static byte February = 1;
    internal static byte March = 2;
    internal static byte April = 3;
    internal static byte May = 4;
    internal static byte June = 5;
    internal static byte July = 6;
    internal static byte August = 7;
    internal static byte September = 8;
    internal static byte October = 9;
    internal static byte November = 10;
    internal static byte December = 11;

    internal static string?[] MonthsList = 
    { 
        "January", "February", "March", "April", "May", "June", "July", "August", "September", "October", "November", "December"
    };

    internal static byte[] MonthsDays =
    {
        31, 29, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31
    };
}
