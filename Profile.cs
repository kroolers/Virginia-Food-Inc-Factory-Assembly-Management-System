using Spectre.Console;
using System;
using System.Collections.Generic;
using System.Text;
using System.Timers;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Virginia_Food_Inc_Management_System_Application;

public class VirginiaProduct
{
    private string? productName = "";
    public string? ProductName { get { return this.productName; } set { this.productName = value; } }

    private double retailPrice = 0;
    public double RetailPrice { get { return this.retailPrice; } set { this.retailPrice = value; } }

    private double manufacturingCost = 0;
    public double ManufacturingCost { get { return this.manufacturingCost; } set { this.manufacturingCost = value; } }

    private uint totalProduced = 0;
    public uint TotalProduced { get { return this.totalProduced; } set { this.totalProduced = value; } }

    private List<WorkerAccount> workers = new List<WorkerAccount> { };
    public List<WorkerAccount> Workers { get { return this.workers; } set { this.workers = value; } }

    public uint[] ManufacturedTotalMonth 
    { 
        get 
        {
            uint[] total = new uint[12];
            foreach (WorkerAccount worker in this.workers)
            {
                for (uint i = 0; i < 12; i++)
                {
                    total[i] += worker.AssembledProducts[i];
                }
            }
            return total; 
        }
        set
        {
            ManufacturedTotalMonth = value;
        }
    }

    public uint TotalManufacturedYear
    {
        get
        {
            uint totalyear = 0;
            foreach (uint totalmonth in ManufacturedTotalMonth)
            {
                totalyear += totalmonth;
            }
            return totalyear;
        }
        set
        {
            TotalManufacturedYear = value;
        }
    }

    public VirginiaProduct(string? productname, double retailprice, double manufacturingcost)
    {
        this.productName = productname;
        this.manufacturingCost = manufacturingcost;
        this.retailPrice = retailprice;
    }

    public VirginiaProduct(string? productname, double retailprice, double manufacturingcost, uint total)
    {
        this.productName = productname;
        this.manufacturingCost = manufacturingcost;
        this.retailPrice = retailprice;
        this.totalProduced = total;
    }

    public VirginiaProduct(string? productname, double retailprice, double manufacturingcost, uint total, List<WorkerAccount> workeraccounts)
    {
        this.productName = productname;
        this.manufacturingCost = manufacturingcost;
        this.retailPrice = retailprice;
        this.totalProduced = total;
        this.workers = workeraccounts;
    }
}

public abstract class Account
{
    private string? datecreated = "";
    private string? username = "";
    private string? password = "";
    private string? attendance = "Not logged in yet";
    public string? DateCreated { get { return this.datecreated; } set { this.datecreated = value; } }
    public string? Username { get { return this.username; } set { this.username = value; } }
    public string? Password { get { return this.password; } set { this.password = value; } }
    public string? Attendance { get { return this.attendance; } set { this.attendance = value; } }
}

public class StandardAccount : Account
{
    private List<VirginiaProduct> vfiproducts = new List<VirginiaProduct> { };
    public List<VirginiaProduct> VFIproducts { get { return this.vfiproducts; } set { this.vfiproducts = value; } }

