using Spectre.Console;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using System.Xml.Linq;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Virginia_Food_Inc_Management_System_Application;

internal class AddProductFunctions
{
    internal static double Price(string? name)
    {
        try
        {
            Console.Clear();
            Colors.ClearTerminal();
            Colors.Menu();

            AddProductHeader(name, "", "");
            Console.WriteLine("Input the retail price of the product");
            Console.Write("Input: " + Colors.input);
            double price = double.Parse(Console.ReadLine()!.Trim());

            if (price == 0)
            {
                Colors.Error();
                Console.WriteLine("Price must not be zero. Press 'Enter' to try again.");
                Console.ReadLine();
                return Price(name);
            }

            return price;
        }
        catch (Exception)
        {
            Colors.Error();
            Console.WriteLine("Invalid input. Press 'Enter' to try again.");
            Console.ReadLine();
            return Price(name);
        }
    }

    internal static double Cost(string? name, double price)
    {
        try
        {
            Console.Clear();
            Colors.ClearTerminal();
            Colors.Menu();

            AddProductHeader(name, price.FormatMoney(), "");
            Console.WriteLine("Input the manufacturing cost of the product");
            Console.Write("Input: " + Colors.input);
            double cost = double.Parse(Console.ReadLine()!.Trim());

            if (cost >= price)
            {
                Colors.Error();
                Console.WriteLine("Cost must not be greater than/equal to the retail price. Press 'Enter' to try again.");
                Console.ReadLine();
                return Cost(name, price);
            }
            if (cost == 0)
            {
                Colors.Error();
                Console.WriteLine("Cost must not be zero. Press 'Enter' to try again.");
                Console.ReadLine();
                return Cost(name, price);
            }

            return cost;
        }
        catch (Exception)
        {
            Colors.Error();
            Console.WriteLine("Invalid input. Press 'Enter' to try again.");
            Console.ReadLine();
            return Cost(name, price);
        }
    }

    internal static void AddProductHeader(string? name, string? price, string? cost)
    {
        string Name = "Name: " + name;
        string Price = "Retail Price: " + price;
        string Cost = "Manufacturing Cost: " + cost;
        string Title = "Add Product";

        int maxlength = MaxLength(Name.Length, Price.Length, Cost.Length);
        string menuline = AdjustedMenuLine(maxlength + 2);

        Virginia.Menu();

        Colors.Menu();
        Console.WriteLine($"╒{menuline}╕\r\n" +
                          $"│ {Colors.input}{AdjustSpace(Title, maxlength)} {Colors.menu}│\r\n" + 
                          $"╞{menuline}╡\r\n" +
                          $"│ {Colors.input}{AdjustSpace(Name, maxlength)} {Colors.menu}│\r\n" +
                          $"│ {Colors.input}{AdjustSpace(Price, maxlength)} {Colors.menu}│\r\n" +
                          $"│ {Colors.input}{AdjustSpace(Cost, maxlength)} {Colors.menu}│\r\n" +
                          $"╘{menuline}╛");
    }

    internal static void ProductHeader(string? name, string? price, string? cost)
    {
        string Name = "Name: " + name;
        string Price = "Retail Price: " + price;
        string Cost = "Manufacturing Cost: " + cost;
        string Title = "Product Details";

        int[] lengths = [Title.Length, Name.Length, Price.Length, Cost.Length];
        int maxlength = lengths.Max();
        string menuline = AdjustedMenuLine(maxlength + 2);

        Virginia.Menu();

        Colors.Menu();
        Console.WriteLine($"╒{menuline}╕\r\n" +
                          $"│ {Colors.input}{AdjustSpace(Title, maxlength)} {Colors.menu}│\r\n" +
                          $"╞{menuline}╡\r\n" +
                          $"│ {Colors.input}{AdjustSpace(Name, maxlength)} {Colors.menu}│\r\n" +
                          $"│ {Colors.input}{AdjustSpace(Price, maxlength)} {Colors.menu}│\r\n" +
                          $"│ {Colors.input}{AdjustSpace(Cost, maxlength)} {Colors.menu}│\r\n" +
                          $"╘{menuline}╛");
    }

    internal static int MaxLength(int name, int price, int cost)
    {
        int[] values = { name, price, cost};
        int max = values.Max();
        return max;
    }

    internal static string? ProductNameSelector(string? username)
    {
        try
        {
            ProductNameSelectorHeader(username);
            Console.Write("Input: " + Colors.input);

            byte option = byte.Parse(Console.ReadLine()!.Trim());

            switch (option)
            {
                case 1: // Virginia Hotdog
                    ProductTypeHeader(username, "Hotdog", "Classic", "Chicken");
                    return ProductType("Virginia Classic Hotdog", "Virginia Chicken Hotdog");
                case 2: // Virginia Tocino
                    ProductTypeHeader(username, "Tocino", "Pork", "Chicken");
                    return ProductType("Virginia Pork Tocino", "Virginia Chicken Tocino");
                case 3: // Virginia Chorizo
                    ProductTypeHeader(username, "Chorizo", "Pork", "Chicken");
                    return ProductType("Virginia Pork Chorizo", "Virginia Chicken Chorizo");
                case 4: // Virginia Bacon
                    ProductTypeHeader(username, "Bacon", "Beef", "Honey-Cured");
                    return ProductType("Virginia Beef Bacon", "Virginia Honey-Cured Bacon");
                case 5: // Virginia Sausage
                    return "Virginia Sausage";
                case 6: // Virginia Longganisa
                    return "Virginia Longganisa";
                case 7:
                    return "exit";
                default:
                    throw new Exception();
            }
        }
        catch(Exception)
        {
            Colors.Error();
            Console.WriteLine("Invalid input. Press 'Enter' to try again.");
            Console.ReadLine();
            return ProductNameSelector(username);
        }
    }

    internal static string? ProductType(string? option1, string? option2)
    {
        try
        {
            Console.Write("Input: " + Colors.input);

            byte option = byte.Parse(Console.ReadLine()!.Trim());

            switch (option)
            {
                case 1:
                    return option1;
                case 2:
                    return option2;
                default:
                    throw new Exception();
            }
        }
        catch (Exception)
        {
            Colors.Error();
            Console.WriteLine("Invalid input. Press 'Enter' to try again.");
            Console.ReadLine();
            return ProductType(option1, option2);
        }
    }

    internal static void ProductTypeHeader(string? username, string? product, string? type1, string? type2)
    {
        string? title = product + "Type Menu";
        string? welcome = "Account: " + username;
        string? exit = "Exit";
        int[] lengths = [title.Length, welcome.Length, type1!.Length+4, type2!.Length+4, exit.Length+4];
        int maxlength = lengths.Max();
        int itemMaxLength = maxlength - 4;

        string menuline = AdjustedMenuLine(maxlength + 2);

        Console.Clear();
        Colors.ClearTerminal();

        Virginia.Menu();

        Colors.Menu();
        Console.WriteLine($"╒{menuline}╕\r\n" +
                          $"│ {Colors.input}{AdjustSpace(title, maxlength)} {Colors.menu}│\r\n" +
                          $"╞{menuline}╡\r\n" +
                          $"│ {Colors.input}{AdjustSpace(welcome, maxlength)} {Colors.menu}│\r\n" +
                          $"╞{menuline}╡\r\n" +
                          $"│ {Colors.menunumber(1)}{Colors.input} {AdjustSpace(type1, itemMaxLength)} {Colors.menu}│\r\n" +
                          $"│ {Colors.menunumber(2)}{Colors.input} {AdjustSpace(type2, itemMaxLength)} {Colors.menu}│\r\n" +
                          $"│ {Colors.menunumber(3)}{Colors.input} {AdjustSpace(exit, itemMaxLength)} {Colors.menu}│\r\n" +
                          $"╘{menuline}╛");
    }

