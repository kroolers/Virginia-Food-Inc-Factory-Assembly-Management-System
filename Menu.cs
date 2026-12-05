using System;
using System.Collections.Generic;
using System.Text;

namespace Virginia_Food_Inc_Management_System_Application;

internal static class AdminAccountMenu
{
    internal static void AdminMenu(ref List<AdminAccount> admins, ref List<StandardAccount> standards, int index)
    {
        try
        {
            bool running = true;
            while (running)
            {
                Console.Clear();
                Colors.ClearTerminal();

                Virginia.Menu();
                AdminMenuHeader(admins[index].Username);
                Console.Write(Colors.menu + "Input: " + Colors.input);
                byte option = byte.Parse(Console.ReadLine()!);
                byte type = 0;

                switch (option)
                {
                    case 1: //Create account
                        type = CreateAccountType();
                        if (type == 3)
                        {
                            break;
                        }
                        else if (type == 1)
                        {
                            admins[index].CreateAdminAccount(ref admins, standards);
                            FileHandling.AdminAccountsWriter(admins);
                        }
                        else
                        {
                            admins[index].CreateStandardAccount(admins, ref standards);
                            FileHandling.StandardAccountsWriter(standards);
                        }
                        break;
                    case 2: //Delete acc
                        admins[index].DeleteAccount(ref admins, ref standards, index);
                        break;
                    case 3: //Display account details
                        DisplayAccounts(admins, standards, index);
                        break;
                    case 4: //Display finances of a product
                        admins[index].DisplayProductFinances(standards);
                        break;
                    case 5: //Remove product of an account
                        admins[index].RemoveProduct(ref standards);
                        break;
                    case 6: //Attendance check
                        admins[index].AttendanceChecking(standards);
                        break;
                    case 7: //return to start menu
                        running = false;
                        break;
                    case 8: //Exit application
                        Console.Write(Colors.green + $"\nProgram exit successful {DateTime.Now.ToString("[MM.dd.yyyy HH:mm:ss.fff]")}");
                        Environment.Exit(0);
                        break;
                    default:
                        throw new Exception();
                }
            }
        }
        catch (Exception)
        {
            Colors.Error();
            Console.WriteLine("Invalid input. Press 'Enter' to try again.");
            Console.ReadLine();
            AdminMenu(ref admins, ref standards, index);
        }
    }

    internal static byte DeleteAccountType()
    {
        try
        {
            Console.Clear();
            Colors.ClearTerminal();

            Virginia.Menu();

            Console.Write(Colors.menu +
                          $"╒═════════════════════╕\r\n" +
                          $"│{Colors.input} Delete Account Menu {Colors.menu}│\r\n" +
                          $"╞═════════════════════╡\r\n" +
                          $"│{Colors.input} Account Type        {Colors.menu}│\r\n" +
                          $"╞═════════════════════╡\r\n" +
                          $"│ {Colors.menunumber(1)}{Colors.input} Admin    {Colors.menu}│\r\n" +
                          $"│ {Colors.menunumber(2)}{Colors.input} Standard {Colors.menu}│\r\n" +
                          $"│ {Colors.menunumber(3)}{Colors.input} Exit     {Colors.menu}│\r\n" +
                          $"╘═════════════════════╛\r\n" +
                          $"Input: " + Colors.input);
            byte option = byte.Parse(Console.ReadLine()!);

            if (option != 1 && option != 2)
                throw new Exception();

            return option;
        }
        catch (Exception)
        {
            Colors.Error();
            Console.WriteLine("Invalid input. Press 'Enter' to try again.");
            Console.ReadLine();
            return DeleteAccountType();
        }
    }