    public void AddProduct()
    {
        try
        {
            string? Name = AddProductFunctions.ProductNameSelector(Username);

            if (Name!.ToLower() == "exit")
                return;

            double Price = AddProductFunctions.Price(Name);
            double Cost = AddProductFunctions.Cost(Name, Price);
            string? time = DateTime.Now.ToString("MM.dd.yyyy HH:mm:ss.fff");

            Console.Clear();
            Colors.ClearTerminal();
            AddProductFunctions.ProductHeader(Name, Price.FormatMoney(), Cost.FormatMoney());

            VFIproducts.Add(new VirginiaProduct(Name,Price,Cost));

            FileHandling.VFIproductsWriter(VFIproducts, Username);

            Console.Write(Colors.green + $"Product successfully added [{time}]\n\n" +
                            Colors.menu + "Press 'Enter' to return to menu. ");

            Console.ReadLine();
        }
        catch (Exception error)
        {
            Colors.Error();
            Console.WriteLine("Error!\n" + error.ToString());
            Console.Write(Colors.menu + "Try Again? [Y/N]: " + Colors.input);
            var option = Console.ReadLine();

            if (option == "Y")
                AddProduct();
            else
                Environment.Exit(0);
        }
    }
    public void RemoveProduct()
    {
        try
        {
            int exit = -2;
            int index = RemoveProductFunctions.GetProductIndex(vfiproducts);

            if (index == exit)
                return;

            Console.Write(Colors.menu + "Are you sure you want to remove the product? [Y/N]: " + Colors.input);
            string? option = Console.ReadLine();

            if (option!.ToLower() != "y")
            {
                index = exit;
                RemoveProduct();
            }
                
            FileHandling.VFIproductWorkerFolderRemover(Username, vfiproducts[index].ProductName);

            vfiproducts.RemoveAt(index);

            FileHandling.VFIproductsWriter(vfiproducts, Username);
            
            string? time = DateTime.Now.ToString("MM.dd.yyyy HH:mm:ss.fff");
            Console.Write(Colors.green + $"\nProduct successfully removed [{time}]\n\n" +
                            Colors.menu + "Press 'Enter' to return to menu. ");

            Console.ReadLine();
        }
        catch (Exception)
        {
            Colors.Error();
            Console.WriteLine("Invalid input. Press 'Enter' to try again.");
            Console.ReadLine();
            RemoveProduct();
        }
    }
    public void DisplayProducts()
    {
        int index = DisplayProductFunctions.GetProductIndex(vfiproducts);

        if (index == -2)
            return;

        DisplayProductFunctions.DisplayProductsSelector(Username, vfiproducts[index]);
        DisplayProducts();
    }
    public void EditProductDetails()
    {
        int index = EditProductFunctions.GetProductIndex(vfiproducts);

        if (index == -2)
            return;

        EditProductFunctions.AddOrEditWorker(vfiproducts[index], Username);
        
        EditProductDetails();
    }
    public void DisplayTotalAssembled()
    {
        DisplayProductFunctions.TotalProductsAssembledMenu(vfiproducts);
    }

    public StandardAccount(string? username, string? password, string? datecreated)
    {
        this.Username = username;
        this.Password = password;
        this.DateCreated = datecreated;
    }
    public StandardAccount(string? username, string? password, string? datecreated, string? attendance)
    {
        this.Username = username;
        this.Password = password;
        this.DateCreated = datecreated;
        this.Attendance = attendance;
    }
}

public class AdminAccount : Account
{
    public void CreateAdminAccount(ref List<AdminAccount> admins, List<StandardAccount> standards)
    {
        try
        {
            string? username = CreateAccountFunctions.EnterUsername(admins, standards);
            if (username!.ToLower() == "exit") return;

            string? password = CreateAccountFunctions.EnterPassword(username);
            if (password!.ToLower() == "exit") return;

            string? time = DateTime.Now.ToString("MM.dd.yyyy");

            admins.Add(new AdminAccount(username, password, time));

            Console.Write(Colors.green + $"\nAdmin account successfully created [{time}]\n\n" +
                            Colors.menu + "Press 'Enter' to return to menu. ");


            Console.ReadLine();
        }
        catch (Exception error)
        {
            Colors.Error();
            Console.WriteLine("Error!\n" + error.ToString());
            Console.Write(Colors.menu + "Try Again? [Y/N]: " + Colors.input);
            var option = Console.ReadLine();

            if (option == "Y")
                CreateAdminAccount(ref admins, standards);
            else
                Environment.Exit(0);
        }

    }