    internal static void ProductNameSelectorHeader(string? username)
    {
        string title =   "Product Name Selector";
        string welcome = "Account: " + username;
        string one =     "Virginia Hotdog";
        string two =     "Virginia Tocino";
        string three =   "Virginia Chorizo";
        string four =    "Virginia Bacon";
        string five =    "Virginia Sausage";
        string six =     "Virginia Longganisa";
        string seven =   "Exit";
        int maxlength = welcome.Length;

        if (maxlength < six.Length+4) { maxlength = six.Length+4; }

        int itemMaxLength = maxlength - 4;

        string menuline = AdjustedMenuLine(maxlength + 2);

        Console.Clear();
        Colors.ClearTerminal();

        Virginia.Menu();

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

internal class CreateAccountFunctions
{
    internal static string? EnterUsername(List<AdminAccount> admins, List<StandardAccount> standards)
    {
        try
        {
            Console.Clear();
            Colors.ClearTerminal();
            CreateAccountHeader("");

            Console.WriteLine("Input username");
            Console.Write("Input: " + Colors.input);
            string? username = Console.ReadLine()!.Trim();
            if (username == string.Empty)
            {
                throw new Exception();
            }
            else if (int.TryParse(username, out int result))
            {
                Colors.Error();
                Console.WriteLine("Username cannot be a number. Press 'Enter' to try again.");
                Console.ReadLine();
                return EnterUsername(admins, standards);
            }
            else if (username!.Contains(@"/") || username!.Contains(@"\") || username!.Contains(@":") || username!.Contains(@"*") 
                  || username!.Contains(@"?") || username!.Contains("\"") || username!.Contains(@"<") || username!.Contains(@">")
                  || username!.Contains(@"|") || username!.Contains(@",") || username!.Contains(@"."))
            {
                Colors.Error();
                Console.WriteLine("Username contains invalid characters. Press 'Enter' to try again.");
                Console.ReadLine();
                return EnterUsername(admins, standards);
            }
            else if (admins.FindIndex(x => x.Username == username) != -1 || standards.FindIndex(x => x.Username == username) != -1)
            {
                Colors.Error();
                Console.WriteLine("Username already exists. Press 'Enter' to try again.");
                Console.ReadLine();
                return EnterUsername(admins, standards);
            }

            return username;
        }
        catch (Exception)
        {
            Colors.Error();
            Console.WriteLine("Invalid input. Press 'Enter' to try again.");
            Console.ReadLine();
            return EnterUsername(admins, standards);
        }
    }

    internal static string? EnterPassword(string? username)
    {
        try
        {
            Console.Clear();
            Colors.ClearTerminal();
            CreateAccountHeader(username);
            Console.WriteLine("Input password");
            Console.Write("Input: " + Colors.input);
            string? password = Authentication.PasswordHide();

            if (password.ToLower() == "exit")
                return "exit";

            if (password == string.Empty)
                throw new Exception();

            if (password!.Contains(' ') || password!.Contains(@"/") || password!.Contains(@"\") || password!.Contains(@":") 
             || password!.Contains("*") || password!.Contains(@"?") || password!.Contains("\"") || password!.Contains(@"<") 
             || password!.Contains(">") || password!.Contains(@"|") || password!.Contains(@",") || password!.Contains(@"."))
            {
                Colors.Error();
                Console.WriteLine("Password is invalid. Press 'Enter' to try again.");
                Console.ReadLine();
                return EnterPassword(username);
            }
                

            Console.Clear();
            Colors.ClearTerminal();
            CreateAccountHeader(username);
            Console.WriteLine("Input password again");
            Console.Write("Input: " + Colors.input);
            string? passwordAgain = Authentication.PasswordHide();

            if (passwordAgain != password)
            {
                Colors.Error();
                Console.WriteLine("Wrong password. Press 'Enter' to try again.");
                Console.ReadLine();
                return EnterPassword(username);
            }

            return password;
        }
        catch (Exception)
        {
            Colors.Error();
            Console.WriteLine("Invalid input. Press 'Enter' to try again.");
            Console.ReadLine();
            return EnterPassword(username);
        }
    }

    internal static void CreateAccountHeader(string? username)
    {
        string Username = "Username: " + username;
        string Title = "Create account";
        string Exit = "Input 'Exit' to return to menu";
        int MaxLength = Username.Length;
        
        if (MaxLength < Exit.Length)
            MaxLength = Exit.Length;

        string menuline = AdjustedMenuLine(MaxLength + 2);

        Virginia.Menu();

        Colors.Menu();
        Console.WriteLine($"╒{menuline}╕\r\n" +
                          $"│ {Colors.input}{AdjustSpace(Title, MaxLength)} {Colors.menu}│\r\n" +
                          $"╞{menuline}╡\r\n" +
                          $"│ {Colors.input}{AdjustSpace(Exit, MaxLength)} {Colors.menu}│\r\n" +
                          $"╞{menuline}╡\r\n" +
                          $"│ {Colors.input}{AdjustSpace(Username, MaxLength)} {Colors.menu}│\r\n" +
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

internal class DeleteAccountFunctions
{
    internal static int[] EnterUsername(List<AdminAccount> admins, List<StandardAccount> standards, int accountindex)
    {
        try
        {
            Console.Clear();
            Colors.ClearTerminal();

            int[] IndexAndType = new int[2];
            byte index = 0, type = 1;
            byte admin = 1, standard = 2, exit = 0;

            Virginia.Menu();
            DeleteAccountHeader();

            uint adminaccountIndex = 1;
            Console.WriteLine("Admin accounts list");

            foreach (AdminAccount adminaccount in admins)
            {
                Console.WriteLine($"Admin account [{Colors.input}{adminaccountIndex}{Colors.menu}]: " +
                                  $"{Colors.input}{adminaccount.Username}{Colors.menu}");
                adminaccountIndex++;
            }

            uint standardaccountIndex = 1;
            Console.WriteLine("\nStandard accounts list");

            if (standards.Count == 0)
                Console.WriteLine("\r\nEmpty");

            foreach (StandardAccount standardaccount in standards)
            {
                Console.WriteLine($"Standard account [{Colors.input}{standardaccountIndex}{Colors.menu}]: " +
                                  $"{Colors.input}{standardaccount.Username}{Colors.menu}");
                standardaccountIndex++;
            }

            Console.WriteLine("\nInput the username of the account to be deleted");
            Console.Write("Input: " + Colors.input);
            string? username = Console.ReadLine();

            int AdminIndex = admins.FindIndex(x => x.Username == username);
            int StandardIndex = standards.FindIndex(x => x.Username == username);

            bool AdminUsernameExists = AdminIndex != -1;
            bool StandardUsernameExists = StandardIndex != -1;
            if (username!.ToLower() == "exit")
            {
                IndexAndType[type] = exit;
                return IndexAndType;
            }
            else if (AdminUsernameExists == false && StandardUsernameExists == false)
            {
                Colors.Error();
                Console.WriteLine("Username doesn't exists. Press 'Enter' to try again.");
                Console.ReadLine();
                return EnterUsername(admins, standards, accountindex);
            }
            else if (AdminIndex == accountindex)
            {
                Colors.Error();
                Console.WriteLine("Account is logged in and cannot be deleted. Press 'Enter' to try again.");
                Console.ReadLine();
                return EnterUsername(admins, standards, accountindex);
            }
            else if (AdminUsernameExists == true && StandardUsernameExists == false)
            {
                IndexAndType[index] = AdminIndex;
                IndexAndType[type] = admin;
                return IndexAndType;
            }
            else if (AdminUsernameExists == false && StandardUsernameExists == true)
            {
                IndexAndType[index] = StandardIndex;
                IndexAndType[type] = standard;
                return IndexAndType;
            }

            throw new Exception();
        }
        catch (Exception)
        {
            Colors.Error();
            Console.WriteLine("Invalid input. Press 'Enter' to try again.");
            Console.ReadLine();
            return EnterUsername(admins, standards, accountindex);
        }
    }

    internal static void DeleteAccountHeader()
    {
        Colors.Menu();
        Console.WriteLine($"╒════════════════════════════════╕\r\n" +
                          $"│{Colors.input} Delete Account Menu            {Colors.menu}│\r\n" +
                          $"╞════════════════════════════════╡\r\n" +
                          $"│{Colors.input} Input 'Exit' to return to menu {Colors.menu}│\r\n" +
                          $"╘════════════════════════════════╛");
    }
}

internal class DisplayProductFunctions
{
    internal static int GetProductIndex(List<VirginiaProduct> products)
    {
        try
        {
            Console.Clear();
            Colors.ClearTerminal();

            Virginia.Menu();
            Colors.Menu();
            Console.WriteLine($"╒════════════════════════════════╕\r\n" +
                              $"│{Colors.input} Display Products Menu          {Colors.menu}│\r\n" +
                              $"╞════════════════════════════════╡\r\n" +
                              $"│{Colors.input} Input 'Exit' to return to menu {Colors.menu}│\r\n" +
                              $"╘════════════════════════════════╛");

            if (products.Count == 0)
                Console.WriteLine("\r\nEmpty\r\n");

            int productnumber = 1;
            foreach (VirginiaProduct product in products)
            {
                Console.WriteLine(Colors.menu + "Product " + Colors.menunumber(productnumber) + ": " + Colors.input + product.ProductName);
                productnumber++;
            }

            Console.WriteLine(Colors.menu + "Input the product name or number");
            Console.Write("Input: " + Colors.input);
            string? name = Console.ReadLine()!.Trim();
            int exit = -2;

            if (int.TryParse(name, out int index) && index < productnumber && index > 0)
            {
                return index - 1;
            }

            int ProductIndex = products.FindIndex(x => x.ProductName == name);

            bool ProductExists = ProductIndex != -1;

            if (name!.ToLower() == "exit" || name == string.Empty)
            {
                return exit;
            }
            else if (ProductExists == false)
            {
                Colors.Error();
                Console.WriteLine("Product doesn't exists. Press 'Enter' to try again.");
                Console.ReadLine();
                return GetProductIndex(products);
            }

            return ProductIndex;
        }
        catch (Exception)
        {
            Colors.Error();
            Console.WriteLine("Invalid input. Press 'Enter' to try again.");
            Console.ReadLine();
            return GetProductIndex(products);
        }
    }

    internal static int GetWorkerIndex(List<WorkerAccount> workers)
    {
        try
        {
            Console.Clear();
            Colors.ClearTerminal();

            Virginia.Menu();
            Colors.Menu();
            Console.WriteLine($"╒════════════════════════════════╕\r\n" +
                              $"│{Colors.input} Display Products Menu          {Colors.menu}│\r\n" +
                              $"╞════════════════════════════════╡\r\n" +
                              $"│{Colors.input} Select Worker                  {Colors.menu}│\r\n" +
                              $"╞════════════════════════════════╡\r\n" +
                              $"│{Colors.input} Input 'Exit' to return to menu {Colors.menu}│\r\n" +
                              $"╘════════════════════════════════╛");

            if (workers.Count == 0)
                Console.WriteLine("\r\nEmpty\r\n");

            int workernumber = 1;
            foreach (WorkerAccount worker in workers)
            {
                Console.WriteLine(Colors.menu + "Worker " + Colors.menunumber(workernumber) + ": " + Colors.input + worker.WorkerName);
                workernumber++;
            }

            Console.WriteLine(Colors.menu + "Input the worker's name or number");
            Console.Write("Input: " + Colors.input);
            string? name = Console.ReadLine()!.Trim();
            int exit = -2;

            if (int.TryParse(name, out int index) && index < workernumber && index > 0)
            {
                return index - 1;
            }

            int WorkerIndex = workers.FindIndex(x => x.WorkerName == name);

            bool WorkerExists = WorkerIndex != -1;

            if (name!.ToLower() == "exit")
            {
                return exit;
            }
            else if (WorkerExists == false)
            {
                Colors.Error();
                Console.WriteLine("Worker doesn't exists. Press 'Enter' to try again.");
                Console.ReadLine();
                return GetWorkerIndex(workers);
            }

            return WorkerIndex;
        }
        catch (Exception)
        {
            Colors.Error();
            Console.WriteLine("Invalid input. Press 'Enter' to try again.");
            Console.ReadLine();
            return GetWorkerIndex(workers);
        }
    }

    internal static void DisplayProduct(string? username, List<VirginiaProduct> products)
    {
        try
        {
            int productIndex = GetProductIndex(products);

            if (productIndex == -2)
                return;

            Console.Clear();
            Colors.ClearTerminal();

            Virginia.Menu();
            ProductsAssembledMenu(products[productIndex]);

            Console.Write(Colors.menu + "Press 'Enter' to return to menu. ");
            Console.ReadLine();
        }
        catch (Exception)
        {
            Colors.Error();
            Console.WriteLine("Invalid input. Press 'Enter' to try again.");
            Console.ReadLine();
            DisplayProduct(username,products);
        }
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

    internal static void ProductsAssembledMenu(VirginiaProduct product)
    {
        Console.Clear();
        Colors.ClearTerminal();
        Virginia.Menu();
        var title = new Text($"{product.ProductName} products assembled", new Style(foreground: Colors.SpectreMenu));
        AnsiConsole.Write(title);
        AnsiConsole.WriteLine("\n");
        var barchartdata = new[]
        {
            new BarChartItem("[DeepSkyBlue1]January[/]", product.ManufacturedTotalMonth[Month.January], Color.DeepSkyBlue1),
            new BarChartItem("[IndianRed1_1]February[/]", product.ManufacturedTotalMonth[Month.February], Color.IndianRed1_1),
            new BarChartItem("[LightGoldenrod2_1]March[/]", product.ManufacturedTotalMonth[Month.March], Color.LightGoldenrod2_1),
            new BarChartItem("[MediumPurple1]April[/]", product.ManufacturedTotalMonth[Month.April], Color.MediumPurple1),
            new BarChartItem("[LightGreen_1]May[/]", product.ManufacturedTotalMonth[Month.May], Color.LightGreen_1),
            new BarChartItem("[CornflowerBlue]June[/]", product.ManufacturedTotalMonth[Month.June], Color.CornflowerBlue),
            new BarChartItem("[Orange1]July[/]", product.ManufacturedTotalMonth[Month.July], Color.Orange1),
            new BarChartItem("[Orchid2]August[/]", product.ManufacturedTotalMonth[Month.August], Color.Orchid2),
            new BarChartItem("[PaleGreen3]September[/]", product.ManufacturedTotalMonth[Month.September], Color.PaleGreen3),
            new BarChartItem("[Purple_1]October[/]", product.ManufacturedTotalMonth[Month.October], Color.Purple_1),
            new BarChartItem("[DarkOrange]November[/]", product.ManufacturedTotalMonth[Month.November], Color.DarkOrange),
            new BarChartItem("[DodgerBlue1]December[/]", product.ManufacturedTotalMonth[Month.December], Color.DodgerBlue1)
        };
        var barchart = new BarChart()
            .AddItems(barchartdata)
            .UseValueFormatter(x => x.FormatAmount()!);

        AnsiConsole.Write(barchart);

        Console.WriteLine();
        Console.Write(Colors.menu + "Press 'Enter' to return to menu. ");
        Console.ReadLine();
    }

    internal static void DisplayProductsSelectorHeader(string? username, string? productname)
    {
        string? Username = "Account: " + username;
        string? Title = "Display Products Menu";
        string? one = productname + " products assembled";
        string? two = productname + " workers details";
        string? three = "Exit";
        
        int[] lengths = [Username.Length, Title.Length, one.Length+4];
        int MaxLength = lengths.Max();
        int itemMaxLength = MaxLength - 4;
        string menuline = AdjustedMenuLine(MaxLength + 2);

        Colors.Menu();
        Console.WriteLine($"╒{menuline}╕\r\n" +
                          $"│ {Colors.input}{AdjustSpace(Title, MaxLength)} {Colors.menu}│\r\n" +
                          $"╞{menuline}╡\r\n" +
                          $"│ {Colors.input}{AdjustSpace(Username, MaxLength)} {Colors.menu}│\r\n" +
                          $"╞{menuline}╡\r\n" +
                          $"│ {Colors.menunumber(1)}{Colors.input} {AdjustSpace(one, itemMaxLength)} {Colors.menu}│\r\n" +
                          $"│ {Colors.menunumber(2)}{Colors.input} {AdjustSpace(two, itemMaxLength)} {Colors.menu}│\r\n" +
                          $"│ {Colors.menunumber(3)}{Colors.input} {AdjustSpace(three, itemMaxLength)} {Colors.menu}│\r\n" +
                          $"╘{menuline}╛");
    }

    internal static void DisplayProductsSelector(string? username, VirginiaProduct product)
    {
        try
        {
            Console.Clear();
            Colors.ClearTerminal();
            Virginia.Menu();
            DisplayProductsSelectorHeader(username, product.ProductName);
            Console.Write(Colors.menu + "Input: " + Colors.input);
            byte option = byte.Parse(Console.ReadLine()!.Trim());

            switch (option)
            {
                case 1:
                    ProductsAssembledMenu(product);
                    DisplayProductsSelector(username, product);
                    break;
                case 2:
                    int index = GetWorkerIndex(product.Workers);

                    if(index == -2)
                        DisplayProductsSelector(username, product);

                    WorkerDisplayType(product.Workers[index]);

                    DisplayProductsSelector(username, product);
                    break;
                case 3:
                    break;
                default:
                    throw new Exception();
            }
        }
        catch
        {
            Colors.Error();
            Console.WriteLine("Invalid input. Press 'Enter' to try again.");
            Console.ReadLine();
            DisplayProductsSelector(username, product);
        }
    }

    internal static void WorkerDisplayType(WorkerAccount worker)
    {
        try
        {
            string Username = "Worker: " + worker.WorkerName;
            string Title = "Display Data Type Menu";
            string one = "Products Assembled";
            string two = "Attendance";
            string exit = "Exit";

            int[] lengths = [Username.Length, Title.Length, one.Length + 4];
            int MaxLength = lengths.Max();
            int itemMaxLength = MaxLength - 4;
            string menuline = AdjustedMenuLine(MaxLength + 2);

            Console.Clear();
            Colors.ClearTerminal();
            Virginia.Menu();
            Colors.Menu();
            Console.WriteLine($"╒{menuline}╕\r\n" +
                              $"│ {Colors.input}{AdjustSpace(Title, MaxLength)} {Colors.menu}│\r\n" +
                              $"╞{menuline}╡\r\n" +
                              $"│ {Colors.input}{AdjustSpace(Username, MaxLength)} {Colors.menu}│\r\n" +
                              $"╞{menuline}╡\r\n" +
                              $"│ {Colors.menunumber(1)} {Colors.input}{AdjustSpace(one, itemMaxLength)} {Colors.menu}│\r\n" +
                              $"│ {Colors.menunumber(2)} {Colors.input}{AdjustSpace(two, itemMaxLength)} {Colors.menu}│\r\n" +
                              $"│ {Colors.menunumber(3)} {Colors.input}{AdjustSpace(exit, itemMaxLength)} {Colors.menu}│\r\n" +
                              $"╘{menuline}╛");
            Console.Write(Colors.menu + "Input: " + Colors.input);
            byte option = byte.Parse(Console.ReadLine()!.Trim() );
            switch (option)
            {
                case 1:
                    WorkerProductsAssembledMenu(worker);
                    WorkerDisplayType(worker);
                    break;
                case 2:
                    WorkerAttendanceMenu(worker);
                    WorkerDisplayType(worker);
                    break;
                case 3:
                    break;
                default:
                    throw new Exception();
            }
        }
        catch
        {
            Colors.Error();
            Console.WriteLine("Invalid input. Press 'Enter' to try again.");
            Console.ReadLine();
            WorkerDisplayType(worker);
        }
    }

    internal static void WorkerProductsAssembledMenu(WorkerAccount worker)
    {
        Console.Clear();
        Colors.ClearTerminal();
        Virginia.Menu();
        var title = new Text($"{worker.WorkerName}'s products assembled", new Style(foreground: Colors.SpectreMenu));
        AnsiConsole.Write(title);
        Console.WriteLine("\r\n");
        var barchartdata = new[]
        {
            new BarChartItem("[DeepSkyBlue1]January[/]", worker.AssembledProducts[Month.January], Color.DeepSkyBlue1),
            new BarChartItem("[IndianRed1_1]February[/]", worker.AssembledProducts[Month.February], Color.IndianRed1_1),
            new BarChartItem("[LightGoldenrod2_1]March[/]", worker.AssembledProducts[Month.March], Color.LightGoldenrod2_1),
            new BarChartItem("[MediumPurple1]April[/]", worker.AssembledProducts[Month.April], Color.MediumPurple1),
            new BarChartItem("[LightGreen_1]May[/]", worker.AssembledProducts[Month.May], Color.LightGreen_1),
            new BarChartItem("[CornflowerBlue]June[/]", worker.AssembledProducts[Month.June], Color.CornflowerBlue),
            new BarChartItem("[Orange1]July[/]", worker.AssembledProducts[Month.July], Color.Orange1),
            new BarChartItem("[Orchid2]August[/]", worker.AssembledProducts[Month.August], Color.Orchid2),
            new BarChartItem("[PaleGreen3]September[/]", worker.AssembledProducts[Month.September], Color.PaleGreen3),
            new BarChartItem("[Purple_1]October[/]", worker.AssembledProducts[Month.October], Color.Purple_1),
            new BarChartItem("[DarkOrange]November[/]", worker.AssembledProducts[Month.November], Color.DarkOrange),
            new BarChartItem("[DodgerBlue1]December[/]", worker.AssembledProducts[Month.December], Color.DodgerBlue1)
        };
        var barchart = new BarChart()
            .AddItems(barchartdata)
            .UseValueFormatter(x => x.FormatAmount()!);

        AnsiConsole.Write(barchart);

        Console.WriteLine();
        Console.Write(Colors.menu + "Press 'Enter' to return to menu. ");
        Console.ReadLine();
    }

    internal static void WorkerAttendanceMenu(WorkerAccount worker)
    {
        Console.Clear();
        Colors.ClearTerminal();
        Virginia.Menu();
        var table = new Table()
                    .MinimalBorder()
                    .BorderColor(Colors.SpectreMenu)
                    .ShowRowSeparators();
        Console.WriteLine(Colors.menu + $"{worker.WorkerName}'s daily salary: " + Colors.input + worker.DailySalary);
        table.AddColumn("[rgb(175,255,215)]Month[/]");
        table.AddColumn("[rgb(175,255,215)]Days Worked[/]");
        table.AddColumn("[rgb(175,255,215)]Salary[/]");

        table.AddRow("[DeepSkyBlue1]January[/]", $"[DeepSkyBlue1]{worker.DaysWorked[Month.January].FormatAmount()}[/]", $"[DeepSkyBlue1]{(worker.DailySalary * worker.DaysWorked[Month.January]).FormatMoney()}[/]");
        table.AddRow("[IndianRed1_1]February[/]", $"[IndianRed1_1]{worker.DaysWorked[Month.February].FormatAmount()}[/]", $"[IndianRed1_1]{(worker.DailySalary * worker.DaysWorked[Month.February]).FormatMoney()}[/]");
        table.AddRow("[LightGoldenrod2_1]March[/]", $"[LightGoldenrod2_1]{worker.DaysWorked[Month.March].FormatAmount()}[/]", $"[LightGoldenrod2_1]{(worker.DailySalary * worker.DaysWorked[Month.March]).FormatMoney()}[/]");
        table.AddRow("[MediumPurple1]April[/]", $"[MediumPurple1]{worker.DaysWorked[Month.April].FormatAmount()}[/]", $"[MediumPurple1]{(worker.DailySalary * worker.DaysWorked[Month.April]).FormatMoney()}[/]");
        table.AddRow("[LightGreen_1]May[/]", $"[LightGreen_1]{worker.DaysWorked[Month.May].FormatAmount()}[/]", $"[LightGreen_1]{(worker.DailySalary * worker.DaysWorked[Month.May]).FormatMoney()}[/]");
        table.AddRow("[CornflowerBlue]June[/]", $"[CornflowerBlue]{worker.DaysWorked[Month.June].FormatAmount()}[/]", $"[CornflowerBlue]{(worker.DailySalary * worker.DaysWorked[Month.June]).FormatMoney()}[/]");
        table.AddRow("[Orange1]July[/]", $"[Orange1]{worker.DaysWorked[Month.July].FormatAmount()}[/]", $"[Orange1]{(worker.DailySalary * worker.DaysWorked[Month.July]).FormatMoney()}[/]");
        table.AddRow("[Orchid2]August[/]", $"[Orchid2]{worker.DaysWorked[Month.August].FormatAmount()}[/]", $"[Orchid2]{(worker.DailySalary * worker.DaysWorked[Month.August]).FormatMoney()}[/]");
        table.AddRow("[PaleGreen3]September[/]", $"[PaleGreen3]{worker.DaysWorked[Month.September].FormatAmount()}[/]", $"[PaleGreen3]{(worker.DailySalary * worker.DaysWorked[Month.September]).FormatMoney()}[/]");
        table.AddRow("[Purple_1]October[/]", $"[Purple_1]{worker.DaysWorked[Month.October].FormatAmount()}[/]", $"[Purple_1]{(worker.DailySalary * worker.DaysWorked[Month.October]).FormatMoney()}[/]");
        table.AddRow("[DarkOrange]November[/]", $"[DarkOrange]{worker.DaysWorked[Month.November].FormatAmount()}[/]", $"[DarkOrange]{(worker.DailySalary * worker.DaysWorked[Month.November]).FormatMoney()}[/]");
        table.AddRow("[DodgerBlue1]December[/]", $"[DodgerBlue1]{worker.DaysWorked[Month.December].FormatAmount()}[/]", $"[DodgerBlue1]{(worker.DailySalary * worker.DaysWorked[Month.December]).FormatMoney()}[/]");

        AnsiConsole.Write(table);

        Console.WriteLine();
        Console.Write(Colors.menu + "Press 'Enter' to return to menu. ");
        Console.ReadLine();
    }

    internal static void TotalProductsAssembledMenu(List<VirginiaProduct> products)
    {
        Console.Clear();
        Colors.ClearTerminal();
        Virginia.Menu();
        var title = new Text($"Total products assembled this year per product", new Style(foreground: Colors.SpectreMenu));
        AnsiConsole.Write(title);
        AnsiConsole.WriteLine("\n");

        var barchart = new BarChart().UseValueFormatter(x => x.FormatAmount()!);

        for (int i = 0;  i < products.Count; i++)
        {
            if ((i+1) %  2 == 0)
            {
                if (products[i].TotalProduced == 0)
                {
                    barchart.AddItem($"[rgb(231,72,86)]{products[i].ProductName}[/]", products[i].TotalManufacturedYear, Colors.SpectreVirginia);
                }
                else
                {
                    barchart.AddItem($"[rgb(231,72,86)]{products[i].ProductName}[/]", products[i].TotalProduced, Colors.SpectreVirginia);
                }
            }
            else
            {
                if (products[i].TotalProduced == 0)
                {
                    barchart.AddItem($"[LightGoldenrod1]{products[i].ProductName}[/]", products[i].TotalManufacturedYear, Color.LightGoldenrod1);
                }
                else
                {
                    barchart.AddItem($"[LightGoldenrod1]{products[i].ProductName}[/]", products[i].TotalProduced, Color.LightGoldenrod1);
                }
            }
        }

        AnsiConsole.Write(barchart);

        Console.WriteLine();
        Console.Write(Colors.menu + "Press 'Enter' to return to menu. ");
        Console.ReadLine();
    }
}

internal class EditProductFunctions
{
    internal static int GetProductIndex(List<VirginiaProduct> products)
    {
        try
        {
            Console.Clear();
            Colors.ClearTerminal();

            Virginia.Menu();
            Colors.Menu();
            Console.WriteLine($"╒════════════════════════════════╕\r\n" +
                              $"│{Colors.input} Edit Products Menu             {Colors.menu}│\r\n" +
                              $"╞════════════════════════════════╡\r\n" +
                              $"│{Colors.input} Input 'Exit' to return to menu {Colors.menu}│\r\n" +
                              $"╘════════════════════════════════╛");

            if (products.Count == 0)
                Console.WriteLine("\r\nEmpty\r\n");

            int productnumber = 1;
            foreach (VirginiaProduct product in products)
            {
                Console.WriteLine(Colors.menu + "Product " + Colors.menunumber(productnumber) + ": " + Colors.input + product.ProductName);
                productnumber++;
            }

            Console.WriteLine(Colors.menu + "Input the product name or number to edit");
            Console.Write("Input: " + Colors.input);
            string? name = Console.ReadLine()!.Trim();
            int exit = -2;

            if (int.TryParse(name, out int index) && index < productnumber && index > 0)
            {
                return index - 1;
            }

            int ProductIndex = products.FindIndex(x => x.ProductName == name);

            bool ProductExists = ProductIndex != -1;

            if (name!.ToLower() == "exit")
            {
                return exit;
            }
            else if (ProductExists == false)
            {
                Colors.Error();
                Console.WriteLine("Product doesn't exists. Press 'Enter' to try again.");
                Console.ReadLine();
                return GetProductIndex(products);
            }

            return ProductIndex;
        }
        catch (Exception)
        {
            Colors.Error();
            Console.WriteLine("Invalid input. Press 'Enter' to try again.");
            Console.ReadLine();
            return GetProductIndex(products);
        }
    }

    internal static int GetWorkerIndex(List<WorkerAccount> workers)
    {
        try
        {
            Console.Clear();
            Colors.ClearTerminal();

            Virginia.Menu();
            Colors.Menu();
            Console.WriteLine($"╒════════════════════════════════╕\r\n" +
                              $"│{Colors.input} Edit Worker Details Menu       {Colors.menu}│\r\n" +
                              $"╞════════════════════════════════╡\r\n" +
                              $"│{Colors.input} Select Worker                  {Colors.menu}│\r\n" +
                              $"╞════════════════════════════════╡\r\n" +
                              $"│{Colors.input} Input 'Exit' to return to menu {Colors.menu}│\r\n" +
                              $"╘════════════════════════════════╛");

            if (workers.Count == 0)
                Console.WriteLine("\r\nEmpty\r\n");

            int workernumber = 1;
            foreach (WorkerAccount worker in workers)
            {
                Console.WriteLine(Colors.menu + "Worker " + Colors.menunumber(workernumber) + ": " + Colors.input + worker.WorkerName);
                workernumber++;
            }

            Console.WriteLine(Colors.menu + "Input the worker's name or number");
            Console.Write("Input: " + Colors.input);
            string? name = Console.ReadLine()!.Trim();
            int exit = -2;

            if (int.TryParse(name, out int index) && index < workernumber && index > 0)
            {
                return index - 1;
            }

            int WorkerIndex = workers.FindIndex(x => x.WorkerName == name);

            bool WorkerExists = WorkerIndex != -1;

            if (name!.ToLower() == "exit")
            {
                return exit;
            }
            else if (WorkerExists == false)
            {
                Colors.Error();
                Console.WriteLine("Worker doesn't exists. Press 'Enter' to try again.");
                Console.ReadLine();
                return GetWorkerIndex(workers);
            }

            return WorkerIndex;
        }
        catch (Exception)
        {
            Colors.Error();
            Console.WriteLine("Invalid input. Press 'Enter' to try again.");
            Console.ReadLine();
            return GetWorkerIndex(workers);
        }
    }

    internal static int GetWorkerDeleteIndex(List<WorkerAccount> workers)
    {
        try
        {
            Console.Clear();
            Colors.ClearTerminal();

            Virginia.Menu();
            Colors.Menu();
            Console.WriteLine($"╒════════════════════════════════╕\r\n" +
                              $"│{Colors.input} Delete Worker Menu             {Colors.menu}│\r\n" +
                              $"╞════════════════════════════════╡\r\n" +
                              $"│{Colors.input} Select Worker                  {Colors.menu}│\r\n" +
                              $"╞════════════════════════════════╡\r\n" +
                              $"│{Colors.input} Input 'Exit' to return to menu {Colors.menu}│\r\n" +
                              $"╘════════════════════════════════╛");

            if (workers.Count == 0)
                Console.WriteLine("\r\nEmpty\r\n");

            int workernumber = 1;
            foreach (WorkerAccount worker in workers)
            {
                Console.WriteLine(Colors.menu + "Worker " + Colors.menunumber(workernumber) + ": " + Colors.input + worker.WorkerName);
                workernumber++;
            }

            Console.WriteLine(Colors.menu + "Input the worker's name or number to delete");
            Console.Write("Input: " + Colors.input);
            string? name = Console.ReadLine()!.Trim();
            int exit = -2;

            if (int.TryParse(name, out int index) && index < workernumber && index > 0)
            {
                return index - 1;
            }

            int WorkerIndex = workers.FindIndex(x => x.WorkerName == name);

            bool WorkerExists = WorkerIndex != -1;

            if (name!.ToLower() == "exit")
            {
                return exit;
            }
            else if (WorkerExists == false)
            {
                Colors.Error();
                Console.WriteLine("Worker doesn't exists. Press 'Enter' to try again.");
                Console.ReadLine();
                return GetWorkerIndex(workers);
            }

            return WorkerIndex;
        }
        catch (Exception)
        {
            Colors.Error();
            Console.WriteLine("Invalid input. Press 'Enter' to try again.");
            Console.ReadLine();
            return GetWorkerDeleteIndex(workers);
        }
    }

    internal static void AddOrEditWorker(VirginiaProduct product, string? username)
    {
        try
        {
            string Username = "Product: " + product.ProductName;
            string Title = "Edit Worker Details Menu";
            string one =   "Add Worker";
            string two =   "Edit Worker";
            string three = "Remove Worker";
            string exit = "Exit";

            int[] lengths = [Username.Length, Title.Length, three.Length + 4];
            int MaxLength = lengths.Max();
            int itemMaxLength = MaxLength - 4;
            string menuline = AdjustedMenuLine(MaxLength + 2);

            Console.Clear();
            Colors.ClearTerminal();
            Virginia.Menu();
            Colors.Menu();
            Console.WriteLine($"╒{menuline}╕\r\n" +
                              $"│ {Colors.input}{AdjustSpace(Title, MaxLength)} {Colors.menu}│\r\n" +
                              $"╞{menuline}╡\r\n" +
                              $"│ {Colors.input}{AdjustSpace(Username, MaxLength)} {Colors.menu}│\r\n" +
                              $"╞{menuline}╡\r\n" +
                              $"│ {Colors.menunumber(1)} {Colors.input}{AdjustSpace(one, itemMaxLength)} {Colors.menu}│\r\n" +
                              $"│ {Colors.menunumber(2)} {Colors.input}{AdjustSpace(two, itemMaxLength)} {Colors.menu}│\r\n" +
                              $"│ {Colors.menunumber(3)} {Colors.input}{AdjustSpace(three, itemMaxLength)} {Colors.menu}│\r\n" +
                              $"│ {Colors.menunumber(4)} {Colors.input}{AdjustSpace(exit, itemMaxLength)} {Colors.menu}│\r\n" +
                              $"╘{menuline}╛");
            Console.Write(Colors.menu + "Input: " + Colors.input);
            byte option = byte.Parse(Console.ReadLine()!.Trim());
            switch (option)
            {
                case 1:
                    AddWorker(ref product, username);
                    AddOrEditWorker(product, username);
                    break;
                case 2:
                    int workerIndex = GetWorkerIndex(product.Workers);

                    if (workerIndex == -2)
                        AddOrEditWorker(product, username);

                    WorkerEditType(ref product, workerIndex, username);
                    AddOrEditWorker(product, username);
                    break;
                case 3:
                    int deleteWorkerIndex = GetWorkerDeleteIndex(product.Workers);
                    
                    if (deleteWorkerIndex == -2)
                        AddOrEditWorker(product, username);

                    DeleteWorker(ref product, deleteWorkerIndex, username);
                    AddOrEditWorker(product, username);
                    break;
                case 4:
                    break;
                default:
                    throw new Exception();
            }
        }
        catch
        {
            Colors.Error();
            Console.WriteLine("Invalid input. Press 'Enter' to try again.");
            Console.ReadLine();
            AddOrEditWorker(product, username);
        }
    }

    internal static void DeleteWorker(ref VirginiaProduct product, int index, string? username)
    {
        try
        {
            Console.Clear();
            Colors.ClearTerminal();

            Virginia.Menu();

            string? Title = "Delete Worker Menu";
            string? WorkerName = "Worker: " + product.Workers[index].WorkerName;

            int maxlength = WorkerName.Length;

            if (maxlength < Title.Length)
                maxlength = Title.Length;

            string menuline = AdjustedMenuLine(maxlength + 2);

            Virginia.Menu();

            Colors.Menu();
            Console.WriteLine($"╒{menuline}╕\r\n" +
                              $"│ {Colors.input}{AdjustSpace(Title, maxlength)} {Colors.menu}│\r\n" +
                              $"╞{menuline}╡\r\n" +
                              $"│ {Colors.input}{AdjustSpace(WorkerName, maxlength)} {Colors.menu}│\r\n" +
                              $"╘{menuline}╛");

            Console.Write(Colors.menu + "Are you sure you want to delete this worker? [Y/N]: " + Colors.input);
            string? input = Console.ReadLine()!.Trim();

            if (input!.ToLower() != "y")
                return;

            FileHandling.WorkerDetailsFolderRemover(username, product.ProductName, product.Workers[index].WorkerName);

            product.Workers.RemoveAt(index);

            FileHandling.WorkerListWriter(product.Workers, username, product.ProductName);

            string? time = DateTime.Now.ToString("MM.dd.yyyy HH:mm:ss.fff");
            Console.Write(Colors.green + $"\nWorker successfully deleted [{time}]\n\n" +
                            Colors.menu + "Press 'Enter' to return to menu. ");
            Console.ReadLine();
        }
        catch (Exception)
        {
            Colors.Error();
            Console.WriteLine("Invalid input. Press 'Enter' to try again.");
            Console.ReadLine();
            DeleteWorker(ref product, index, username);
        }
    }

    internal static void AddWorker(ref VirginiaProduct product, string? username)
    {
        string? name = AddWorkerName(product.Workers);

        if (name!.ToLower() == "exit")
            return;

        double salary = AddWorkerSalary(name);

        if (salary == -1)
            return;

        string? time = DateTime.Now.ToString("MM.dd.yyyy HH:mm:ss.fff");

        Console.Clear();
        Colors.ClearTerminal();
        WorkerDetails(name, salary.FormatMoney());

        product.Workers.Add(new WorkerAccount(name, salary));

        FileHandling.WorkerListWriter(product.Workers, username, product.ProductName);
        FileHandling.WorkerAssembledProductsChecker(username, name, product.ProductName);
        FileHandling.WorkerAttendanceChecker(username, name, product.ProductName);

        Console.Write(Colors.green + $"Worker successfully added [{time}]\n\n" +
                        Colors.menu + "Press 'Enter' to return to menu. ");

        Console.ReadLine();
    }

    internal static string? AddWorkerName(List<WorkerAccount> workers)
    {
        try
        {
            Console.Clear();
            Colors.ClearTerminal();
            Virginia.Menu();
            Colors.Menu();
            Console.WriteLine($"╒════════════════════════════════╕\r\n" +
                              $"│{Colors.input} Add Worker Menu                {Colors.menu}│\r\n" +
                              $"╞════════════════════════════════╡\r\n" +
                              $"│{Colors.input} Input 'Exit' to return to menu {Colors.menu}│\r\n" +
                              $"╘════════════════════════════════╛");

            Console.WriteLine("Input the name for the worker");
            Console.Write("Input: " + Colors.input);
            string? name = Console.ReadLine()!.Trim();

            if (name == string.Empty)
                throw new Exception();

            if (name!.Contains(@"/") || name!.Contains(@"\") || name!.Contains(@":") || name!.Contains(@"*")
             || name!.Contains(@"?") || name!.Contains("\"") || name!.Contains(@"<") || name!.Contains(@">")
             || name!.Contains(@"|") || name!.Contains(@",") || name!.Contains(@"."))
            {
                Colors.Error();
                Console.WriteLine("Worker name contains invalid characters. Press 'Enter' to try again.");
                Console.ReadLine();
                return AddWorkerName(workers);
            }
            if (workers.FindIndex(x => x.WorkerName == name) != -1)
            {
                Colors.Error();
                Console.WriteLine("Worker name is already taken. Press 'Enter' to try again.");
                Console.ReadLine();
                return AddWorkerName(workers);
            }
            else
            {
                return name;
            }
        }
        catch (Exception)
        {
            Colors.Error();
            Console.WriteLine("Invalid input. Press 'Enter' to try again.");
            Console.ReadLine();
            return AddWorkerName(workers);
        }
    }

    internal static double AddWorkerSalary(string? name)
    {
        try
        {
            Console.Clear();
            Colors.ClearTerminal();
            AddWorkerSalaryHeader(name);

            Console.WriteLine("Input the daily salary for the worker");
            Console.Write("Input: " + Colors.input);
            string? input = Console.ReadLine()!.Trim();

            if (input!.ToLower() == "exit")
            {
                return -1;
            }
            if (double.TryParse(input, out double salary) && salary >= 500)
            {
                return salary;
            }
            else
            {
                throw new Exception();
            }
        }
        catch (Exception)
        {
            Colors.Error();
            Console.WriteLine("Invalid salary. Salary cannot be less than 500. Press 'Enter' to try again.");
            Console.ReadLine();
            return AddWorkerSalary(name);
        }
    }

    internal static void AddWorkerSalaryHeader(string? workername)
    {
        string? Title = "Add Worker Menu";
        string? WorkerName = "Worker: " + workername;

        int maxlength = WorkerName.Length;

        if (maxlength < Title.Length)
            maxlength = Title.Length;

        string menuline = AdjustedMenuLine(maxlength + 2);

        Virginia.Menu();

        Colors.Menu();
        Console.WriteLine($"╒{menuline}╕\r\n" +
                          $"│ {Colors.input}{AdjustSpace(Title, maxlength)} {Colors.menu}│\r\n" +
                          $"╞{menuline}╡\r\n" +
                          $"│ {Colors.input}{AdjustSpace(WorkerName, maxlength)} {Colors.menu}│\r\n" +
                          $"╘{menuline}╛");
    }

    internal static void WorkerDetails(string? workername, string? salary)
    {
        string? Title = "Worker Details";
        string? WorkerName = "Worker: " + workername;
        string? WorkerSalary = "Daily Salary: " + salary;

        int[] lengths = [Title.Length, WorkerName.Length, WorkerSalary.Length];
        int maxlength = lengths.Max();

        string menuline = AdjustedMenuLine(maxlength + 2);

        Virginia.Menu();

        Colors.Menu();
        Console.WriteLine($"╒{menuline}╕\r\n" +
                          $"│ {Colors.input}{AdjustSpace(Title, maxlength)} {Colors.menu}│\r\n" +
                          $"╞{menuline}╡\r\n" +
                          $"│ {Colors.input}{AdjustSpace(WorkerName, maxlength)} {Colors.menu}│\r\n" +
                          $"╞{menuline}╡\r\n" +
                          $"│ {Colors.input}{AdjustSpace(WorkerSalary, maxlength)} {Colors.menu}│\r\n" +
                          $"╘{menuline}╛");
    }

    internal static void WorkerEditType(ref VirginiaProduct product, int index, string? username)
    {
        try
        {
            string Username = "Worker: " + product.Workers[index].WorkerName;
            string Title = "Edit Worker Details Menu";
            string one =   "Daily Salary";
            string two =   "Products Assembled";
            string three = "Attendance";
            string exit =  "Exit";

            int[] lengths = [Username.Length, Title.Length, one.Length + 4];
            int MaxLength = lengths.Max();
            int itemMaxLength = MaxLength - 4;
            string menuline = AdjustedMenuLine(MaxLength + 2);

            Console.Clear();
            Colors.ClearTerminal();
            Virginia.Menu();
            Colors.Menu();
            Console.WriteLine($"╒{menuline}╕\r\n" +
                              $"│ {Colors.input}{AdjustSpace(Title, MaxLength)} {Colors.menu}│\r\n" +
                              $"╞{menuline}╡\r\n" +
                              $"│ {Colors.input}{AdjustSpace(Username, MaxLength)} {Colors.menu}│\r\n" +
                              $"╞{menuline}╡\r\n" +
                              $"│ {Colors.menunumber(1)} {Colors.input}{AdjustSpace(one, itemMaxLength)} {Colors.menu}│\r\n" +
                              $"│ {Colors.menunumber(2)} {Colors.input}{AdjustSpace(two, itemMaxLength)} {Colors.menu}│\r\n" +
                              $"│ {Colors.menunumber(3)} {Colors.input}{AdjustSpace(three, itemMaxLength)} {Colors.menu}│\r\n" +
                              $"│ {Colors.menunumber(4)} {Colors.input}{AdjustSpace(exit, itemMaxLength)} {Colors.menu}│\r\n" +
                              $"╘{menuline}╛");
            Console.Write(Colors.menu + "Input: " + Colors.input);
            byte option = byte.Parse(Console.ReadLine()!.Trim());
            switch (option)
            {
                case 1:
                    EditWorkerSalary(product.Workers[index]);

                    FileHandling.WorkerListWriter(product.Workers, username, product.ProductName);

                    WorkerEditType(ref product, index, username);
                    break;
                case 2:
                    EditWorkerProductsAssembled(product.Workers[index]);

                    FileHandling.WorkerAssembledProductsWriter(product.Workers[index].AssembledProducts, username, 
                                                               product.Workers[index].WorkerName, product.ProductName);

                    WorkerEditType(ref product, index, username);
                    break;
                case 3:
                    EditWorkerAttendance(product.Workers[index]);

                    FileHandling.WorkerAttendanceWriter(product.Workers[index].DaysWorked, username, 
                                                        product.Workers[index].WorkerName, product.ProductName);

                    WorkerEditType(ref product, index, username);
                    break;
                case 4:
                    break;
                default:
                    throw new Exception();
            }
        }
        catch
        {
            Colors.Error();
            Console.WriteLine("Invalid input. Press 'Enter' to try again.");
            Console.ReadLine();
            WorkerEditType(ref product, index, username);
        }
    }

    internal static void EditWorkerProductsAssembled(WorkerAccount worker)
    {
            int index = GetMonthIndexForProductsAssembled(worker);

            if (index == -2)
                return;

            GetNewProductsAssembled(ref worker, index);
            EditWorkerProductsAssembled(worker);
    }

    internal static void GetNewProductsAssembled(ref WorkerAccount worker, int index)
    {
        try
        {
            var table = new Table()
                    .MinimalBorder()
                    .BorderColor(Colors.SpectreMenu);
            table.AddColumn("[rgb(175,255,215)]Month[/]");
            table.AddColumn("[rgb(175,255,215)]Products Assembled[/]");
            table.AddRow($"[rgb(175,255,215)]{Month.MonthsList[index]}[/]",
                         $"[rgb(175,255,215)]{worker.AssembledProducts[index]}[/]");

            Console.Clear();
            Colors.ClearTerminal();
            Virginia.Menu();
            AnsiConsole.Write(table);

            Console.Write(Colors.menu + "Input the new value for this item. Input 'Exit' to return to menu.\r\n" +
                          "Input: " + Colors.input);
            string? input = Console.ReadLine()!.Trim();

            if (uint.TryParse(input, out uint assembled))
            {
                worker.AssembledProducts[index] = assembled; 
            }
            else if (input.ToLower() == "exit")
            {
                return;
            }
            else
            {
                throw new Exception();
            }
        }
        catch (Exception)
        {
            Colors.Error();
            Console.WriteLine("Invalid input. Press 'Enter' to try again.");
            Console.ReadLine();
            GetNewProductsAssembled(ref worker, index);
        }
    }

    internal static void EditWorkerProductsAssembledHeader(WorkerAccount worker)
    {
        Console.Clear();
        Colors.ClearTerminal();
        Virginia.Menu();

        Console.Clear();
        Colors.ClearTerminal();
        Virginia.Menu();
        var table = new Table()
                    .MinimalBorder()
                    .BorderColor(Colors.SpectreMenu)
                    .ShowRowSeparators();
        Console.WriteLine(Colors.menu + $"{worker.WorkerName}'s products assembled");
        table.AddColumn("[rgb(175,255,215)]Number[/]");
        table.AddColumn("[rgb(175,255,215)]Month[/]");
        table.AddColumn("[rgb(175,255,215)]Products Assembled[/]");

        for (int i = 0; i < 12; i++)
        {
            table.AddRow($"[rgb(175,255,215)]{i+1}[/]", $"[rgb(175,255,215)]{Month.MonthsList[i]}[/]", $"[rgb(175,255,215)]{worker.AssembledProducts[i].FormatAmount()}[/]");
        }

        AnsiConsole.Write(table);
    }

    internal static int GetMonthIndexForProductsAssembled(WorkerAccount worker)
    {
        try
        {
            EditWorkerProductsAssembledHeader(worker);
            Console.WriteLine(Colors.menu + "Input the number or month of the item to edit. Input 'Exit' to return to menu.");
            Console.Write("Input: " + Colors.input);
            string? name = Console.ReadLine()!.Trim();
            int exit = -2;

            if (int.TryParse(name, out int index) && index <= 12 && index > 0)
            {
                return index - 1;
            }

            int MonthIndex = Month.MonthsList.IndexOf(name);

            bool MonthExists = MonthIndex != -1;

            if (name!.ToLower() == "exit")
            {
                return exit;
            }
            else if (MonthExists == false)
            {
                Colors.Error();
                Console.WriteLine("Item doesn't exists. Press 'Enter' to try again.");
                Console.ReadLine();
                return GetMonthIndexForProductsAssembled(worker);
            }

            return MonthIndex;
        }
        catch (Exception)
        {
            Colors.Error();
            Console.WriteLine("Invalid input. Press 'Enter' to try again.");
            Console.ReadLine();
            return GetMonthIndexForProductsAssembled(worker);
        }
    }

    internal static void EditWorkerAttendance(WorkerAccount worker)
    {
            int index = GetMonthIndexForAttendance(worker);

            if (index == -2)
                return;

            GetNewDaysWorked(ref worker, index);
            EditWorkerAttendance(worker);
    }

    internal static int GetMonthIndexForAttendance(WorkerAccount worker)
    {
        try
        {
            EditWorkerAttendanceHeader(worker);
            Console.WriteLine(Colors.menu + "Input the number or month of the item to edit. Input 'Exit' to return to menu.");
            Console.Write("Input: " + Colors.input);
            string? name = Console.ReadLine()!.Trim();
            int exit = -2;

            if (int.TryParse(name, out int index) && index <= 12 && index > 0)
            {
                return index - 1;
            }

            int MonthIndex = Month.MonthsList.IndexOf(name);

            bool MonthExists = MonthIndex != -1;

            if (name!.ToLower() == "exit")
            {
                return exit;
            }
            else if (MonthExists == false)
            {
                Colors.Error();
                Console.WriteLine("Item doesn't exists. Press 'Enter' to try again.");
                Console.ReadLine();
                return GetMonthIndexForAttendance(worker);
            }

            return MonthIndex;
        }
        catch (Exception)
        {
            Colors.Error();
            Console.WriteLine("Invalid input. Press 'Enter' to try again.");
            Console.ReadLine();
            return GetMonthIndexForAttendance(worker);
        }
    }

    internal static void GetNewDaysWorked(ref WorkerAccount worker, int index)
    {
        try
        {
            var table = new Table()
                    .MinimalBorder()
                    .BorderColor(Colors.SpectreMenu);
            table.AddColumn("[rgb(175,255,215)]Month[/]");
            table.AddColumn("[rgb(175,255,215)]Products Assembled[/]");
            table.AddRow($"[rgb(175,255,215)]{Month.MonthsList[index]}[/]", $"[rgb(175,255,215)]{worker.DaysWorked[index]}[/]");

            Console.Clear();
            Colors.ClearTerminal();
            Virginia.Menu();
            AnsiConsole.Write(table);

            Console.Write(Colors.menu + "Input the new value for this item. Input 'Exit' to return to menu.\r\n" +
                          "Input: " + Colors.input);
            string? input = Console.ReadLine()!.Trim();

            if (uint.TryParse(input, out uint daysworked) && daysworked <= Month.MonthsDays[index])
            {
                worker.DaysWorked[index] = daysworked;
            }
            else if (input.ToLower() == "exit")
            {
                return;
            }
            else
            {
                throw new Exception();
            }
        }
        catch (Exception)
        {
            Colors.Error();
            Console.WriteLine("Invalid input. Press 'Enter' to try again.");
            Console.ReadLine();
            GetNewDaysWorked(ref worker, index);
        }
    }

    internal static void EditWorkerAttendanceHeader(WorkerAccount worker)
    {
        Console.Clear();
        Colors.ClearTerminal();
        Virginia.Menu();

        Console.Clear();
        Colors.ClearTerminal();
        Virginia.Menu();
        var table = new Table()
                    .MinimalBorder()
                    .BorderColor(Colors.SpectreMenu)
                    .ShowRowSeparators();
        Console.WriteLine(Colors.menu + $"{worker.WorkerName}'s days worked");
        table.AddColumn("[rgb(175,255,215)]Number[/]");
        table.AddColumn("[rgb(175,255,215)]Month[/]");
        table.AddColumn("[rgb(175,255,215)]Days Worked[/]");

        for (int i = 0; i < 12; i++)
        {
            table.AddRow($"[rgb(175,255,215)]{i + 1}[/]", $"[rgb(175,255,215)]{Month.MonthsList[i]}[/]", $"[rgb(175,255,215)]{worker.DaysWorked[i]}[/]");
        }

        AnsiConsole.Write(table);
    }

    internal static void EditWorkerSalary(WorkerAccount worker)
    {
        try
        {
            Console.Clear();
            Colors.ClearTerminal();
            EditWorkerSalaryHeader(worker.WorkerName, worker.DailySalary.FormatMoney());

            Console.WriteLine("Input the new salary for the worker");
            Console.Write("Input: " + Colors.input);
            string? input = Console.ReadLine()!.Trim();

            if (input!.ToLower() == "exit")
            {
                return;
            }
            if (double.TryParse(input, out double salary) && salary >= 500)
            {
                worker.DailySalary = salary;
            }
            else
            {
                throw new Exception();
            }
        }
        catch (Exception)
        {
            Colors.Error();
            Console.WriteLine("Invalid salary. Salary cannot be less than 500. Press 'Enter' to try again.");
            Console.ReadLine();
            EditWorkerSalary(worker);
        }
    }

    internal static void EditWorkerSalaryHeader(string? workername, string? salary)
    {
        string? Title = "Edit Worker Salary";
        string? WorkerName = "Worker: " + workername;
        string? WorkerSalary = "Daily Salary: " + salary;

        int[] lengths = [Title.Length, WorkerName.Length, WorkerSalary.Length];
        int maxlength = lengths.Max();

        string menuline = AdjustedMenuLine(maxlength + 2);

        Virginia.Menu();

        Colors.Menu();
        Console.WriteLine($"╒{menuline}╕\r\n" +
                          $"│ {Colors.input}{AdjustSpace(Title, maxlength)} {Colors.menu}│\r\n" +
                          $"╞{menuline}╡\r\n" +
                          $"│ {Colors.input}{AdjustSpace(WorkerName, maxlength)} {Colors.menu}│\r\n" +
                          $"╞{menuline}╡\r\n" +
                          $"│ {Colors.input}{AdjustSpace(WorkerSalary, maxlength)} {Colors.menu}│\r\n" +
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

internal class RemoveProductFunctions
{
    internal static int GetProductIndex(List<VirginiaProduct> products)
    {
        try
        {
            Console.Clear();
            Colors.ClearTerminal();
            Virginia.Menu();
            RemoveProductHeader();

            int productnumber = 1;
            foreach (VirginiaProduct product in products)
            {
                Console.WriteLine(Colors.menu + "Product " + Colors.menunumber(productnumber) + ": " + Colors.input + product.ProductName);
                productnumber++;
            }

            Console.WriteLine(Colors.menu + "Input the product name or number to be removed");
            Console.Write("Input: " + Colors.input);
            string? name = Console.ReadLine()!.Trim();
            int exit = -2;

            if (int.TryParse(name, out int index) && index < productnumber && index > 0)
            {
                return index - 1;
            }

            int ProductIndex = products.FindIndex(x => x.ProductName == name);

            bool ProductExists = ProductIndex != -1;

            if (name!.ToLower() == "exit")
            {
                return exit;
            }
            else if (ProductExists == false)
            {
                Colors.Error();
                Console.WriteLine("Username doesn't exists. Press 'Enter' to try again.");
                Console.ReadLine();
                return GetProductIndex(products);
            }

            return ProductIndex;
        }
        catch (Exception)
        {
            Colors.Error();
            Console.WriteLine("Invalid input. Press 'Enter' to try again.");
            Console.ReadLine();
            return GetProductIndex(products);
        }
    }

    internal static void RemoveProductHeader()
    {
        Colors.Menu();
        Console.WriteLine($"╒════════════════════════════════╕\r\n" +
                          $"│{Colors.input} Remove Product Menu            {Colors.menu}│\r\n" +
                          $"╞════════════════════════════════╡\r\n" +
                          $"│{Colors.input} Input 'Exit' to return to menu {Colors.menu}│\r\n" +
                          $"╘════════════════════════════════╛");
    }
}

internal class AttendanceCheckingFunctions
{
    internal static void ActiveAccountsHeader(string? time)
    {

        string title = $"Accounts logged in today [{time}]";
        int MaxLength = title.Length;

        string menuline = DisplayProductFunctions.AdjustedMenuLine(MaxLength + 2);

        Colors.Menu();
        Console.WriteLine($"╒{menuline}╕\r\n" +
                          $"│ {Colors.input}{DisplayProductFunctions.AdjustSpace(title, MaxLength)} {Colors.menu}│\r\n" +
                          $"╘{menuline}╛");
    }

    internal static void InactiveAccountsHeader()
    {
        Colors.Menu();
        Console.WriteLine($"╒═══════════════════╕\r\n" +
                          $"│{Colors.input} Inactive Accounts {Colors.menu}│\r\n" +
                          $"╘═══════════════════╛");
    }
}

internal class AdminRemoveProductFunctions
{
    internal static int GetAccountIndex(List<StandardAccount> standards)
    {
        try
        {
            Console.Clear();
            Colors.ClearTerminal();

            Virginia.Menu();
            Colors.Menu();
            Console.WriteLine($"╒════════════════════════════════╕\r\n" +
                              $"│{Colors.input} Remove Product Menu            {Colors.menu}│\r\n" +
                              $"╞════════════════════════════════╡\r\n" +
                              $"│{Colors.input} Input 'Exit' to return to menu {Colors.menu}│\r\n" +
                              $"╘════════════════════════════════╛");

            int accountnumber = 1;
            foreach (StandardAccount standard in standards)
            {
                Console.WriteLine(Colors.menu + "Account " + Colors.menunumber(accountnumber) + ": " + standard.Username);
                accountnumber++;
            }

            Console.WriteLine("\nInput username or number of the account");
            Console.Write("Input: " + Colors.input);
            string? username = Console.ReadLine()!.Trim();
            int exit = -2;

            if (int.TryParse(username, out int index) && index < accountnumber && index > 0)
            {
                return index - 1;
            }

            int StandardIndex = standards.FindIndex(x => x.Username == username);

            bool StandardUsernameExists = StandardIndex != -1;

            if (username!.ToLower() == "exit")
            {
                return exit;
            }
            else if (StandardUsernameExists == false)
            {
                Colors.Error();
                Console.WriteLine("Username doesn't exists. Press 'Enter' to try again.");
                Console.ReadLine();
                return GetAccountIndex(standards);
            }

            return StandardIndex;
        }
        catch (Exception)
        {
            Colors.Error();
            Console.WriteLine("Invalid input. Press 'Enter' to try again.");
            Console.ReadLine();
            return GetAccountIndex(standards);
        }
    }
    internal static int GetProductIndex(List<VirginiaProduct> products)
    {
        try
        {
            Console.Clear();
            Colors.ClearTerminal();

            Virginia.Menu();
            Colors.Menu();
            Console.WriteLine($"╒════════════════════════════════╕\r\n" +
                              $"│{Colors.input} Remove Product Menu            {Colors.menu}│\r\n" +
                              $"╞════════════════════════════════╡\r\n" +
                              $"│{Colors.input} Input 'Exit' to return to menu {Colors.menu}│\r\n" +
                              $"╘════════════════════════════════╛");

            int productnumber = 1;
            foreach (VirginiaProduct product in products)
            {
                Console.WriteLine(Colors.menu + "Product " + Colors.menunumber(productnumber) + ": " + Colors.input + product.ProductName);
                productnumber++;
            }

            Console.WriteLine(Colors.menu + "Input the product name or number");
            Console.Write("Input: " + Colors.input);
            string? name = Console.ReadLine()!.Trim();
            int exit = -2;

            if (int.TryParse(name, out int index) && index < productnumber && index > 0)
            {
                return index - 1;
            }

            int ProductIndex = products.FindIndex(x => x.ProductName == name);

            bool ProductExists = ProductIndex != -1;

            if (name!.ToLower() == "exit")
            {
                return exit;
            }
            else if (ProductExists == false)
            {
                Colors.Error();
                Console.WriteLine("Username doesn't exists. Press 'Enter' to try again.");
                Console.ReadLine();
                return GetProductIndex(products);
            }

            return ProductIndex;
        }
        catch (Exception)
        {
            Colors.Error();
            Console.WriteLine("Invalid input. Press 'Enter' to try again.");
            Console.ReadLine();
            return GetProductIndex(products);
        }
    }
}

internal class DisplayFinances
{
    internal static int GetAccountIndex(List<StandardAccount> standards)
    {
        try
        {
            Console.Clear();
            Colors.ClearTerminal();

            Virginia.Menu();
            Colors.Menu();
            Console.WriteLine($"╒════════════════════════════════╕\r\n" +
                              $"│{Colors.input} Display Product Finances Menu  {Colors.menu}│\r\n" +
                              $"╞════════════════════════════════╡\r\n" +
                              $"│{Colors.input} Input 'Exit' to return to menu {Colors.menu}│\r\n" +
                              $"╘════════════════════════════════╛");

            int accountnumber = 1;
            foreach (StandardAccount standard in standards)
            {
                Console.WriteLine(Colors.menu + "Account " + Colors.menunumber(accountnumber) + ": " + Colors.input + standard.Username);
                accountnumber++;
            }

            Console.WriteLine(Colors.menu + "\nInput username or number of the account");
            Console.Write("Input: " + Colors.input);
            string? username = Console.ReadLine()!.Trim();
            int exit = -2;

            if (int.TryParse(username, out int index) && index < accountnumber && index > 0)
            {
                return index - 1;
            }

            int StandardIndex = standards.FindIndex(x => x.Username == username);

            bool StandardUsernameExists = StandardIndex != -1;

            if (username!.ToLower() == "exit")
            {
                return exit;
            }
            else if (StandardUsernameExists == false)
            {
                Colors.Error();
                Console.WriteLine("Username doesn't exists. Press 'Enter' to try again.");
                Console.ReadLine();
                return GetAccountIndex(standards);
            }

            return StandardIndex;
        }
        catch (Exception)
        {
            Colors.Error();
            Console.WriteLine("Invalid input. Press 'Enter' to try again.");
            Console.ReadLine();
            return GetAccountIndex(standards);
        }
    }

    internal static void DisplayTypeIndex(List<VirginiaProduct> products, string? username)
    {
        try
        {
            string Username = "Account: " + username;
            string Title =    "Display Finances Menu";
            string one =      "Total retail price per product";
            string two =      "Total manufacturing cost per product";
            string three =    "Estimated profit per product";
            string exit =     "Exit";

            int[] lengths = [Username.Length, Title.Length, two.Length + 4];
            int MaxLength = lengths.Max();
            int itemMaxLength = MaxLength - 4;
            string menuline = AdjustedMenuLine(MaxLength + 2);

            Console.Clear();
            Colors.ClearTerminal();
            Virginia.Menu();
            Colors.Menu();
            Console.WriteLine($"╒{menuline}╕\r\n" +
                              $"│ {Colors.input}{AdjustSpace(Title, MaxLength)} {Colors.menu}│\r\n" +
                              $"╞{menuline}╡\r\n" +
                              $"│ {Colors.input}{AdjustSpace(Username, MaxLength)} {Colors.menu}│\r\n" +
                              $"╞{menuline}╡\r\n" +
                              $"│ {Colors.menunumber(1)} {Colors.input}{AdjustSpace(one, itemMaxLength)} {Colors.menu}│\r\n" +
                              $"│ {Colors.menunumber(2)} {Colors.input}{AdjustSpace(two, itemMaxLength)} {Colors.menu}│\r\n" +
                              $"│ {Colors.menunumber(3)} {Colors.input}{AdjustSpace(three, itemMaxLength)} {Colors.menu}│\r\n" +
                              $"│ {Colors.menunumber(4)} {Colors.input}{AdjustSpace(exit, itemMaxLength)} {Colors.menu}│\r\n" +
                              $"╘{menuline}╛");
            Console.Write(Colors.menu + "Input: " + Colors.input);
            byte option = byte.Parse(Console.ReadLine()!.Trim());
            switch (option)
            {
                case 1:
                    TotalRetailPrice(products, username);
                    DisplayTypeIndex(products, username);
                    break;
                case 2:
                    TotalManufacturingCost(products, username);
                    DisplayTypeIndex(products, username);
                    break;
                case 3:
                    TotalProfit(products, username);
                    DisplayTypeIndex(products, username);
                    break;
                case 4:
                    break;
                default:
                    throw new Exception();
            }
        }
        catch
        {
            Colors.Error();
            Console.WriteLine("Invalid input. Press 'Enter' to try again.");
            Console.ReadLine();
            DisplayTypeIndex(products, username);
        }
    }

    internal static void TotalRetailPrice(List<VirginiaProduct> products, string? username)
    {
        Console.Clear();
        Colors.ClearTerminal();
        Virginia.Menu();

        Console.WriteLine(Colors.menu + "\r\nAccount: " + Colors.input + username + "\r\n");

        var title = new Text($"Total retail price this year per product", new Style(foreground: Colors.SpectreMenu));
        AnsiConsole.Write(title);
        AnsiConsole.WriteLine("\n");

        var barchart = new BarChart().UseValueFormatter(x => x.FormatMoney()!);

        if (products.Count == 0)
        {
            Console.WriteLine(Colors.menu + "\r\nEmpty\r\n");
        }
        else
        {
            for (int i = 0; i < products.Count; i++)
            {
                if ((i + 1) % 2 == 0)
                {
                    if (products[i].TotalProduced == 0)
                    {
                        barchart.AddItem($"[rgb(231,72,86)]{products[i].ProductName}[/]",
                                     products[i].TotalManufacturedYear * products[i].RetailPrice,
                                     Colors.SpectreVirginia);
                    }
                    else
                    {
                        barchart.AddItem($"[rgb(231,72,86)]{products[i].ProductName}[/]",
                                     products[i].TotalProduced * products[i].RetailPrice,
                                     Colors.SpectreVirginia);
                    }
                }
                else
                {
                    if (products[i].TotalProduced == 0)
                    {
                        barchart.AddItem($"[LightGoldenrod1]{products[i].ProductName}[/]",
                                     products[i].TotalManufacturedYear * products[i].RetailPrice,
                                     Color.LightGoldenrod1);
                    }
                    else
                    {
                        barchart.AddItem($"[LightGoldenrod1]{products[i].ProductName}[/]",
                                     products[i].TotalProduced * products[i].RetailPrice,
                                     Color.LightGoldenrod1);
                    }
                }
            }

            AnsiConsole.Write(barchart);
        }

        Console.WriteLine();
        Console.Write(Colors.menu + "Press 'Enter' to return to menu. ");
        Console.ReadLine();
    }
    internal static void TotalManufacturingCost(List<VirginiaProduct> products, string? username)
    {
        Console.Clear();
        Colors.ClearTerminal();
        Virginia.Menu();

        Console.WriteLine(Colors.menu + "\r\nAccount: " + Colors.input + Colors.input + username + "\r\n");

        var title = new Text($"Total retail price this year per product", new Style(foreground: Colors.SpectreMenu));
        AnsiConsole.Write(title);
        AnsiConsole.WriteLine("\n");

        var barchart = new BarChart().UseValueFormatter(x => x.FormatMoney()!);

        if (products.Count == 0)
        {
            Console.WriteLine(Colors.menu + "\r\nEmpty\r\n");
        }
        else
        {
            for (int i = 0; i < products.Count; i++)
            {
                if ((i + 1) % 2 == 0)
                {
                    if (products[i].TotalProduced == 0)
                    {
                        barchart.AddItem($"[rgb(231,72,86)]{products[i].ProductName}[/]",
                                     products[i].TotalManufacturedYear * products[i].ManufacturingCost,
                                     Colors.SpectreVirginia);
                    }
                    else
                    {
                        barchart.AddItem($"[rgb(231,72,86)]{products[i].ProductName}[/]",
                                     products[i].TotalProduced * products[i].ManufacturingCost,
                                     Colors.SpectreVirginia);
                    }
                }
                else
                {
                    if (products[i].TotalProduced == 0)
                    {
                        barchart.AddItem($"[LightGoldenrod1]{products[i].ProductName}[/]",
                                     products[i].TotalManufacturedYear * products[i].ManufacturingCost,
                                     Color.LightGoldenrod1);
                    }
                    else
                    {
                        barchart.AddItem($"[LightGoldenrod1]{products[i].ProductName}[/]",
                                     products[i].TotalProduced * products[i].ManufacturingCost,
                                     Color.LightGoldenrod1);
                    }
                }
            }

            AnsiConsole.Write(barchart);
        }

        Console.WriteLine();
        Console.Write(Colors.menu + "Press 'Enter' to return to menu. ");
        Console.ReadLine();
    }
    internal static void TotalProfit(List<VirginiaProduct> products, string? username)
    {
        Console.Clear();
        Colors.ClearTerminal();
        Virginia.Menu();

        Console.WriteLine(Colors.menu + "\r\nAccount: " + Colors.input + username + "\r\n");

        var title = new Text($"Total retail price this year per product", new Style(foreground: Colors.SpectreMenu));
        AnsiConsole.Write(title);
        AnsiConsole.WriteLine("\n");

        var barchart = new BarChart().UseValueFormatter(x => x.FormatMoney()!);

        if (products.Count == 0)
        {
            Console.WriteLine(Colors.menu + "\r\nEmpty\r\n");
        }
        else
        {
            for (int i = 0; i < products.Count; i++)
            {
                if ((i + 1) % 2 == 0)
                {
                    if (products[i].TotalProduced == 0)
                    {
                        barchart.AddItem($"[rgb(231,72,86)]{products[i].ProductName}[/]",
                                     products[i].TotalManufacturedYear * ((products[i].RetailPrice - products[i].ManufacturingCost) - products[i].ManufacturingCost),
                                     Colors.SpectreVirginia);
                    }
                    else
                    {
                        barchart.AddItem($"[rgb(231,72,86)]{products[i].ProductName}[/]",
                                     products[i].TotalProduced * (products[i].RetailPrice - products[i].ManufacturingCost),
                                     Colors.SpectreVirginia);
                    }
                }
                else
                {
                    if (products[i].TotalProduced == 0)
                    {
                        barchart.AddItem($"[LightGoldenrod1]{products[i].ProductName}[/]",
                                     products[i].TotalManufacturedYear * (products[i].RetailPrice - products[i].ManufacturingCost),
                                     Color.LightGoldenrod1);
                    }
                    else
                    {
                        barchart.AddItem($"[LightGoldenrod1]{products[i].ProductName}[/]",
                                     products[i].TotalProduced * (products[i].RetailPrice - products[i].ManufacturingCost),
                                     Color.LightGoldenrod1);
                    }
                }
            }

            AnsiConsole.Write(barchart);
        }

        Console.WriteLine();
        Console.Write(Colors.menu + "Press 'Enter' to return to menu. ");
        Console.ReadLine();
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