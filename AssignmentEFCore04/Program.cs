using System.Globalization;
using System.Net.Mail;
using Microsoft.EntityFrameworkCore;
using AssignmentEFCore04.Data;
using AssignmentEFCore04.Models;

namespace AssignmentEFCore04;

internal class Program
{
    static void Main()
    {
        using var context = new BankContext();
        context.Database.Migrate();
        SeedSampleCustomers(context);

        bool running = true;
        while (running)
        {
            Console.Clear();
            ShowMenu();
            string? choice = Console.ReadLine()?.Trim();

            try
            {
                switch (choice)
                {
                    case "1": AddCustomer(context); break;
                    case "2": OpenAccount(context); break;
                    case "3": UpdateAccountStatus(context); break;
                    case "4": RemoveAccountFromCustomer(context); break;
                    case "5": ListCustomers(context); break;
                    case "0": running = false; continue;
                    default: Error("  Invalid choice. Please enter a number from the menu."); break;
                }
            }
            catch (DbUpdateException ex)
            {
                Error($"  Database error: {ex.InnerException?.Message ?? ex.Message}");
                context.ChangeTracker.Clear();
            }
            catch (Exception ex)
            {
                Error($"  Unexpected error: {ex.Message}");
                context.ChangeTracker.Clear();
            }

            Pause();
        }

        context.Database.CloseConnection();
        Console.WriteLine("Goodbye!");
    }

    static void ShowMenu()
    {
        Console.WriteLine("========================================");
        Console.WriteLine("    National Bank - Management");
        Console.WriteLine("========================================");
        Console.WriteLine("  1) Add a new Customer");
        Console.WriteLine("  2) Open a new Account for a Customer");
        Console.WriteLine("  3) Update Account Status (Active / Closed)");
        Console.WriteLine("  4) Remove an Account from a Customer");
        Console.WriteLine("  5) List all Customers (with accounts)");
        Console.WriteLine("  0) Exit");
        Console.WriteLine("----------------------------------------");
        Console.Write("  Enter choice: ");
    }

    static void AddCustomer(BankContext context)
    {
        Console.WriteLine("--- Add New Customer ---");
        string fullName = ReadValidated("Full Name      ", s => s.Length is > 0 and <= 150, "Name is required (max 150 characters).");
        string nationalId = ReadValidated("National ID    ", s => s.Length is >= 10 and <= 14 && s.All(char.IsDigit), "National ID must be 10 to 14 digits.");
        DateTime dob = ReadDate("Date of Birth  ");
        string email = ReadValidated("Email          ", IsValidEmail, "Enter a valid email (example: name@mail.com).");
        string phone = ReadValidated("Phone          ", IsValidPhone, "Phone must be 7 to 15 digits (optional leading +).");
        string address = ReadValidated("Address        ", s => s.Length is > 0 and <= 250, "Address is required (max 250 characters).");
        int typeChoice = ReadChoice("Customer Type:", "Individual", "Business");

        if (context.Customers.Any(c => c.NationalId == nationalId))
        {
            Error("A customer with this National ID already exists.");
            return;
        }

        var customer = new Customer
        {
            FullName = fullName,
            NationalId = nationalId,
            DateOfBirth = dob,
            Email = email,
            PhoneNumber = phone,
            Address = address,
            CustomerType = typeChoice == 1 ? CustomerType.Individual : CustomerType.Business
        };
        context.Customers.Add(customer);
        context.SaveChanges();

        Console.WriteLine();
        Success($"Customer created successfully. CustomerId = {customer.Id}");
    }

