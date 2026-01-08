namespace PaymentProcessingStrategy;

public interface IPaymentStrategy
{
    void Pay(decimal amount);
}
