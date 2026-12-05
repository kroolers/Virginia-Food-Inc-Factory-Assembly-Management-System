using System;
using System.Collections.Generic;
using System.Text;

namespace Virginia_Food_Inc_Management_System_Application;

internal class Authentication
{
    internal static int[] LogIn(ref List<AdminAccount> admin, ref List<StandardAccount> standard)
    {
        try
        {
            string? username = UserName();
            int AdminUsernameIndex = admin.FindIndex(x => x.Username == username);
            int StandardUsernameIndex = standard.FindIndex(x => x.Username == username);
            byte AdminAccount = 1, StandardAccount = 2;
            string? password = "";

            if (username!.ToLower() == "exit")
            {
                return [3, 0];
            }
            else if (AdminUsernameIndex != -1)
            {
                password = PassWord(admin[AdminUsernameIndex].Username, admin[AdminUsernameIndex].Password);

                if (password.ToLower() == "exit")
                    return [3, 0];

                return [AdminAccount, AdminUsernameIndex];
            }
            else if (StandardUsernameIndex != -1)
            {
                password = PassWord(standard[StandardUsernameIndex].Username, standard[StandardUsernameIndex].Password);

                if (password.ToLower() == "exit")
                    return [3, 0];

                standard[StandardUsernameIndex].Attendance = DateTime.Now.ToString("MM.dd.yyyy HH:mm:ss.fff");

                FileHandling.StandardAccountsWriter(standard);

                return [StandardAccount, StandardUsernameIndex];
            }
            else
            {
                throw new Exception();
            }
        }
        catch (Exception)
        {
            Colors.Error();
            Console.Write("Username does not exist. Press 'Enter' to try again. ");
            Console.ReadLine();
            return LogIn(ref admin, ref standard);
        }
    }
    internal static string? UserName()
    {
        try
        {
            Console.Clear();
            Colors.ClearTerminal();
            LogInHeader();
            Console.Write(Colors.menu + "Username: " + Colors.input);
            string? username = Console.ReadLine();

            return username;
        }
        catch (Exception)
        {
            Colors.Error();
            Console.Write("Invalid Input. Press Enter to try again. ");
            Console.ReadLine();
            return UserName();
        }
    }
    internal static string PassWord(string? username, string? originalpassword)
    {
        try
        {
            Console.Clear();
            Colors.ClearTerminal();
            LogInHeader();
            Console.Write(Colors.menu + $"Username: {Colors.input}{username}\n" + Colors.input);
            Console.Write(Colors.menu + "Password: " + Colors.input);
            string password = PasswordHide();

            if (password.ToLower() == "exit")
            {
                return password;
            }
            else if (password != originalpassword)
            {
                Colors.Error();
                Console.Write("Wrong Password. Press Enter to try again. ");
                Console.ReadLine();
                return PassWord(username, originalpassword);
            }

            return password;
        }
        catch (Exception)
        {
            Colors.Error();
            Console.Write("Invalid Input. Press Enter to try again. ");
            Console.ReadLine();
            return PassWord(username, originalpassword);
        }
    }
    internal static void LogInHeader()
    {
        Virginia.Menu();

        Colors.Menu();
        Console.WriteLine($"╒════════════════════════════════╕\r\n" +
                          $"│{Colors.input} Account Log In                 {Colors.menu}│\r\n" +
                          $"╞════════════════════════════════╡\r\n" +
                          $"│{Colors.input} Input 'Exit' to return to menu {Colors.menu}│\r\n" +
                          $"╘════════════════════════════════╛");
    }

    internal static string PasswordHide()
    {
        try
        {
            var input = new StringBuilder();

            while (true)
            {
                ConsoleKeyInfo key = Console.ReadKey(intercept: true);

                if (key.Key == ConsoleKey.Enter)
                {
                    Console.WriteLine();
                    return input.ToString();
                }
                else if (key.Key == ConsoleKey.Backspace)
                {
                    if (input.Length > 0)
                    {
                        input.Length--;
                        Console.Write("\b \b");
                    }
                }
                else if (!char.IsControl(key.KeyChar))
                {
                    input.Append(key.KeyChar);
                    Console.Write('*');
                }
            }
        }
        catch (Exception error)
        {
            Colors.Error();
            Console.WriteLine("Error!\n" + error.ToString());
            Console.Write(Colors.menu + "Try Again? [Y/N]: " + Colors.input);
            var option = Console.ReadLine();

            if (option == "Y")
                return PasswordHide();
            else
                Environment.Exit(0);
            return null;
        }
    }
}
