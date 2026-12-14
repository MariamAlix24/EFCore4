using EFCore4.Enums;
using Microsoft.EntityFrameworkCore;
using System.Globalization;
namespace EFCore4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            BankDbContext context = new BankDbContext();

            while (true)
            {
                Console.Clear();
                Console.WriteLine("National Bank Management");
                Console.WriteLine("1) Add a new Customer");
                Console.WriteLine("2) Open a new Account for a Customer");
                Console.WriteLine("3) Update Account Status (Active / Closed)");
                Console.WriteLine("4) Remove an Account from a Customer");
                Console.WriteLine("5) List all Customers (with accounts)");
                Console.WriteLine("0) Exit");
                Console.Write("Enter choice: ");
                string input = Console.ReadLine();
                int choice;
                bool ok = int.TryParse(input, out choice);
                if (!ok)
                {
                    Console.WriteLine("Please enter a number.");
                    Console.WriteLine("Press any key to return to the menu...");
                    Console.ReadKey();
                    continue;
                }
                if (choice == 0)
                {
                    break;
                }
                else if (choice == 1)
                {
                    AddCustomer(context);
                }
                else if (choice == 2)
                {
                    OpenAccount(context);
                }
                else if (choice == 3)
                {
                    UpdateStatus(context);
                }
                else if (choice == 4)
                {
                    RemoveAccount(context);
                }
                else if (choice == 5)
                {
                    ListCustomers(context);
                }
                else
                {
                    Console.WriteLine("Wrong choice.");
                }
                Console.WriteLine("Press any key to return to the menu...");
                Console.ReadKey();
            }
            context.Dispose();
        }
        static void AddCustomer(BankDbContext context)
        {
            Console.Write("Full Name: ");
            string name = Console.ReadLine();
            Console.Write("National ID: ");
            string nationalId = Console.ReadLine();
            Console.Write("Date of Birth (yyyy-MM-dd): ");
            DateTime dob;
            DateTime.TryParseExact(Console.ReadLine(), "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out dob);
            Console.Write("Email: ");
            string email = Console.ReadLine();
            Console.Write("Phone: ");
            string phone = Console.ReadLine();
            Console.Write("Address: ");
            string address = Console.ReadLine();

            Console.WriteLine("1) Individual  2) Business");
            Console.Write("Choice: ");
            string typeChoice = Console.ReadLine();
            CustomerType type = CustomerType.Individual;
            if (typeChoice == "2")
            {
                type = CustomerType.Business;
            }
            Customer customer = new Customer();
            customer.FullName = name;
            customer.NationalId = nationalId;
            customer.DateOfBirth = dob;
            customer.Email = email;
            customer.PhoneNumber = phone;
            customer.Address = address;
            customer.CustomerType = type;
            context.Customers.Add(customer);
            context.SaveChanges();
            Console.WriteLine("Customer added. Id = " + customer.Id);
        }
        static void OpenAccount(BankDbContext context)
        {
            Console.Write("Account Number: ");
            string accNum = Console.ReadLine();
            Console.WriteLine("1) Savings  2) Current  3) Business");
            Console.Write("Choice: ");
            string accTypeChoice = Console.ReadLine();
            AccountType accType = AccountType.Savings;
            if (accTypeChoice == "2") accType = AccountType.Current;
            if (accTypeChoice == "3") accType = AccountType.Business;
            Console.Write("Branch Code: ");
            string branchCode = Console.ReadLine();
            Console.Write("Customer Id: ");
            int customerId;
            int.TryParse(Console.ReadLine(), out customerId);
            Console.WriteLine("1) Primary  2) CoHolder");
            Console.Write("Choice: ");
            OwnershipType role = OwnershipType.Primary;
            if (Console.ReadLine() == "2") role = OwnershipType.CoHolder;
            Branch branch = context.Branches.FirstOrDefault(b => b.Code == branchCode);
            Customer customer = context.Customers.FirstOrDefault(c => c.Id == customerId);
            if (branch == null || customer == null)
            {
                Console.WriteLine("Branch or Customer not found.");
                return;
            }
            Account acc = context.Accounts.FirstOrDefault(a => a.AccountNumber == accNum);
            if (acc == null)
            {
                acc = new Account();
                acc.AccountNumber = accNum;
                acc.CurrentBalance = 0;
                acc.AccountType = accType;
                acc.OpeningDate = DateTime.Now;
                acc.BranchCode = branchCode;
                context.Accounts.Add(acc);
            }
            CustomerAccount ca = new CustomerAccount();
            ca.CustomerId = customerId;
            ca.AccountNumber = accNum;
            ca.OwnershipType = role;
            ca.OwnershipStartDate = DateTime.Now;
            ca.AccountStatus = AccountStatus.Active;
            context.CustomerAccounts.Add(ca);
            context.SaveChanges();

            Console.WriteLine("Account created and linked.");
        }
        static void UpdateStatus(BankDbContext context)
        {
            Console.Write("Account Number: ");
            string accNum = Console.ReadLine();
            Console.Write("Customer Id: ");
            int customerId;
            int.TryParse(Console.ReadLine(), out customerId);
            Console.WriteLine("1) Active  2) Closed");
            Console.Write("Choice: ");
            AccountStatus status = AccountStatus.Active;
            if (Console.ReadLine() == "2") status = AccountStatus.Closed;

            CustomerAccount ca = context.CustomerAccounts
                .FirstOrDefault(x => x.CustomerId == customerId && x.AccountNumber == accNum);
            if (ca == null)
            {
                Console.WriteLine("Not found.");
                return;
            }
            ca.AccountStatus = status;
            context.SaveChanges();
            Console.WriteLine("Status updated.");
        }
        static void RemoveAccount(BankDbContext context)
        {
            Console.Write("Account Number: ");
            string accNum = Console.ReadLine();
            Console.Write("Customer Id: ");
            int customerId;
            int.TryParse(Console.ReadLine(), out customerId);
            CustomerAccount ca = context.CustomerAccounts
                .FirstOrDefault(x => x.CustomerId == customerId && x.AccountNumber == accNum);

            if (ca == null)
            {
                Console.WriteLine("Not found.");
                return;
            }
            context.CustomerAccounts.Remove(ca);
            context.SaveChanges();
            Console.WriteLine("Link removed.");
            bool stillHasOwners = context.CustomerAccounts.Any(x => x.AccountNumber == accNum);
            if (!stillHasOwners)
            {
                Account acc = context.Accounts.FirstOrDefault(a => a.AccountNumber == accNum);
                if (acc != null)
                {
                    context.Accounts.Remove(acc);
                    context.SaveChanges();
                    Console.WriteLine("Last owner removed, so account was deleted too.");
                }
            }
        }
        static void ListCustomers(BankDbContext context)
        {
            List<Customer> customers = context.Customers
                .Include(c => c.CustomerAccounts)
                .ThenInclude(ca => ca.Account)
                .ToList();
            foreach (Customer c in customers)
            {
                Console.WriteLine("#" + c.Id + " " + c.FullName + " (" + c.CustomerType + ")");

                if (c.CustomerAccounts.Count == 0)
                {
                    Console.WriteLine("(no accounts)");
                }
                else
                {
                    foreach (CustomerAccount ca in c.CustomerAccounts)
                    {
                        Console.WriteLine(ca.Account.AccountNumber + " - " + ca.Account.AccountType +
                            " - Balance: " + ca.Account.CurrentBalance + " - " + ca.OwnershipType + " - " + ca.AccountStatus);
                    }
                }
            }
        }
    }
}