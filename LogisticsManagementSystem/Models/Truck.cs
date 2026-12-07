using LogisticsManagementSystem.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace LogisticsManagementSystem.Models
{
    internal abstract class Truck
    {


        public string Brand { get; private set; }
        public string RegistrationNumber { get; private set; }
        public decimal FuelConsumption { get; private set; }
        public decimal MaximumLoadCapacity { get; private set; }
        public TruckStatus Status { get; private set; }

        public Truck(string brand, string registrationNumber, decimal fuelConsumption, decimal maximumLoadCapacity)
        {
            if (string.IsNullOrWhiteSpace(brand))
            {
                throw new ArgumentException("brand number cannot be empty.");
            }

            else if (string.IsNullOrWhiteSpace(registrationNumber))
            {
                throw new ArgumentException("Registration number cannot be empty.");
            }
            else if (fuelConsumption <= 0)
            {
                throw new ArgumentException("Fuel consumption must be greater than zero.");
            }
            else if (maximumLoadCapacity <= 0)
            {
                throw new ArgumentException("Load Capacity  must be greater than zero.");
            }


            Brand = brand;
            RegistrationNumber = registrationNumber;
            FuelConsumption = fuelConsumption;
            MaximumLoadCapacity = maximumLoadCapacity;
            Status = TruckStatus.Available;
        }
        public void DisplayTruckInfo()
        {
            Console.WriteLine("Display Truck Info");
            Console.WriteLine($"Truck Brand is: {Brand}");
            Console.WriteLine($"Registration Number is :{RegistrationNumber}");
            Console.WriteLine($"Fuel Consumption is :{FuelConsumption}");
            Console.WriteLine($"Maximum Load Capacity is :{MaximumLoadCapacity}");
            Console.WriteLine($"Status is :{Status}");
        }

        public virtual void AssignTruck()
        {
            if (Status == TruckStatus.Available)
            {
                Status = TruckStatus.Assigned;
                Console.WriteLine("Truck assigned successfully");
            }
            else
            {
                Console.WriteLine("Truck cannot be assigned");
            }
        }
        public virtual void ReleaseTruck()
        {
            if (Status == TruckStatus.Assigned)
            {
                Status = TruckStatus.Available;

                Console.WriteLine("Truck released and is now available.");

            }
            else
            {
                Console.WriteLine("Truck has no active delivery.");
            }
        }
        public virtual void SendToMaintenance()
        {
            if (Status == TruckStatus.Available)
            {
                Status = TruckStatus.UnderMaintenance;
                Console.WriteLine("Truck has been sent for maintenance.");
            }
            else
            {
                Console.WriteLine("Truck cannot be sent for maintenance because it is not available.");
            }
        }
        public virtual void CompleteMaintenance()
        {
            if (Status == TruckStatus.UnderMaintenance)
            {
                Status = TruckStatus.Available;
                Console.WriteLine("The Truck Complete Maintenance");
            }
            else
            {
                Console.WriteLine("Truck is not under maintenance.");
            }
        }

    }
}
