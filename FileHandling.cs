using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace Virginia_Food_Inc_Management_System_Application;

internal class FileHandling
{
    private static string MainFolderPath = "Storage";
    private static string AdminFolderPath = MainFolderPath + @"\Accounts";
    private static string StandardFolderPath = MainFolderPath + @"\Supervisor Products";
    private static string AdminAccountFile = AdminFolderPath + @"\AdminAccounts.csv";
    private static string StandardAccountFile = AdminFolderPath + @"\SupervisorAccounts.csv";

    public static void CreateAndCheckFolders()
    {
        try
        {
            if (Directory.Exists(MainFolderPath) == false)
                Directory.CreateDirectory(MainFolderPath);

            string? time = DateTime.Now.ToString("MM.dd.yyyy HH:mm:ss.fff");
            Console.WriteLine(Colors.green + $"Main folder positive [{time}]" + Colors.menu);
            Thread.Sleep(50);

            if (Directory.Exists(AdminFolderPath) == false)
                Directory.CreateDirectory(AdminFolderPath);

            time = DateTime.Now.ToString("MM.dd.yyyy HH:mm:ss.fff");
            Console.WriteLine(Colors.green + $"Admin folder positive [{time}]" + Colors.menu);
            Thread.Sleep(50);

            if (Directory.Exists(StandardFolderPath) == false)
                Directory.CreateDirectory(StandardFolderPath);

            time = DateTime.Now.ToString("MM.dd.yyyy HH:mm:ss.fff");
            Console.WriteLine(Colors.green + $"Supervisor folder positive [{time}]" + Colors.menu);
            Thread.Sleep(50);

            if (File.Exists(StandardAccountFile) == false)
                File.Create(StandardAccountFile).Close();

            time = DateTime.Now.ToString("MM.dd.yyyy HH:mm:ss.fff");
            Console.WriteLine(Colors.green + $"Supervisor accounts file positive [{time}]" + Colors.menu);
            Thread.Sleep(50);

            if (File.Exists(AdminAccountFile) == false)
                File.Create(AdminAccountFile).Close();

            time = DateTime.Now.ToString("MM.dd.yyyy HH:mm:ss.fff");
            Console.WriteLine(Colors.green + $"Admin accounts file positive [{time}]" + Colors.menu);
            Thread.Sleep(50);
        }
        catch (Exception error)
        {
            Colors.Error();
            Console.WriteLine("Error 999!\n" + error.ToString());
            Console.Write(Colors.menu + "Try Again? [Y/N]: " + Colors.input);
            var option = Console.ReadLine();

            if (option == "Y")
                CreateAndCheckFolders();

            Environment.Exit(0);
        }
    }


    public static void SupervisorProductsReader(ref List<StandardAccount> standards)
    {
        try
        {
            for (int i = 0; i < standards.Count; i++)
            {
                VFIproductsChecker(standards[i].Username);

                standards[i].VFIproducts = VFIproductsReader(standards[i].Username);
            }
        }
        catch (Exception error)
        {
            Colors.Error();
            Console.WriteLine("Error VFI-SprRdr!\n" + error.ToString());
            Console.Write(Colors.menu + "Try Again? [Y/N]: " + Colors.input);
            var option = Console.ReadLine();

            if (option == "Y")
                SupervisorProductsReader(ref standards);

            Environment.Exit(0);
        }
    }


    public static List<VirginiaProduct> VFIproductsReader(string? username)
    {
        try
        {
            string? productlistfilepath = StandardFolderPath + @"\" + username + " Products" + @$"\{username} Product List.csv";

            List<string?[]> file = new List<string?[]> { };
            List<VirginiaProduct> products = new List<VirginiaProduct>();

            if (new FileInfo(productlistfilepath).Length == 0)
            {
                return products;
            }

            using (StreamReader r = new StreamReader(productlistfilepath))
            {
                r.ReadLine();

                while (!r.EndOfStream)
                {
                    var line = r.ReadLine();
                    file.Add(line!.Split(','));
                }

            }

            byte ProductName = 0, RetailPrice = 1, ManufacturingCost = 2, TotalManufactured = 3;

            foreach (string?[] item in file)
            {
                WorkerListChecker(username, item[ProductName]);

                ProductsWorkerFolderChecker(username, item[ProductName]);

                products.Add(new VirginiaProduct(item[ProductName], double.Parse(item[RetailPrice]!), double.Parse(item[ManufacturingCost]!),
                                         uint.Parse(item[TotalManufactured]!), WorkerListReader(username, item[ProductName])));
            }

            return products;
        }
        catch (Exception error)
        {
            Colors.Error();
            Console.WriteLine("Error VFI-PrdctRdr!\n" + error.ToString());
            Console.Write(Colors.menu + "Try Again? [Y/N]: " + Colors.input);
            var option = Console.ReadLine();

            if (option == "Y")
                return VFIproductsReader(username);

            Environment.Exit(0);
            return null;
        }
    }

