using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Laboratory_Activity_11
{
    class Account
    {
        public string Username;
        public string Password;

        public Account(string username, string password)
        {
            Username = Normalize(username);
            Password = password;
        }

        private string Normalize(string username)
        {
            return username.Trim().ToLower().Replace(" ", "-");
        }

        public bool IsStrongPassword(List<string> commonWords)
        {
            if (Password.Length < 8) return false;
            if (!Password.Any(char.IsUpper)) return false;
            if (!Password.Any(char.IsLower)) return false;
            if (!Password.Any(char.IsDigit)) return false;
            foreach (var word in commonWords)
            {
                if (Password.ToLower().Contains(word)) return false;
            }
            return true;
        }
    }
    class Program
    {
        static void Main()
        {
            List<Account> accounts = new List<Account>();
            List<string> commonWords = new List<string> { "password", "123456", "qwerty" };

            Console.Write("How many accounts to create? ");
            int n = int.Parse(Console.ReadLine());

            for (int i = 0; i < n; i++)
            {
                Console.Write("\nEnter name: ");
                string name = Console.ReadLine();
                Console.Write("Enter desired username: ");
                string username = Console.ReadLine();
                Console.Write("Enter password: ");
                string password = Console.ReadLine();

                string normUser = username.Trim().ToLower().Replace(" ", "-");
                int suffix = 1;
                while (accounts.Any(a => a.Username == normUser))
                {
                    normUser = username.Trim().ToLower().Replace(" ", "-") + suffix;
                    suffix++;
                }

                Account acc = new Account(normUser, password);

                if (!acc.IsStrongPassword(commonWords))
                {
                    Console.WriteLine("Password is not strong enough. Must be 8+ chars, mix of upper/lower/digit, no common words.");
                    i--; 
                    continue;
                }

                accounts.Add(acc);
                Console.WriteLine($"Account created: Username = {acc.Username}");
            }

            Console.WriteLine("All Accounts");
            foreach (var a in accounts)
            {
                Console.WriteLine($"Username: {a.Username} | Password: {a.Password}");
            }
        }
    }
}
            