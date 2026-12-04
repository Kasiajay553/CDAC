using System;
using System.Collections.Generic;
using System.Linq;

namespace CarRentalApp
{
    public class Car
    {
        public string Make { get; set; }
        public string Model { get; set; }
        public decimal DailyPrice { get; set; }
        public bool IsAvailable { get; set; }

        public Car(string make, string model, decimal dailyPrice)
        {
            Make = make;
            Model = model;
            DailyPrice = dailyPrice;
            IsAvailable = true;
        }

        public override string ToString()
        {
            string status = IsAvailable ? "Available" : "Rented";
            return $"{Make} {Model} - ₹{DailyPrice}/day [{status}]";
        }
    }

    public class RentalAgency
    {
        private List<Car> _cars = new List<Car>();

        public void AddCar(Car car) => _cars.Add(car);

        public void DisplayInventory()
        {
            Console.WriteLine("\n--- Fleet Inventory ---");
            foreach (var car in _cars)
            {
                Console.WriteLine(car);
            }
        }

        public void RentCar(string model)
        {
            var car = _cars.FirstOrDefault(c => c.Model.Equals(model, StringComparison.OrdinalIgnoreCase));

            if (car == null)
            {
                Console.WriteLine($"Sorry, we do not carry the {model}.");
            }
            else if (!car.IsAvailable)
            {
                Console.WriteLine($"The {car.Make} {car.Model} is currently unavailable.");
            }
            else
            {
                car.IsAvailable = false;
                Console.WriteLine($"Success! You have rented the {car.Make} {car.Model} for ₹{car.DailyPrice}/day.");
            }
        }
    }

    class Program
    {
        static void Main()
        {
            RentalAgency agency = new RentalAgency();
            agency.AddCar(new Car("Maruti Suzuki", "Swift", 1500));
            agency.AddCar(new Car("Hyundai", "Creta", 2800));
            agency.AddCar(new Car("Tata", "Nexon", 2200));

            agency.DisplayInventory();

            Console.WriteLine("\nAttempting to rent 'Creta'...");
            agency.RentCar("Creta");

            Console.WriteLine("Attempting to rent 'Creta' again...");
            agency.RentCar("Creta");

            agency.DisplayInventory();
        }
    }
}