    public void CreateStandardAccount(List<AdminAccount> admins, ref List<StandardAccount> standards)
    {
        try
        {
            string? username = CreateAccountFunctions.EnterUsername(admins, standards);
            if (username!.ToLower() == "exit") return;

            string? password = CreateAccountFunctions.EnterPassword(username);
            if (password!.ToLower() == "exit") return;

            string? time = DateTime.Now.ToString("MM.dd.yyyy");

            standards.Add(new StandardAccount(username, password, time));

            FileHandling.SupervisorProductsFolderChecker(username);
            FileHandling.VFIproductsChecker(username);

            Console.Write(Colors.green + $"\nSupervisor account successfully created [{time}]\n\n" +
                            Colors.menu + "Press 'Enter' to return to menu. ");

            Console.ReadLine();
        }
        catch (Exception error)
        {
            Colors.Error();
            Console.WriteLine("Error!\n" + error.ToString());
            Console.Write(Colors.menu + "Try Again? [Y/N]: " + Colors.input);
            var option = Console.ReadLine();

            if (option == "Y")
                CreateStandardAccount(admins, ref standards);
            else
                Environment.Exit(0);
        }
    }
    
    public void DeleteAccount(ref List<AdminAccount> admins, ref List<StandardAccount> standards, int accountindex)
    {
        try
        {
            int[] IndexAndType = DeleteAccountFunctions.EnterUsername(admins, standards, accountindex);
            byte index = 0, type = 1;
            byte admin = 1, standard = 2, exit = 0;
            int Index = IndexAndType[index], Type = IndexAndType[type];
            if (Type == exit)
                return;

            Console.Write(Colors.menu + "Are you sure you want to delete the account? [Y/N]: " + Colors.input);
            string? option = Console.ReadLine();

            if (option!.ToLower() != "y")
            {
                Type = exit;
                DeleteAccount(ref admins, ref standards, accountindex);
            }
                

            if (Type == admin)
            {
                admins.Remove(admins[Index]);
                FileHandling.AdminAccountsWriter(admins);
            }
            else if (Type == standard)
            {
                FileHandling.SupervisorProductsFolderRemover(standards[Index].Username);
                standards.Remove(standards[Index]);
                FileHandling.StandardAccountsWriter(standards);
            }
                
            string? time = DateTime.Now.ToString("MM.dd.yyyy HH:mm:ss.fff");
            Console.Write(Colors.green + $"\nAccount successfully deleted [{time}]\n\n" +
                            Colors.menu + "Press 'Enter' to return to menu. ");

            Console.ReadLine();
        }
        catch (Exception error)
        {
            Colors.Error();
            Console.WriteLine("Error!\n" + error.ToString());
            Console.Write(Colors.menu + "Try Again? [Y/N]: " + Colors.input);
            var option = Console.ReadLine();

            if (option == "Y")
                DeleteAccount(ref admins, ref standards, accountindex);
            else
                Environment.Exit(0);
        }
    }
    public void DisplayAllAccounts(List<AdminAccount> admins, List<StandardAccount> standards)
    {
        Console.Clear();
        Colors.ClearTerminal();
        Virginia.Menu();

        Console.Write(Colors.menu +
                              $"╒═══════════════════╕\r\n" +
                              $"│{Colors.input} All Accounts List {Colors.menu}│\r\n" +
                              $"╘═══════════════════╛\r\n");

        var table = new Table()
            .MinimalBorder()
            .BorderColor(Colors.SpectreMenu)
            .ShowRowSeparators();
        table.AddColumn("[rgb(175,255,215)]Type[/]");
        table.AddColumn("[rgb(175,255,215)]Username[/]");
        table.AddColumn("[rgb(175,255,215)]Password[/]");
        table.AddColumn("[rgb(175,255,215)]Date Created[/]");

        foreach (AdminAccount admin in admins)
        {
            table.AddRow($"[rgb(175,255,215)]Admin[/]",
                         $"[rgb(175,255,215)]{admin.Username}[/]",
                         $"[rgb(175,255,215)]{admin.Password}[/]",
                         $"[rgb(175,255,215)]{admin.DateCreated}[/]");
        }

        foreach (StandardAccount standard in standards)
        {
            table.AddRow($"[rgb(175,255,215)]Supervisor[/]",
                         $"[rgb(175,255,215)]{standard.Username}[/]",
                         $"[rgb(175,255,215)]{standard.Password}[/]",
                         $"[rgb(175,255,215)]{standard.DateCreated}[/]");
        }

        AnsiConsole.Write(table);

        Console.Write(Colors.menu + "Press 'Enter' to return to menu. ");
        Console.ReadLine();
    }
    public void DisplayAdminAccounts(List<AdminAccount> admins)
    {
        Console.Clear();
        Colors.ClearTerminal();
        Virginia.Menu();

        Console.Write(Colors.menu +
                              $"╒═════════════════════╕\r\n" +
                              $"│{Colors.input} Admin Accounts List {Colors.menu}│\r\n" +
                              $"╘═════════════════════╛\r\n");

        var table = new Table()
            .MinimalBorder()
            .BorderColor(Colors.SpectreMenu)
            .ShowRowSeparators();
        table.AddColumn("[rgb(175,255,215)]Username[/]");
        table.AddColumn("[rgb(175,255,215)]Password[/]");
        table.AddColumn("[rgb(175,255,215)]Date Created[/]");

        foreach (AdminAccount admin in admins)
        {
            table.AddRow($"[rgb(175,255,215)]{admin.Username}[/]",
                         $"[rgb(175,255,215)]{admin.Password}[/]",
                         $"[rgb(175,255,215)]{admin.DateCreated}[/]");
        }

        AnsiConsole.Write(table);

        Console.Write(Colors.menu + "Press 'Enter' to return to menu. ");
        Console.ReadLine();
    }
    public void DisplayStandardAccounts(List<StandardAccount> standards)
    {
        Console.Clear();
        Colors.ClearTerminal();
        Virginia.Menu();

        Console.Write(Colors.menu +
                              $"╒══════════════════════════╕\r\n" +
                              $"│{Colors.input} Supervisor Accounts List {Colors.menu}│\r\n" +
                              $"╘══════════════════════════╛\r\n");

        if (standards.Count == 0)
        {
            Console.WriteLine("\r\nEmpty\r\n");
            Console.Write(Colors.menu + "Press 'Enter' to return to menu. ");
            Console.ReadLine();
            return;
        }

        var table = new Table()
            .MinimalBorder()
            .BorderColor(Colors.SpectreMenu)
            .ShowRowSeparators();
        table.AddColumn("[rgb(175,255,215)]Username[/]");
        table.AddColumn("[rgb(175,255,215)]Password[/]");
        table.AddColumn("[rgb(175,255,215)]Date Created[/]");

        foreach (StandardAccount standard in standards)
        {
            table.AddRow($"[rgb(175,255,215)]{standard.Username}[/]",
                         $"[rgb(175,255,215)]{standard.Password}[/]",
                         $"[rgb(175,255,215)]{standard.DateCreated}[/]");
        }

        AnsiConsole.Write(table);

        Console.Write(Colors.menu + "Press 'Enter' to return to menu. ");
        Console.ReadLine();
    }
    public void DisplayProductFinances(List<StandardAccount> standards)
    {
        int exit = -2;
        int index = DisplayFinances.GetAccountIndex(standards);

        if (index == exit)
            return;

        DisplayFinances.DisplayTypeIndex(standards[index].VFIproducts, standards[index].Username);

        DisplayProductFinances(standards);
    }
    public void RemoveProduct(ref List<StandardAccount> standards)
    {
        try
        {
            int exit = -2;
            int accountIndex = AdminRemoveProductFunctions.GetAccountIndex(standards);

            if (accountIndex == exit) 
                return;
            
            int productIndex = AdminRemoveProductFunctions.GetProductIndex(standards[accountIndex].VFIproducts);

            if (productIndex == exit)
                return;

            Console.Write(Colors.menu + "Are you sure you want to remove the product? [Y/N]: " + Colors.input);
            string? option = Console.ReadLine()!.Trim();

            if (option!.ToLower() != "y")
            {
                accountIndex = exit;
                RemoveProduct(ref standards);
            }
                

            FileHandling.VFIproductWorkerFolderRemover(standards[accountIndex].Username,
                                                       standards[accountIndex].VFIproducts[productIndex].ProductName);

            standards[accountIndex].VFIproducts.RemoveAt(productIndex);

            string? time = DateTime.Now.ToString("MM.dd.yyyy HH:mm:ss.fff");
            Console.Write(Colors.green + $"\nProduct successfully removed [{time}]\n\n" +
                            Colors.menu + "Press 'Enter' to return to menu. ");

            Console.ReadLine();
        }
        catch (Exception)
        {
            Colors.Error();
            Console.WriteLine("Invalid input. Press 'Enter' to try again.");
            Console.ReadLine();
            RemoveProduct(ref standards);
        }
    }

