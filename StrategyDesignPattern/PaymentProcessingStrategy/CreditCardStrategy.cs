namespace PaymentProcessingStrategy;

public class CreditCardStrategy(string name, string cardNumber, string expirationDate, string cvv) : IPaymentStrategy
{
    private string _name = name;
    private string _cardNumber = cardNumber;
    private string _expirationDate = expirationDate;
    private string _cvv = cvv;

    public void Pay(decimal amount)
    {
        Console.WriteLine($"{amount} paid using Credit Card.");
    }
}