    public static void VFIproductsWriter(List<VirginiaProduct> products, string? username)
    {
        try
        {
            string? productlistfilepath = StandardFolderPath + @"\" + username + " Products" + @$"\{username} Product List.csv";
            using (StreamWriter w = new StreamWriter(productlistfilepath, append: false))
            {
                w.WriteLine("Product Name,Retail Price,Manufacturing Cost,Total Produced");

                foreach (VirginiaProduct product in products)
                {
                    w.WriteLine($"{product.ProductName},{product.RetailPrice}," +
                                $"{product.ManufacturingCost},{product.TotalProduced}");

                    if (Directory.Exists(StandardFolderPath + @"\" + username + " Products" + @$"\{product.ProductName} Workers") == false)
                    {
                        Directory.CreateDirectory(StandardFolderPath + @"\" + username + " Products" + @$"\{product.ProductName} Workers");
                    }
                }
            }
        }
        catch (Exception error)
        {
            Colors.Error();
            Console.WriteLine("Error VFI-PrdctWrt!\n" + error.ToString());
            Console.Write(Colors.menu + "Try Again? [Y/N]: " + Colors.input);
            var option = Console.ReadLine();

            if (option == "Y")
                VFIproductsWriter(products, username);

            Environment.Exit(0);
        }
    }

    public static void VFIproductsChecker(string? username)
    {
        try
        {
            string? productlistfilepath = StandardFolderPath + @"\" + username + " Products" + @$"\{username} Product List.csv";
            if (File.Exists(productlistfilepath) == false)
            {
                File.Create(productlistfilepath).Close();
            }
        }
        catch (Exception error)
        {
            Colors.Error();
            Console.WriteLine("Error VFI-PrdctChk!\n" + error.ToString());
            Console.Write(Colors.menu + "Try Again? [Y/N]: " + Colors.input);
            var option = Console.ReadLine();

            if (option == "Y")
                VFIproductsChecker(username);

            Environment.Exit(0);
        }
    }

    public static void VFIproductWorkerFolderRemover(string? username, string? productname)
    {
        string? filepath = StandardFolderPath + @"\" + username + " Products" + @$"\{productname} Workers";

        Directory.Delete(filepath, true);
    }


    public static List<WorkerAccount> WorkerListReader(string? username, string? productname)
    {
        try
        {
            string? workerfolderpath = StandardFolderPath + @"\" + username + " Products" + @$"\{productname} Workers";

            string? workerlistfilepath = workerfolderpath + @$"\{username} Worker List.csv";

            List<string?[]> file = new List<string?[]> { };
            List<WorkerAccount> workers = new List<WorkerAccount>();

            if (new FileInfo(workerlistfilepath).Length == 0)
            {
                return workers;
            }

            using (StreamReader r = new StreamReader(workerlistfilepath))
            {
                r.ReadLine();

                while (!r.EndOfStream)
                {
                    var line = r.ReadLine();
                    file.Add(line!.Split(','));
                }

            }

            byte WorkerName = 0, DailySalary = 1;

            foreach (string?[] item in file)
            {
                WorkerDetailsFolderChecker(username, productname, item[WorkerName]);

                WorkerAssembledProductsChecker(username, item[WorkerName], productname);
                WorkerAttendanceChecker(username, item[WorkerName], productname);

                workers.Add(new WorkerAccount(item[WorkerName], double.Parse(item[DailySalary]!), 
                                WorkerAssembledProductsReader(username, item[WorkerName], productname),
                                WorkerAttendanceReader(username, item[WorkerName], productname)));
            }

            return workers;
        }
        catch (Exception error)
        {
            Colors.Error();
            Console.WriteLine("Error VFI-WrkrListRdr!\n" + error.ToString());
            Console.Write(Colors.menu + "Try Again? [Y/N]: " + Colors.input);
            var option = Console.ReadLine();

            if (option == "Y")
                return WorkerListReader(username, productname);

            Environment.Exit(0);
            return null;
        }
    }

    public static void WorkerListWriter(List<WorkerAccount> workers, string? username, string? productname)
    {
        try
        {
            string? workerfolderpath = StandardFolderPath + @"\" + username + " Products" + @$"\{productname} Workers";

            string? workerlistfilepath = workerfolderpath + @$"\{username} Worker List.csv";

            using (StreamWriter w = new StreamWriter(workerlistfilepath, append: false))
            {
                w.WriteLine("Name,Daily Salary");

                foreach (WorkerAccount worker in workers)
                {
                    w.WriteLine($"{worker.WorkerName},{worker.DailySalary}");

                    if (Directory.Exists(workerfolderpath + @$"\{worker.WorkerName} Details") == false)
                    {
                        Directory.CreateDirectory(workerfolderpath + @$"\{worker.WorkerName} Details");
                    }
                }
            }
        }
        catch (Exception error)
        {
            Colors.Error();
            Console.WriteLine("Error VFI-WrkrListWrt!\n" + error.ToString());
            Console.Write(Colors.menu + "Try Again? [Y/N]: " + Colors.input);
            var option = Console.ReadLine();

            if (option == "Y")
                WorkerListWriter(workers, username, productname);

            Environment.Exit(0);
        }
    }

    public static void WorkerListChecker(string? username, string? productname)
    {
        try
        {
            string? workerfolderpath = StandardFolderPath + @"\" + username + " Products" + @$"\{productname} Workers";

            if (Directory.Exists(workerfolderpath) == false)
            {
                Directory.CreateDirectory(workerfolderpath);
            }

            string? workerlistfilepath = workerfolderpath + @$"\{username} Worker List.csv";

            if (File.Exists(workerlistfilepath) == false)
            {
                File.Create(workerlistfilepath).Close();
            }
        }
        catch (Exception error)
        {
            Colors.Error();
            Console.WriteLine("Error VFI-WrkrListChk!\n" + error.ToString());
            Console.Write(Colors.menu + "Try Again? [Y/N]: " + Colors.input);
            var option = Console.ReadLine();

            if (option == "Y")
                WorkerListChecker(username, productname);

            Environment.Exit(0);
        }
    }


    public static uint[] WorkerAssembledProductsReader(string? username, string? workername, string? productname)
    {
        try
        {
            string? workerfolderpath = StandardFolderPath + @"\" + username + " Products" + @$"\{productname} Workers" + @$"\{workername} Details";
            string? workerassembledproductspath = workerfolderpath + $@"\{workername} Assembled Products.csv";

            string?[] file = new string?[12];
            uint[] assembledproducts = {0,0,0,0,0,0,0,0,0,0,0,0};

            if (new FileInfo(workerassembledproductspath).Length == 0)
            {
                return assembledproducts;
            }

            using (StreamReader r = new StreamReader(workerassembledproductspath))
            {
                r.ReadLine();

                while (!r.EndOfStream)
                {
                    var line = r.ReadLine();
                    file = line!.Split(',');
                }

            }

            for (int i = 0; i < 12; i++)
            {
                assembledproducts[i] = uint.Parse(file[i]!);
            }

            return assembledproducts;
        }
        catch (Exception error)
        {
            Colors.Error();
            Console.WriteLine("Error VFI-WrkrAPRdr!\n" + error.ToString());
            Console.Write(Colors.menu + "Try Again? [Y/N]: " + Colors.input);
            var option = Console.ReadLine();

            if (option == "Y")
                return WorkerAssembledProductsReader(username, workername, productname);

            Environment.Exit(0);
            return null;
        }
    }

    public static void WorkerAssembledProductsWriter(uint[] assembled, string? username, string? workername, string? productname)
    {
        try
        {
            string? workerfolderpath = StandardFolderPath + @"\" + username + " Products" + @$"\{productname} Workers" + @$"\{workername} Details";
            string? workerassembledproductspath = workerfolderpath + $@"\{workername} Assembled Products.csv";

            using (StreamWriter w = new StreamWriter(workerassembledproductspath, append: false))
            {
                w.WriteLine("January,February,March,April,May,June,July,August,September,October,November,December");

                w.Write($"{assembled[0]}");

                for (int i = 1; i < 12; i++)
                    w.Write($",{assembled[i]}");
            }
        }
        catch (Exception error)
        {
            Colors.Error();
            Console.WriteLine("Error VFI-WrkrAPWrt!\n" + error.ToString());
            Console.Write(Colors.menu + "Try Again? [Y/N]: " + Colors.input);
            var option = Console.ReadLine();

            if (option == "Y")
                WorkerAssembledProductsWriter(assembled, username, workername, productname);

            Environment.Exit(0);
        }
    }

    public static void WorkerAssembledProductsChecker(string? username, string? workername, string? productname)
    {
        try
        {
            string? workerfolderpath = StandardFolderPath + @"\" + username + " Products" + @$"\{productname} Workers" + @$"\{workername} Details";
            ;
            string? workerassembledproductspath = workerfolderpath + $@"\{workername} Assembled Products.csv";

            if (File.Exists(workerassembledproductspath) == false)
            {
                File.Create(workerassembledproductspath).Close();
            }
        }
        catch (Exception error)
        {
            Colors.Error();
            Console.WriteLine("Error VFI-WrkrAPChk!\n" + error.ToString());
            Console.Write(Colors.menu + "Try Again? [Y/N]: " + Colors.input);
            var option = Console.ReadLine();

            if (option == "Y")
                WorkerAssembledProductsChecker(username, workername, productname);

            Environment.Exit(0);
        }
    }


    public static uint[] WorkerAttendanceReader(string? username, string? workername, string? productname)
    {
        try
        {
            string? workerfolderpath = StandardFolderPath + @"\" + username + " Products" + @$"\{productname} Workers" + @$"\{workername} Details";
            string? workerattendancepath = workerfolderpath + $@"\{workername} Assembled Products.csv";

            string?[] file = new string?[12];
            uint[] attendance = { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 };

            if (new FileInfo(workerattendancepath).Length == 0)
            {
                return attendance;
            }

            using (StreamReader r = new StreamReader(workerattendancepath))
            {
                r.ReadLine();

                while (!r.EndOfStream)
                {
                    var line = r.ReadLine();
                    file = line!.Split(',');
                }

            }

            for (int i = 0; i < 12; i++)
            {
                attendance[i] = uint.Parse(file[i]!);
            }

            return attendance;
        }
        catch (Exception error)
        {
            Colors.Error();
            Console.WriteLine("Error VFI-WrkrAttRdr!\n" + error.ToString());
            Console.Write(Colors.menu + "Try Again? [Y/N]: " + Colors.input);
            var option = Console.ReadLine();

            if (option == "Y")
                return WorkerAttendanceReader(username, workername, productname);

            Environment.Exit(0);
            return null;
        }
    }

    public static void WorkerAttendanceWriter(uint[] attendance, string? username, string? workername, string? productname)
    {
        try
        {
            string? workerfolderpath = StandardFolderPath + @"\" + username + " Products" + @$"\{productname} Workers" + @$"\{workername} Details";
            string? workerattendancepath = workerfolderpath + $@"\{workername} Attendance.csv";

            using (StreamWriter w = new StreamWriter(workerattendancepath, append: false))
            {
                w.WriteLine("January,February,March,April,May,June,July,August,September,October,November,December");

                w.Write($"{attendance[0]}");

                for (int i = 1; i < 12; i++)
                    w.Write($",{attendance[i]}");
            }
        }
        catch (Exception error)
        {
            Colors.Error();
            Console.WriteLine("Error VFI-WrkrAttWrt!\n" + error.ToString());
            Console.Write(Colors.menu + "Try Again? [Y/N]: " + Colors.input);
            var option = Console.ReadLine();

            if (option == "Y")
                WorkerAttendanceWriter(attendance, username, workername, productname);

            Environment.Exit(0);
        }
    }

    public static void WorkerAttendanceChecker(string? username, string? workername, string? productname)
    {
        try
        {
            string? workerfolderpath = StandardFolderPath + @"\" + username + " Products" + @$"\{productname} Workers" + @$"\{workername} Details";
            string? workerattendancepath = workerfolderpath + $@"\{workername} Attendance.csv";

            if (File.Exists(workerattendancepath) == false)
            {
                File.Create(workerattendancepath).Close();
            }
        }
        catch (Exception error)
        {
            Colors.Error();
            Console.WriteLine("Error VFI-WrkrAttChk!\n" + error.ToString());
            Console.Write(Colors.menu + "Try Again? [Y/N]: " + Colors.input);
            var option = Console.ReadLine();

            if (option == "Y")
                WorkerAttendanceChecker(username, workername, productname);

            Environment.Exit(0);
        }
    }


    public static void SupervisorProductsFolderChecker(string? username)
    {
        string? filepath = StandardFolderPath + @"\" + username + " Products";

        if (Directory.Exists(filepath) == false)
            Directory.CreateDirectory(filepath);
    }

    public static void SupervisorProductsFolderRemover(string? username)
    {
        string? filepath = StandardFolderPath + @"\" + username + " Products";

        Directory.Delete(filepath, true);
    }

    public static void ProductsWorkerFolderChecker(string? username, string? productname)
    {
        string? filepath = StandardFolderPath + @"\" + username + " Products" + @$"\{productname} Workers";

        if (Directory.Exists(filepath) == false)
            Directory.CreateDirectory(filepath);
    }

    public static void WorkerDetailsFolderChecker(string? username, string? productname, string? workername)
    {
        string? filepath = StandardFolderPath + @"\" + username + " Products" + @$"\{productname} Workers\{workername} Details";

        if (Directory.Exists(filepath) == false)
            Directory.CreateDirectory(filepath);
    }

    public static void WorkerDetailsFolderRemover(string? username, string? productname, string? workername)
    {
        string? filepath = StandardFolderPath + @"\" + username + " Products" + @$"\{productname} Workers" + @$"\{workername} Details";

        Directory.Delete(filepath, true);
    }



    public static void StandardAccountsWriter(List<StandardAccount> standards)
    {
        try
        {
            using (StreamWriter w = new StreamWriter(StandardAccountFile, append: false))
            {
                w.WriteLine("Username,Password,Date Created,Attendance");

                foreach (StandardAccount standard in standards)
                {
                    w.WriteLine($"{standard.Username},{standard.Password},{standard.DateCreated},{standard.Attendance}");
                    if (Directory.Exists(StandardFolderPath + @"\" + standard.Username + " Products") == false)
                    {
                        Directory.CreateDirectory(StandardFolderPath + @"\" + standard.Username + " Products");
                    }
                }
            }
        }
        catch (Exception error)
        {
            Colors.Error();
            Console.WriteLine("Error 004!\n" + error.ToString());
            Console.Write(Colors.menu + "Try Again? [Y/N]: " + Colors.input);
            var option = Console.ReadLine();

            if (option == "Y")
                StandardAccountsWriter(standards);

            Environment.Exit(0);
        }
    }

    public static List<StandardAccount> StandardAccountsReader()
    {
        try
        {
            List<string?[]> file = new List<string?[]> { };
            List<StandardAccount> standards = new List<StandardAccount>();

            if (new FileInfo(AdminAccountFile).Length == 0)
            {
                return standards;
            }

            using (StreamReader r = new StreamReader(StandardAccountFile))
            {
                r.ReadLine();

                while (!r.EndOfStream)
                {
                    var line = r.ReadLine();
                    file.Add(line!.Split(','));
                }

            }

            byte username = 0, password = 1, datecreated = 2, attendance = 3;

            foreach (string?[] item in file)
            {
                standards.Add(new StandardAccount(item[username], item[password], item[datecreated], item[attendance]));
            }

            return standards;
        }
        catch (Exception error)
        {
            Colors.Error();
            Console.WriteLine("Error 003!\n" + error.ToString());
            Console.Write(Colors.menu + "Try Again? [Y/N]: " + Colors.input);
            var option = Console.ReadLine();

            if (option == "Y")
                return StandardAccountsReader();

            Environment.Exit(0);
            return null;
        }
    }

    public static void AdminAccountsWriter(List<AdminAccount> admins)
    {
        try
        {
            using (StreamWriter w = new StreamWriter(AdminAccountFile, append: false))
            {
                w.WriteLine("Username,Password,Date");

                foreach (AdminAccount admin in admins)
                {
                    w.WriteLine($"{admin.Username},{admin.Password},{admin.DateCreated}");
                }
            }
        }
        catch (Exception error)
        {
            Colors.Error();
            Console.WriteLine("Error 002!\n" + error.ToString());
            Console.Write(Colors.menu + "Try Again? [Y/N]: " + Colors.input);
            var option = Console.ReadLine();

            if (option == "Y")
                AdminAccountsWriter(admins);

            Environment.Exit(0);
        }
    }

    public static List<AdminAccount> AdminAccountsReader()
    {
        try
        {
            List<string?[]> file = new List<string?[]> { };
            List<AdminAccount> admins = new List<AdminAccount>();

            if (new FileInfo(AdminAccountFile).Length == 0)
            {
                return admins;
            }

            using (StreamReader r = new StreamReader(AdminAccountFile))
            {
                r.ReadLine();

                while (!r.EndOfStream)
                {
                    var line = r.ReadLine();
                    file.Add(line!.Split(','));
                }
            }

            byte username = 0, password = 1, datecreated = 2;

            foreach (string?[] item in file)
            {
                admins.Add(new AdminAccount(item[username], item[password], item[datecreated]));
            }

            return admins;
        }
        catch (Exception error)
        {
            Colors.Error();
            Console.WriteLine("Error 001!\n" + error.ToString());
            Console.Write(Colors.menu + "Try Again? [Y/N]: " + Colors.input);
            var option = Console.ReadLine();

            if (option == "Y")
                return AdminAccountsReader();

            Environment.Exit(0);
            return null;
        }
    }
}