    public void AttendanceChecking(List<StandardAccount> standards)
    {
        byte dateIndex = 0;
        string? timeNow = DateTime.Now.ToString("MM.dd.yyyy");

        List<StandardAccount> activeAccounts = new List<StandardAccount>();
        List<StandardAccount> inactiveAccounts = new List<StandardAccount>();

        foreach (StandardAccount standard in standards)
        {
            string?[] dateArray = standard.Attendance!.Split(" ");
            if (dateArray[dateIndex] == timeNow)
            {
                activeAccounts.Add( standard );
                continue;
            }
            else
            {
                inactiveAccounts.Add(standard);
                continue;
            }
        }

        Console.Clear();
        Colors.ClearTerminal();
        Virginia.Menu();

        AttendanceCheckingFunctions.ActiveAccountsHeader(timeNow);
        activeAccounts.OrderBy(x => x.Username);

        var activetable = new Table()
            .MinimalBorder()
            .BorderColor(Colors.SpectreMenu)
            .ShowRowSeparators();
        activetable.AddColumn("[rgb(175,255,215)]Username[/]");
        activetable.AddColumn("[rgb(175,255,215)]Logged In[/]");

        foreach (StandardAccount standard in activeAccounts)
        {
            activetable.AddRow($"[rgb(175,255,215)]{standard.Username}[/]",
                         $"[rgb(175,255,215)]{standard.Attendance}[/]");
        }

        if (activeAccounts.Count <= 0)
        {
            Console.WriteLine("\nEmpty");
        }
        else
        {
            AnsiConsole.Write(activetable);
        }

        Console.WriteLine();
        AttendanceCheckingFunctions.InactiveAccountsHeader();
        inactiveAccounts.Sort((x,y) => string.Compare(x.Attendance, y.Attendance));

        var inactivetable = new Table()
            .MinimalBorder()
            .BorderColor(Colors.SpectreMenu)
            .ShowRowSeparators();
        inactivetable.AddColumn("[rgb(175,255,215)]Username[/]");
        inactivetable.AddColumn("[rgb(175,255,215)]Last Logged In[/]");

        foreach (StandardAccount standard in inactiveAccounts)
        {
            inactivetable.AddRow($"[rgb(175,255,215)]{standard.Username}[/]",
                         $"[rgb(175,255,215)]{standard.Attendance}[/]");
        }

        if (inactiveAccounts.Count <= 0)
        {
            Console.WriteLine("\nEmpty");
        }
        else
        {
            AnsiConsole.Write(inactivetable);
        }

        Console.Write(Colors.menu + "\nPress 'Enter' to return to menu. ");
        Console.ReadLine();
    }

    public AdminAccount(string? username, string? password, string? datecreated)
    {
        this.Username = username;
        this.Password = password;
        this.DateCreated = datecreated;
    }
}

public class WorkerAccount
{
    private string? workerName = "";
    private uint[] assembledProducts = new uint[12] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 };
    private double dailySalary = 500;
    private uint[] daysWorked = new uint[12] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 };

    public string? WorkerName { get { return this.workerName; } set { this.workerName = value; } }
    public uint[] AssembledProducts { get {  return this.assembledProducts; }  set { this.assembledProducts = value; }  }
    public double DailySalary { get { return this.dailySalary; } set { this.dailySalary = value; } }
    public uint[] DaysWorked { get { return this.daysWorked; } set { this.daysWorked = value; } }

    public WorkerAccount(string? name, double salary)
    {
        this.workerName = name;
        this.dailySalary = salary;
    }

    public WorkerAccount(string? name, double salary, uint[] attendance, uint[] assembledproducts)
    {
        this.workerName = name;
        this.daysWorked = attendance;
        this.assembledProducts = assembledproducts;
        this.dailySalary = salary;
    }
}