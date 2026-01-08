namespace PaymentProcessingStrategy;

public class BankTransferStrategy(string bankName, string accountNumber) : IPaymentStrategy
{
    private string _bankName = bankName;
    private string _accountNumber = accountNumber;

    public void Pay(decimal amount)
    {
        Console.WriteLine($"{amount} paid using Bank Transfer.");
    }
}