    static void OpenAccount(BankContext context)
    {
        Console.WriteLine("--- Open New Account ---");
        string accountNumber = ReadValidated("Account Number ", s => s.Length is > 0 and <= 20, "Account number is required (max 20 characters).");
        int typeChoice = ReadChoice("Account Type:", "Savings", "Current", "Business");
        string branchCode = ReadValidated("Branch Code    ", s => s.Length is > 0 and <= 10, "Branch code is required (max 10 characters).").ToUpper();
        int customerId = ReadInt("Customer Id    ");
        int roleChoice = ReadChoice("Ownership Role:", "Primary", "CoHolder");
        decimal initialDeposit = ReadOptionalAmount("Initial Deposit ");

        Info($"Validating branch '{branchCode}' and customer #{customerId}...");

        var branch = context.Branches.FirstOrDefault(b => b.Code == branchCode);
        if (branch is null) { Error($"Branch '{branchCode}' does not exist."); return; }

        if (!context.Customers.Any(c => c.Id == customerId))
        { Error($"Customer #{customerId} does not exist."); return; }

        var accountType = (AccountType)(typeChoice - 1);
        var role = roleChoice == 1 ? OwnershipType.Primary : OwnershipType.CoHolder;

        var existing = context.Accounts.FirstOrDefault(a => a.AccountNumber == accountNumber);

        if (existing is null)
        {
            context.Accounts.Add(new Account
            {
                AccountNumber = accountNumber,
                AccountType = accountType,
                BranchCode = branch.Code,
                OpeningDate = DateTime.Today,
                CurrentBalance = initialDeposit
            });
            context.CustomerAccounts.Add(new CustomerAccount
            {
                CustomerId = customerId,
                AccountNumber = accountNumber,
                OwnershipType = role,
                OwnershipStartDate = DateTime.Today,
                AccountStatus = AccountStatus.Active
            });
            context.SaveChanges();
            Success($"Account '{accountNumber}' created and linked to customer {customerId} as {role} owner.");
            if (initialDeposit > 0)
                Info($"Initial deposit of {initialDeposit:N2} added to the balance.");
            return;
        }

        if (initialDeposit > 0)
            Info("Initial deposit ignored: the account already exists.");

        if (existing.BranchCode != branch.Code)
        { Error($"Account '{accountNumber}' already exists in branch '{existing.BranchCode}'."); return; }

        if (context.CustomerAccounts.Any(ca => ca.CustomerId == customerId && ca.AccountNumber == accountNumber))
        { Error($"Customer {customerId} is already linked to account '{accountNumber}'."); return; }

        if (role == OwnershipType.Primary &&
            context.CustomerAccounts.Any(ca => ca.AccountNumber == accountNumber && ca.OwnershipType == OwnershipType.Primary))
        { Error("This account already has a Primary owner. Choose CoHolder to share it."); return; }

        context.CustomerAccounts.Add(new CustomerAccount
        {
            CustomerId = customerId,
            AccountNumber = accountNumber,
            OwnershipType = role,
            OwnershipStartDate = DateTime.Today,
            AccountStatus = AccountStatus.Active
        });
        context.SaveChanges();
        Success($"Account '{accountNumber}' already existed - customer {customerId} was added as {role}.");
    }

    static void UpdateAccountStatus(BankContext context)
    {
        Console.WriteLine("--- Update Account Status ---");
        string accountNumber = ReadValidated("Account Number ", s => s.Length is > 0 and <= 20, "Account number is required.");
        int customerId = ReadInt("Customer Id    ");
        int statusChoice = ReadChoice("New Status:", "Active", "Closed");

        var link = context.CustomerAccounts.Find(customerId, accountNumber);
        if (link is null)
        { Error($"Customer {customerId} is not linked to account '{accountNumber}'."); return; }

        var newStatus = statusChoice == 1 ? AccountStatus.Active : AccountStatus.Closed;
        if (link.AccountStatus == newStatus)
        { Info($"The status is already {newStatus}. Nothing changed."); return; }

        link.AccountStatus = newStatus;
        context.SaveChanges();
        Success($"Status updated to {newStatus}.");
    }

    static void RemoveAccountFromCustomer(BankContext context)
    {
        Console.WriteLine("--- Remove Account From Customer ---");
        string accountNumber = ReadValidated("Account Number ", s => s.Length is > 0 and <= 20, "Account number is required.");
        int customerId = ReadInt("Customer Id    ");

        var link = context.CustomerAccounts.Find(customerId, accountNumber);
        if (link is null)
        { Error($"Customer {customerId} is not linked to account '{accountNumber}'."); return; }

        context.CustomerAccounts.Remove(link);

        bool hasOtherOwners = context.CustomerAccounts
            .Any(ca => ca.AccountNumber == link.AccountNumber && ca.CustomerId != customerId);

        bool accountRemoved = false, keptBecauseTransactions = false;
        if (!hasOtherOwners)
        {
            if (context.Transactions.Any(t => t.AccountNumber == link.AccountNumber))
                keptBecauseTransactions = true;
            else
            {
                var account = context.Accounts.Find(link.AccountNumber);
                if (account is not null) { context.Accounts.Remove(account); accountRemoved = true; }
            }
        }

        context.SaveChanges();

        Console.WriteLine();
        Success("  Ownership link deleted.");
        if (accountRemoved)
            Info($"      That was the last owner - account '{link.AccountNumber}' was also removed.");
        else if (keptBecauseTransactions)
            Info($"      That was the last owner, but account '{link.AccountNumber}' has transactions, so it was kept.");
    }

    static void ListCustomers(BankContext context)
    {
        Console.WriteLine("--- All Customers ---");
        Console.WriteLine();

        var customers = context.Customers
            .AsNoTracking()
            .Include(c => c.CustomerAccounts)
                .ThenInclude(ca => ca.Account)
                    .ThenInclude(a => a.Branch)
            .OrderBy(c => c.Id)
            .ToList();

        if (customers.Count == 0) { Info("  No customers yet."); return; }

        foreach (var c in customers)
        {
            Console.WriteLine($"  #{c.Id} {c.FullName} ({c.CustomerType})");

            if (c.CustomerAccounts.Count == 0)
            {
                Console.WriteLine("      (no accounts)");
                continue;
            }

            foreach (var ca in c.CustomerAccounts)
            {
                var a = ca.Account;
                Console.WriteLine($"      {a.AccountNumber,-10} {a.AccountType,-9} Balance: {a.CurrentBalance,12:N2}   " +
                                  $"{ca.OwnershipType,-8} {ca.AccountStatus,-7} @ {a.Branch.Name}");
            }
        }
    }

