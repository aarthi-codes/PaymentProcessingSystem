
namespace PaymentProcessingSystem
{
    public class PayPalProcessor : PaymentProcessor
    {
        public PayPalProcessor(decimal amount) : base(amount)
        {
        }

        public override void ProcessPayment()
        {
            Console.WriteLine("PayPal Login Verified!");
        }
    }
}