    internal static void DisplayAccounts(List<AdminAccount> admins, List<StandardAccount> standards, int index)
    {
        try
        {
            Console.Clear();
            Colors.ClearTerminal();

            Virginia.Menu();

            Console.Write(Colors.menu +
                          $"╒══════════════════╕\r\n" +
                          $"│{Colors.input} Display Menu     {Colors.menu}│\r\n" +
                          $"╞══════════════════╡\r\n" +
                          $"│{Colors.input} Account Type     {Colors.menu}│\r\n" +
                          $"╞══════════════════╡\r\n" +
                          $"│ {Colors.menunumber(1)}{Colors.input} Admin        {Colors.menu}│\r\n" +
                          $"│ {Colors.menunumber(2)}{Colors.input} Supervisor   {Colors.menu}│\r\n" +
                          $"│ {Colors.menunumber(3)}{Colors.input} All accounts {Colors.menu}│\r\n" +
                          $"│ {Colors.menunumber(4)}{Colors.input} Exit         {Colors.menu}│\r\n" +
                          $"╘══════════════════╛\r\n" +
                          $"Input: " + Colors.input);
            byte option = byte.Parse(Console.ReadLine()!);

            switch (option)
            {
                case 1:
                    admins[index].DisplayAdminAccounts(admins);
                    DisplayAccounts(admins, standards, index);
                    break;
                case 2:
                    admins[index].DisplayStandardAccounts(standards);
                    DisplayAccounts(admins, standards, index);
                    break;
                case 3:
                    admins[index].DisplayAllAccounts(admins,standards);
                    DisplayAccounts(admins, standards, index);
                    break;
                case 4:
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
            DisplayAccounts(admins, standards, index);
        }
    }

    internal static byte CreateAccountType()
    {
        try
        {
            Console.Clear();
            Colors.ClearTerminal();

            Virginia.Menu();

            Console.Write(Colors.menu +
                          $"╒═════════════════════╕\r\n" +
                          $"│{Colors.input} Create Account Menu {Colors.menu}│\r\n" +
                          $"╞═════════════════════╡\r\n" +
                          $"│{Colors.input} Account Type        {Colors.menu}│\r\n" +
                          $"╞═════════════════════╡\r\n" +
                          $"│ {Colors.menunumber(1)}{Colors.input} Admin           {Colors.menu}│\r\n" +
                          $"│ {Colors.menunumber(2)}{Colors.input} Supervisor      {Colors.menu}│\r\n" +
                          $"│ {Colors.menunumber(3)}{Colors.input} Exit            {Colors.menu}│\r\n" +
                          $"╘═════════════════════╛\r\n" +
                          $"Input: " + Colors.input);
            byte option = byte.Parse(Console.ReadLine()!);

            if (option != 1 && option != 2 && option != 3)
                throw new Exception();

            return option;
        }
        catch (Exception)
        {
            Colors.Error();
            Console.WriteLine("Invalid input. Press 'Enter' to try again.");
            Console.ReadLine();
            return CreateAccountType();
        }
    }

    internal static void AdminMenuHeader(string? username)
    {
        string title =   "Admin Menu";
        string welcome = "Account: " + username;
        string one =     "Create account";
        string two =     "Delete account";
        string three =   "Display account details";
        string four =    "Display product finances";
        string five =    "Remove product";
        string six =     "Check supervisor attendance";
        string seven =   "Log out";
        string eight =   "Exit application";

        int maxlength = welcome.Length;

        if (maxlength < six.Length+4) { maxlength = six.Length+4; }

        int itemMaxLength = maxlength - 4;

        string menuline = AdjustedMenuLine(maxlength+2);

        Colors.Menu();
        Console.WriteLine($"╒{menuline}╕\r\n" +
                          $"│ {Colors.input}{AdjustSpace(title, maxlength)} {Colors.menu}│\r\n" +
                          $"╞{menuline}╡\r\n" +
                          $"│ {Colors.input}{AdjustSpace(welcome, maxlength)} {Colors.menu}│\r\n" +
                          $"╞{menuline}╡\r\n" +
                          $"│ {Colors.menunumber(1)} {Colors.input}{AdjustSpace(one, itemMaxLength)} {Colors.menu}│\r\n" +
                          $"│ {Colors.menunumber(2)} {Colors.input}{AdjustSpace(two, itemMaxLength)} {Colors.menu}│\r\n" +
                          $"│ {Colors.menunumber(3)} {Colors.input}{AdjustSpace(three, itemMaxLength)} {Colors.menu}│\r\n" +
                          $"│ {Colors.menunumber(4)} {Colors.input}{AdjustSpace(four, itemMaxLength)} {Colors.menu}│\r\n" +
                          $"│ {Colors.menunumber(5)} {Colors.input}{AdjustSpace(five, itemMaxLength)} {Colors.menu}│\r\n" +
                          $"│ {Colors.menunumber(6)} {Colors.input}{AdjustSpace(six, itemMaxLength)} {Colors.menu}│\r\n" +
                          $"│ {Colors.menunumber(7)} {Colors.input}{AdjustSpace(seven, itemMaxLength)} {Colors.menu}│\r\n" +
                          $"│ {Colors.menunumber(8)} {Colors.input}{AdjustSpace(eight, itemMaxLength)} {Colors.menu}│\r\n" +
                          $"╘{menuline}╛");
    }

    internal static string AdjustedMenuLine(int MaxLength)
    {
        string line = "";
        string character = "═";

        for (int i = 0; i < MaxLength; i++)
            line += character;

        return line;
    }

    internal static string AdjustSpace(string line, int maxlength)
    {
        string newline = line;

        for (int i = 0; i < (maxlength - line.Length); i++)
            newline += " ";

        return newline;
    }
}

internal static class StandardAccountMenu
{
    internal static void StandardMenu(ref List<StandardAccount> standard, int index)
    {
        try
        {
            bool running = true;
            while (running)
            {
                standard[index].VFIproducts = FileHandling.VFIproductsReader(standard[index].Username);
                Console.Clear();
                Colors.ClearTerminal();

                Virginia.Menu();
                StandardMenuHeader(standard[index].Username);
                Console.Write(Colors.menu + "Input: " + Colors.input);
                byte option = byte.Parse(Console.ReadLine()!.Trim());

                switch (option)
                {
                    case 1: //add product
                        standard[index].AddProduct();
                        break;
                    case 2: //remove product
                        standard[index].RemoveProduct();
                        break;
                    case 3: //display product details
                        standard[index].DisplayProducts();
                        break;
                    case 4: // total assembled for the year
                        standard[index].DisplayTotalAssembled();
                        break;
                    case 5: // edit product details
                        standard[index].EditProductDetails();
                        break;
                    case 6: //log out
                        running = false;
                        break;
                    case 7: //exit app
                        Console.Write(Colors.green + $"\nProgram exit successful {DateTime.Now.ToString("[MM.dd.yyyy HH:mm:ss.fff]")}");
                        Environment.Exit(0);
                        break;
                    default:
                        throw new Exception();
                }
            }
        }
        catch
        {
            Colors.Error();
            Console.WriteLine("Invalid input. Press 'Enter' to try again.");
            Console.ReadLine();
            StandardMenu(ref standard, index);
        }
    }
    internal static void StandardMenuHeader(string? username)
    {
        string title =   "Supervisor Menu";
        string welcome = "Account: " + username;
        string one =     "Add product";
        string two =     "Remove product";
        string three =   "Display product details";
        string four =    "Display total products assembled";
        string five =    "Edit product details";
        string six =     "Log out";
        string seven =   "Exit application";

        int maxlength = welcome.Length;

        if (maxlength < four.Length+4) { maxlength = four.Length+4; }

        int itemMaxLength = maxlength - 4;

        string menuline = AdjustedMenuLine(maxlength + 2);

        Colors.Menu();
        Console.WriteLine($"╒{menuline}╕\r\n" +
                          $"│ {Colors.input}{AdjustSpace(title, maxlength)} {Colors.menu}│\r\n" +
                          $"╞{menuline}╡\r\n" +
                          $"│ {Colors.input}{AdjustSpace(welcome, maxlength)} {Colors.menu}│\r\n" +
                          $"╞{menuline}╡\r\n" +
                          $"│ {Colors.menunumber(1)} {Colors.input}{AdjustSpace(one, itemMaxLength)} {Colors.menu}│\r\n" +
                          $"│ {Colors.menunumber(2)} {Colors.input}{AdjustSpace(two, itemMaxLength)} {Colors.menu}│\r\n" +
                          $"│ {Colors.menunumber(3)} {Colors.input}{AdjustSpace(three, itemMaxLength)} {Colors.menu}│\r\n" +
                          $"│ {Colors.menunumber(4)} {Colors.input}{AdjustSpace(four, itemMaxLength)} {Colors.menu}│\r\n" +
                          $"│ {Colors.menunumber(5)} {Colors.input}{AdjustSpace(five, itemMaxLength)} {Colors.menu}│\r\n" +
                          $"│ {Colors.menunumber(6)} {Colors.input}{AdjustSpace(six, itemMaxLength)} {Colors.menu}│\r\n" +
                          $"│ {Colors.menunumber(7)} {Colors.input}{AdjustSpace(seven, itemMaxLength)} {Colors.menu}│\r\n" +
                          $"╘{menuline}╛");
    }

