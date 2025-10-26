using BankAccountSimulation;

public class BankAccount
{
    private decimal balance;
    public int AccountNumber { get; }


    public BankAccount(int accountNumber, decimal initialBalance)
    {
        AccountNumber = accountNumber;
        balance = initialBalance;
    }

    public void Deposit(ref decimal amount)
    {
        balance += amount;
        Console.WriteLine($"Account {AccountNumber}: Deposited {amount}. Current balance: {balance}");

    }

    public void WithDraw(out decimal remainingBalance, decimal amount)
    {
        if (amount <= balance)
        {
            balance -= amount;
            Console.WriteLine($"Account {AccountNumber}: Withdrawn {amount}. Remaining balance: {balance}");

        }
        else
        {
            Console.WriteLine("Not enough balance.");
        }
        remainingBalance = balance;

    }

    public decimal GetBalance()
    {
        return balance;
    }

    public static void AddAccount(BankAccount account)
    {
        int newSize = AppDbContext.Accounts.Length + 1;
        BankAccount[] newAccounts = new BankAccount[newSize];
        for (int i = 0; i < AppDbContext.Accounts.Length; i++)
        {
            newAccounts[i] = AppDbContext.Accounts[i];
        }
        newAccounts[newSize - 1] = account;
        AppDbContext.Accounts = newAccounts;
        Console.WriteLine($"Account {account.AccountNumber} added to the system.");
    }

    public static void DeleteAccount(int accountNumber)
    {
        int size = AppDbContext.Accounts.Length;
        BankAccount[] newAccount = new BankAccount[size - 1];
        int index = default;
        bool found = default;
        for (int i = 0; i < size; i++)
        {
            if (AppDbContext.Accounts[i].AccountNumber != accountNumber)
            {
                if (index < newAccount.Length)
                {
                    newAccount[index++] = AppDbContext.Accounts[i];
                }
            }
            else
            {
                found = true;
            }
        }
        if (found)
        {
            AppDbContext.Accounts = newAccount;
            Console.WriteLine($"Account {accountNumber} deleted.");
        }
        else
        {
            Console.WriteLine($"Account {accountNumber} not found.");
        }
    }

    public static void PrintAllBalances()
    {
        for (int i = 0; i < AppDbContext.Accounts.Length; i++)
        {
            Console.WriteLine($" Account: {AppDbContext.Accounts[i].AccountNumber} , Balance: {AppDbContext.Accounts[i].GetBalance()}.");
        }

    }

    public static void SimulateTransactions(decimal depositAmount, decimal withdrawAmount)
    {

        for (int i = 0; i < AppDbContext.Accounts.Length; i++)
        {
            AppDbContext.Accounts[i].Deposit(ref depositAmount);

            AppDbContext.Accounts[i].WithDraw(out decimal remainingBalance, withdrawAmount);

        }
    }



}