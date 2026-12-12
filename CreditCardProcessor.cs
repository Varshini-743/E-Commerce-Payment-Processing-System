
using System;

namespace PaymentProcessingSystem
{
    class CreditCardProcessor : PaymentProcessor
    {
        public CreditCardProcessor(decimal amount) : base(amount)
        {
        }

        public override void ProcessPayment()
        {
            Console.WriteLine("Processing Credit Card Payment...");
            Console.WriteLine("Credit Card Authorization Successful!");
        }
    }
}
