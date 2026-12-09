
using PaymentProcessingSystem;

List<PaymentProcessor> payments = new List<PaymentProcessor>
{
    new CreditCardProcessor(1000),
    new PayPalProcessor(2000)
};

foreach (PaymentProcessor payment in payments)
{
    payment.ProcessPayment();
    payment.PrintReceipt();

    Console.WriteLine("-------------------");
}