    internal static int MaxLength(int welcome, int four)
    {
        int[] values = { welcome, four };
        int max = values.Max();
        return max;
    }

    internal static string AdjustedMenuLine(int MaxLength)
    {
        string line = "";
        string character = "═";

        for (int i = 0; i < MaxLength; i++)
            line += character;

        return line;
    }

    internal static string AdjustSpace(string line, int maxlength)
    {
        string newline = line;

        for (int i = 0; i < (maxlength - line.Length); i++)
            newline += " ";

        return newline;
    }
}

internal static class Virginia
{
    internal static void Menu()
    {
        /*
          Console.WriteLine(Colors.border +
                         "╒════════════════════════════════════════════════╕\r\n" +
                        $"│ Virginia Food Inc. Factory Assembly Management │\r\n" +
                         "╘════════════════════════════════════════════════╛");
        */
        /*
        string? one =   @" █ █ ▀█▀ █▀▄ █▀▀ ▀█▀ █▀█ ▀█▀ █▀█   █▀▀ █▀█ █▀█ █▀▄   ▀█▀ █▀█ █▀▀";
        string? two =   @" ▀▄▀  █  █▀▄ █ █  █  █ █  █  █▀█   █▀▀ █ █ █ █ █ █    █  █ █ █  ";
        string? three = @"  ▀  ▀▀▀ ▀ ▀ ▀▀▀ ▀▀▀ ▀ ▀ ▀▀▀ ▀ ▀   ▀   ▀▀▀ ▀▀▀ ▀▀    ▀▀▀ ▀ ▀ ▀▀▀";

        Console.WriteLine(Colors.border +
                          $"╒════════════════════════════════════════════════════════════════╕\r\n" +
                          $"│{Colors.virginia}{one}{Colors.border}│\r\n" +
                          $"│{Colors.virginia}{two}{Colors.border}│\r\n" +
                          $"│{Colors.virginia}{three}{Colors.border}│\r\n" +
                          $"╘════════════════════════════════════════════════════════════════╛" + Colors.menu);
        */
        /*
        string? one =   @"\ \   / |_ _|  _ \ / ___|_ _| \ | |_ _|  / \   ";
        string? two =   @" \ \ / / | || |_) | |  _ | ||  \| || |  / _ \  ";
        string? three = @"  \ V /  | ||  _ <| |_| || || |\  || | / ___ \ ";
        string? four =  @"   \_/  |___|_| \_\\____|___|_| \_|___/_/   \_\";
        string? five =  @"           ░▒▓█ F O O D   I N C. █▓▒░          ";
        string? six =   @"    <« Factory Assembly Management System »>   ";

        Console.WriteLine(@"\ \   /|_ _|| _ \/  __||_ _||  \ ||_ _|  / \  
                             \ \ /  | | |   /| (_ | | | | .  | | |  / _ \ 
                              \_/  |___||_|_\ \___||___||_|\_||___|/_/  _\");
        Console.WriteLine(@"╒═══════════════════════════════════════════════╕"+
                          @"│\ \   / |_ _|  _ \ / ___|_ _| \ | |_ _|  / \   │"+
                          @"│ \ \ / / | || |_) | |  _ | ||  \| || |  / _ \  │"+
                          @"│  \ V /  | ||  _ <| |_| || || |\  || | / ___ \ │"+
                          @"│   \_/  |___|_| \_\\____|___|_| \_|___/_/   \_\│"+
                          @"╞═══════════════════════════════════════════════╡"+
                          @"│           ░▒▓█ F O O D   I N C. █▓▒░          │"+
                          @"│    <« Factory Assembly Management System »>   │"+
                          @"╘═══════════════════════════════════════════════╛" );
        */

        string? one =   @"\ \   /|_ _|| _ \/  __||_ _||  \ ||_ _|  / \  ";
        string? two =   @" \ \ /  | | |   /| (_ | | | | .  | | |  / _ \ ";
        string? three = @"  \_/  |___||_|_\ \___||___||_|\_||___|/_/  _\";
        string? four =  @"          ░▒▓█ F O O D   I N C. █▓▒░          ";
        string? five =  @"    « Factory Assembly Management System »    ";
        Console.WriteLine(Colors.border +
                          $"╒══════════════════════════════════════════════╕\r\n"+
                          $"│{Colors.virginia}{one}{Colors.border}│\r\n"+
                          $"│{Colors.virginia}{two}{Colors.border}|\r\n"+
                          $"│{Colors.virginia}{three}{Colors.border}│\r\n"+
                          $"╞══════════════════════════════════════════════╡\r\n"+
                          $"│{Colors.virginia}{four}{Colors.border}│\r\n"+
                          $"│{Colors.virginia}{five}{Colors.border}│\r\n"+
                          $"╘══════════════════════════════════════════════╛" + Colors.menu);
    }
}