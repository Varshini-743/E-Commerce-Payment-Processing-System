
using System;

namespace PaymentProcessingSystem
{
    class PayPalProcessor : PaymentProcessor
    {
        public PayPalProcessor(decimal amount) : base(amount)
        {
        }

        public override void ProcessPayment()
        {
            Console.WriteLine("Processing PayPal Payment...");
            Console.WriteLine("Checking PayPal Login...");
            Console.WriteLine("PayPal Login Verified!");
        }
    }
}