    static void SeedSampleCustomers(BankContext context)
    {
        if (context.Customers.Any()) return;

        var ahmed = new Customer
        {
            FullName = "Ahmed Ali",
            NationalId = "29001011234567",
            DateOfBirth = new DateTime(1990, 1, 1),
            Email = "ahmed.ali@example.com",
            PhoneNumber = "01012345678",
            Address = "10 Nile Street, Cairo",
            CustomerType = CustomerType.Individual
        };
        var nile = new Customer
        {
            FullName = "Nile Trading LLC",
            NationalId = "30011100001234",
            DateOfBirth = new DateTime(2010, 6, 1),
            Email = "info@niletrading.example",
            PhoneNumber = "0225550000",
            Address = "5 Corniche Road, Alexandria",
            CustomerType = CustomerType.Business
        };
        context.Customers.AddRange(ahmed, nile);
        context.SaveChanges();

        context.Accounts.AddRange(
            new Account { AccountNumber = "2001-CUR", AccountType = AccountType.Current, CurrentBalance = 15400m, OpeningDate = new DateTime(2024, 5, 1), BranchCode = "CAI-01" },
            new Account { AccountNumber = "3000-BUS", AccountType = AccountType.Business, CurrentBalance = 120000m, OpeningDate = new DateTime(2023, 2, 1), BranchCode = "ALX-01" });
        context.CustomerAccounts.AddRange(
            new CustomerAccount { CustomerId = ahmed.Id, AccountNumber = "2001-CUR", OwnershipType = OwnershipType.Primary, OwnershipStartDate = new DateTime(2024, 5, 1), AccountStatus = AccountStatus.Active },
            new CustomerAccount { CustomerId = nile.Id, AccountNumber = "3000-BUS", OwnershipType = OwnershipType.Primary, OwnershipStartDate = new DateTime(2023, 2, 1), AccountStatus = AccountStatus.Active });
        context.SaveChanges();
    }

    static void Print(string text, ConsoleColor color)
    {
        Console.ForegroundColor = color;
        Console.WriteLine(text);
        Console.ResetColor();
    }

    static void Success(string text) => Print(text, ConsoleColor.Green);
    static void Info(string text) => Print(text, ConsoleColor.Cyan);
    static void Error(string text) => Print(text, ConsoleColor.Red);

    static void Pause()
    {
        Console.WriteLine();
        Console.WriteLine("Press any key to return to the menu...");
        Console.ReadKey(true);
    }

    static string ReadValidated(string label, Func<string, bool> isValid, string errorMessage)
    {
        while (true)
        {
            Console.Write($"{label}: ");
            string input = (Console.ReadLine() ?? "").Trim();
            if (isValid(input)) return input;
            Error($"  {errorMessage}");
        }
    }

    static int ReadInt(string label)
    {
        while (true)
        {
            Console.Write($"{label}: ");
            if (int.TryParse(Console.ReadLine(), out int value) && value > 0) return value;
            Error("  Please enter a valid positive number.");
        }
    }

    static decimal ReadOptionalAmount(string label)
    {
        while (true)
        {
            Console.Write($"{label}: (Enter = 0) ");
            string input = (Console.ReadLine() ?? "").Trim();

            if (input == "") return 0m;

            if (decimal.TryParse(input, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal amount)
                && amount >= 0 && amount <= 1_000_000_000m)
                return Math.Round(amount, 2);

            Error("  Enter a valid amount (example: 5000 or 2500.50), or press Enter to skip.");
        }
    }

    static DateTime ReadDate(string label)
    {
        while (true)
        {
            Console.Write($"{label}: (yyyy-MM-dd) ");
            if (DateTime.TryParseExact(Console.ReadLine()?.Trim(), "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var date))
            {
                if (date.Date >= DateTime.Today) { Error("  Date of birth must be in the past."); continue; }
                if (date.Year < 1900) { Error("  Date of birth is too old."); continue; }
                return date.Date;
            }
            Error("  Invalid date. Use the format yyyy-MM-dd (example: 2000-01-25).");
        }
    }

    static int ReadChoice(string title, params string[] options)
    {
        Console.WriteLine(title);
        for (int i = 0; i < options.Length; i++)
            Console.WriteLine($"    {i + 1}) {options[i]}");

        while (true)
        {
            Console.Write("  Choice: ");
            if (int.TryParse(Console.ReadLine(), out int choice) && choice >= 1 && choice <= options.Length)
                return choice;
            Error($"  Please enter a number between 1 and {options.Length}.");
        }
    }

    static bool IsValidEmail(string email) =>
        email.Length <= 200 && email.Contains('.') &&
        MailAddress.TryCreate(email, out var parsed) && parsed.Address == email;

    static bool IsValidPhone(string phone)
    {
        string digits = phone.StartsWith('+') ? phone[1..] : phone;
        return digits.Length is >= 7 and <= 15 && digits.All(char.IsDigit);
    }
}