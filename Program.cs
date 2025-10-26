namespace BankAccountSimulation;

public class Program
{
    static void Main(string[] args)
    {

        BankAccount.AddAccount(new BankAccount(100, 1000));
        BankAccount.AddAccount(new BankAccount(110, 100));
        BankAccount.AddAccount(new BankAccount(111, 500));

        BankAccount.PrintAllBalances();
        BankAccount.SimulateTransactions(200, 150);

        BankAccount.DeleteAccount(100);
        BankAccount.PrintAllBalances();

        BankAccount account = new BankAccount(101, 500);
        decimal remaining;
        account.WithDraw(out remaining, 100);
        decimal depositAmount = 100;
        account.Deposit(ref depositAmount);






    }
}




