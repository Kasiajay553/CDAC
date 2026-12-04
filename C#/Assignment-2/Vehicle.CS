using System;

namespace VehicleRentalSystem
{
    // Abstract Base Class
    public abstract class Vehicle
    {
        public string LicensePlate { get; set; }
        public string Brand { get; set; }
        public double DailyRate { get; set; }

        // Parameterized Constructor
        public Vehicle(string licensePlate, string brand, double dailyRate)
        {
            LicensePlate = licensePlate;
            Brand = brand;
            DailyRate = dailyRate;
        }

        // Abstract Method (must be overridden)
        public abstract double CalculateRentalCost(int days);

        // Method to be hidden in derived class
        public void DisplayGeneralInfo()
        {
            Console.WriteLine($"[Vehicle] Brand: {Brand}, Plate: {LicensePlate}");
        }
    }

    // Partial Class - Part 1 (Properties & Constructor)
    public partial class Car : Vehicle
    {
        public int SeatingCapacity { get; set; }

        public Car(string licensePlate, string brand, double dailyRate) 
            : base(licensePlate, brand, dailyRate) { }
    }

    // Partial Class - Part 2 (Methods)
    public partial class Car
    {
        // Method Overriding
        public override double CalculateRentalCost(int days)
        {
            // Extra $15/day insurance fee for cars
            return (DailyRate * days) + (15 * days);
        }

        // Method Hiding using 'new'
        public new void DisplayGeneralInfo()
        {
            Console.WriteLine($"[Car] Brand: {Brand}, Plate: {LicensePlate}, Seats: {SeatingCapacity}");
        }
    }

    public class Bike : Vehicle
    {
        public bool HasHelmetIncluded { get; set; }

        public Bike(string licensePlate, string brand, double dailyRate) 
            : base(licensePlate, brand, dailyRate) { }

        public override double CalculateRentalCost(int days)
        {
            return DailyRate * days;
        }
    }

    class Program
    {
        static void Main()
        {
           
            Car sedan = new Car("KA-01-AB-1234", "Toyota", 50.0)
            {
                SeatingCapacity = 5
            };

            Bike sportBike = new Bike("KA-05-XY-9876", "Yamaha", 20.0)
            {
                HasHelmetIncluded = true
            };

            
            sedan.DisplayGeneralInfo(); 
            Vehicle vehicleRef = sedan;
            vehicleRef.DisplayGeneralInfo(); 
            
            Console.WriteLine($"Car Rental (3 days): ${sedan.CalculateRentalCost(3)}");
            Console.WriteLine($"Bike Rental (3 days): ${sportBike.CalculateRentalCost(3)}");
        }
    }
}

