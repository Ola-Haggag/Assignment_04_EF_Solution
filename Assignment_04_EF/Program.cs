using Assignment_04_EF.Models;
using Microsoft.EntityFrameworkCore;

namespace Assignment_04_EF
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using AppDbContext db = new AppDbContext();

            while(true)
            {
                Console.Clear();
                ShowMenu();

                Console.Write("Enter choice: ");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        AddCustomer(db);
                        break;

                    case "2":
                        OpenAccount(db);
                        break;
                    
                    case "3":
                        UpdateAccountStatus(db);
                        break;

                    case "4":
                        RemoveAccountFromCustomer(db);
                        break;

                    case "5":
                        ListCustomers(db);
                        break;

                    case "0":
                        Console.WriteLine("Done");
                        return;
                    default:
                        Console.WriteLine("Invalid Choice!");
                        Pause();
                        break;
                }
            }

            static void ShowMenu()
            {
                Console.WriteLine("====================================");
                Console.WriteLine("    National Bank - Management");
                Console.WriteLine("====================================");
                Console.WriteLine("1) Add a new Customer");
                Console.WriteLine("2) Open a new Account for a Customer");
                Console.WriteLine("3) Update Account Status");
                Console.WriteLine("4) Remove an Account from a Customer");
                Console.WriteLine("5) List all Customers (with accounts)");
                Console.WriteLine("0) Exit");
                Console.WriteLine("------------------------------------");
            }

            static void AddCustomer(AppDbContext db)
            {
                Console.Clear();
                Console.WriteLine("----- Add new Customer ------");
                Customer c = new Customer();
                Console.WriteLine("Full Name: ");
                c.FullName = Console.ReadLine();
               
                Console.Write("National ID: ");
                c.NationalId = Console.ReadLine();
                
                Console.Write("Date Of Birth (yyyy-mm-dd): ");
                c.DateOfBirth = DateTime.Parse(Console.ReadLine());

                Console.Write("Email: ");
                c.Email = Console.ReadLine();

                Console.Write("Phone: ");
                c.PhoneNumber = Console.ReadLine();

                Console.Write("Address: ");
                c.Address = Console.ReadLine();

                Console.WriteLine("Customer Type:");
                Console.WriteLine("1) Individual");
                Console.WriteLine("2) Business");
                Console.Write("Choice: ");

                c.CustomerType = Console.ReadLine() == "1" ? "Individual" : "Business";
                db.Customers.Add(c);
                db.SaveChanges();

                Console.WriteLine("Customer created successfully ,  CustomerId = " +   c.Id);
                Pause();
            }

            static void OpenAccount(AppDbContext db)
            {
                Console.Clear();
                Console.WriteLine("----- Open New Account -----");
                
                Account a = new Account();
                Console.Write("Account Number: ");
                a.AccountNumber = Console.ReadLine();

                Console.WriteLine("Account Type:");
                Console.WriteLine("1) Savings");
                Console.WriteLine("2) Current");
                Console.WriteLine("3) Business");
                Console.Write("Choice: ");

                string type = Console.ReadLine();
                if (type == "1")
                    a.AccountType = "Savings";
                else if (type == "2")
                    a.AccountType = "Current";
                else
                    a.AccountType = "Business";
                
                Console.Write("Branch Code: ");
                a.BranchCode = Console.ReadLine();

                Console.Write("Customer Id: ");
                int customerId = int.Parse(Console.ReadLine());

                Console.WriteLine("Ownership Role:");
                Console.WriteLine("1) Primary");
                Console.WriteLine("2) CoHolder");
                Console.Write("Choice: ");

                string role =
                Console.ReadLine() == "1" ? "Primary" : "CoHolder";

                bool branchExists = db.Branches.Any(b => b.Code == a.BranchCode);
                bool customerExists = db.Customers.Any(c => c.Id == customerId);

                if (!branchExists || !customerExists)
                {
                    Console.WriteLine("Invalid Branch or Customer.");
                    Pause();
                    return;
                }

                a.OpeningDate = DateTime.Now;
                a.CurrentBalance = 0;

                db.Accounts.Add(a);

                db.AccountCustomers.Add(new AccountCustomer
                {
                    CustomerId = customerId,
                    AccountNumber = a.AccountNumber,
                    OwnershipStartDate = DateTime.Now,
                    OwnershipType = role,
                    AccountStatus = "Active"
                });

                db.SaveChanges();

                Console.WriteLine("Account created successfully.");
                Pause();
            }

            static void UpdateAccountStatus(AppDbContext db)
            {
                Console.Clear();
                Console.WriteLine("----- Update Account Status ------");

                Console.WriteLine("Account Number : ");
                string accNo = Console.ReadLine();

                Console.Write("Customer Id: ");
                int customerId = int.Parse(Console.ReadLine());

                var link = db.AccountCustomers.FirstOrDefault(n => n.AccountNumber == accNo
                && n.CustomerId == customerId);
                if(link == null)
                {
                    Console.WriteLine("Record not found");
                    Pause();
                    return;
                }
                Console.WriteLine("1) Active");
                Console.WriteLine("2) Closed");
                Console.Write("Choice: ");

                link.AccountStatus =
                Console.ReadLine() == "1" ? "Active" : "Closed";

                db.SaveChanges();

                Console.WriteLine($"Status updated to {link.AccountStatus}");
                Pause();
            }

            static void RemoveAccountFromCustomer(AppDbContext db)
            {
                Console.Clear();
                Console.WriteLine("--- Remove Account From Customer ---");

                Console.Write("Account Number: ");
                string accNo = Console.ReadLine();

                Console.Write("Customer Id: ");
                int customerId = int.Parse(Console.ReadLine());

                var link = db.AccountCustomers.FirstOrDefault(n => n.AccountNumber == accNo
                && n.CustomerId == customerId);

                if (link == null)
                {
                    Console.WriteLine("Record not found");
                    Pause();
                    return;
                }
                db.AccountCustomers.Remove(link);
                db.SaveChanges();

                Console.WriteLine("Ownership link deleted");
                bool hasOwner = db.AccountCustomers
                .Any(x => x.AccountNumber == accNo);

                if (!hasOwner)
                {
                    var account = db.Accounts.FirstOrDefault(a => a.AccountNumber == accNo);

                    if (account != null)
                    {
                        db.Accounts.Remove(account);
                        db.SaveChanges();
                    }
                    Console.WriteLine("That was the last owner, account also removed.");
                }
                Pause();
            }

            static void ListCustomers(AppDbContext db)
            {
                Console.Clear();
                Console.WriteLine("---- All Customers ----");

                var customers = db.Customers.Include(c => c.AccountCustomers)
                    .ThenInclude(ac => ac.Account).ToList();

                foreach (var c in customers)
                {
                    Console.WriteLine(c.Id + " , " + c.FullName + " , " + c.CustomerType);

                    if (c.AccountCustomers.Count == 0)
                    {
                        Console.WriteLine("No accounts");
                    }

                    else
                    {
                        foreach (var i in c.AccountCustomers)
                        {
                            Console.WriteLine(i.Account.AccountNumber + " , " + i.Account.AccountType + " , Balance: " + i.Account.CurrentBalance);
                        }
                    }
                }
                Pause();

            }
            static void Pause()
            {
                Console.WriteLine("Press any key to return to menu");
                Console.ReadKey();
            }
        }
    }
}
