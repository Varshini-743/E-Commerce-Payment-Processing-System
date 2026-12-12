
using System;
using System.Collections.Generic;

namespace PaymentProcessingSystem
{
    class Program
    {
        static void Main(string[] args)
        {
            List<PaymentProcessor> payments = new List<PaymentProcessor>();

            payments.Add(new CreditCardProcessor(1500));
            payments.Add(new PayPalProcessor(2500));

            foreach (PaymentProcessor payment in payments)
            {
                payment.ProcessPayment();

                payment.PrintReceipt();

                Console.WriteLine("----------------------");
            }
        }
    }
}
