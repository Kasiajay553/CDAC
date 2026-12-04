using System;
using System.Collections.Generic;

namespace InterfaceCollectionDemo
{
    // 1. Define the Interface
    public interface IPayable
    {
        string Description { get; }
        decimal CalculatePayment();
    }

    // 2. First class implementing the interface
    public class HourlyEmployee : IPayable
    {
        public string Name { get; set; }
        public decimal HourlyRate { get; set; }
        public int HoursWorked { get; set; }

        public string Description => $"Payroll: {Name} ({HoursWorked} hrs @ ₹{HourlyRate}/hr)";

        public decimal CalculatePayment() => HourlyRate * HoursWorked;
    }

    // 3. Second class implementing the interface
    public class VendorInvoice : IPayable
    {
        public string VendorName { get; set; }
        public decimal AmountDue { get; set; }

        public string Description => $"Invoice: {VendorName}";

        public decimal CalculatePayment() => AmountDue;
    }

    class Program
    {
        static void Main()
        {
            // 4. Store different object types in a single Interface Collection
            List<IPayable> payables = new List<IPayable>
            {
                new HourlyEmployee { Name = "Aarav", HourlyRate = 500, HoursWorked = 40 },
                new VendorInvoice { VendorName = "Cloud Hosting Services", AmountDue = 12500 },
                new HourlyEmployee { Name = "Priya", HourlyRate = 650, HoursWorked = 35 }
            };

            decimal totalPayout = 0;

            Console.WriteLine("--- Monthly Expense Report ---");
            foreach (IPayable item in payables)
            {
                decimal payment = item.CalculatePayment();
                totalPayout += payment;
                Console.WriteLine($"{item.Description} -> Payout: ₹{payment}");
            }

            Console.WriteLine($"\nTotal Payout Required: ₹{totalPayout}");
        }
    }
}
