using LogisticsManagementSystem.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogisticsManagementSystem.Models
{
    internal class Delivery
    {
        public string DeliveryID { get; private set; }
        public DateTime DateCreated { get; private set; }
        public string CargoDescription { get; private set; }
        public decimal CargoWeight { get; private set; }
        public string CollectionLocation { get; private set; }
        public string Destination { get; private set; }
        public DeliveryStatus Status { get; private set; }
        public Driver AssignedDriver { get; private set; }
        public Truck AssignedTruck { get; private set; }
        public decimal DistanceKm { get; private set; }
        public decimal FuelPrice { get; private set; }


        public Delivery(string deliveryID, string cargoDescription, decimal cargoWeight, string collectionLocation, string destination, decimal distanceKm, decimal fuelPrice)
        {
            if (string.IsNullOrWhiteSpace(deliveryID))
            {
                throw new ArgumentException("Delivery ID cannot be empty.");
            }
            else if (string.IsNullOrWhiteSpace(cargoDescription))
            {
                throw new ArgumentException("Cargo Description cannot be empty.");
            }
            else if (cargoWeight <= 0)
            {
                throw new ArgumentException("Cargo weight must be greater than zero.");
            }
            else if (string.IsNullOrWhiteSpace(collectionLocation))
            {
                throw new ArgumentException("Collection Location cannot be empty.");
            }
            else if (string.IsNullOrWhiteSpace(destination))
            {
                throw new ArgumentException("Destination cannot be empty.");
            }
            else if (distanceKm <= 0)
            {
                throw new ArgumentException("Distance must be greater than zero.");
            }
            else if (fuelPrice <= 0)
            {
                throw new ArgumentException("Fuel price must be greater than zero");
            }


            DeliveryID = deliveryID;
            DateCreated = DateTime.Now;
            CargoDescription = cargoDescription;
            CargoWeight = cargoWeight;
            CollectionLocation = collectionLocation;
            Destination = destination;
            Status = DeliveryStatus.Pending;
            AssignedDriver = null;
            AssignedTruck = null;
            DistanceKm = distanceKm;
            FuelPrice = fuelPrice;


        }
        public void DisplayDeliveryinfo()
        {
            Console.WriteLine("Display Delivery Infomation");
            Console.WriteLine($"Deliver ID is {DeliveryID}");
            Console.WriteLine($"Date Created is : {DateCreated}");
            Console.WriteLine($"Cargo Description is : {CargoDescription}");
            Console.WriteLine($"Cargo Weight is : {CargoWeight}");
            Console.WriteLine($"Collection Location is : {CollectionLocation}");
            Console.WriteLine($"Destination is : {Destination}");
            Console.WriteLine($"Delivery Distance in Km is : {DistanceKm}");
            Console.WriteLine($"Delivery Status is : {Status}");
            if (AssignedDriver != null)
            {
                Console.WriteLine($"Assigned Driver : {AssignedDriver.FullName}");
            }
            else
            {
                Console.WriteLine($"No driver assigned.");
            }

            if (AssignedTruck != null)
            {
                Console.WriteLine($"Assigned Truck : {AssignedTruck.Brand}");
                Console.WriteLine($"Registration Number : {AssignedTruck.RegistrationNumber}");
            }
            else
            {
                Console.WriteLine("No Truck assigned.");
            }
        }
        public void StartDelivery()
        {
            if (Status == DeliveryStatus.Assigned)
            {
                Status = DeliveryStatus.InTransit;

            }
            else
            {
                Console.WriteLine("Delivery must be assigned first");
            }
        }
        public void DelayDelivery()
        {
            if (Status == DeliveryStatus.InTransit)
            {
                Status = DeliveryStatus.Delayed;
            }
            else
            {
                Console.WriteLine("Only deliveries in transit can be delayed.");
            }
        }
        public void CompleteDelivery()
        {
            if (Status == DeliveryStatus.InTransit || Status == DeliveryStatus.Delayed)
            {
                Status = DeliveryStatus.Completed;
                AssignedTruck.ReleaseTruck();
                AssignedDriver.ReleaseDriver();

            }
            else
            {
                Console.WriteLine("Only active deliveries can be completed.");
            }
        }
        public void CancelDelivery()
        {
            if (Status == DeliveryStatus.Pending || Status == DeliveryStatus.Assigned)
            {
                Status = DeliveryStatus.Cancelled;
                if (AssignedDriver != null)
                {
                    AssignedDriver.ReleaseDriver();
                }
                if (AssignedTruck != null)
                {
                    AssignedTruck.ReleaseTruck();
                }

            }
            else
            {
                Console.WriteLine("This delivery cannot be cancelled.");
            }
        }
        public void AssignDriver(Driver driver)
        {
            if (Status == DeliveryStatus.Pending && driver.Status == DriverStatus.Available)
            {
                AssignedDriver = driver;
                driver.AssignDriver();
                CheckAssignment();


            }
            else
            {
                Console.WriteLine("Cannot assign driver. Check delivery status and driver availability.");
            }

        }
        public void AssignTruck(Truck truck)
        {
            if (Status == DeliveryStatus.Pending && truck.Status == TruckStatus.Available && truck.MaximumLoadCapacity >= CargoWeight)
            {
                AssignedTruck = truck;
                truck.AssignTruck();
                CheckAssignment();


            }
            else
            {
                Console.WriteLine("Cannot assign truck. Check delivery status,truck availability and load capacity.");
            }

        }
        private void CheckAssignment()
        {
            if (AssignedDriver != null && AssignedTruck != null)
            {
                Status = DeliveryStatus.Assigned;
            }
        }
        public decimal CalculateFuelUsed()
        {
            if (AssignedTruck != null)
            {
                decimal fuelUsed = (DistanceKm * AssignedTruck.FuelConsumption) / 100;

                return fuelUsed;
            }
            else
            {
                throw new InvalidOperationException("truck must be assigned before calculating fuel.");
            }
        }
        public decimal CalculateFuelCost()
        {
            if (AssignedTruck != null)
            {
                decimal fuelCost = CalculateFuelUsed() * FuelPrice;
                return fuelCost;
            }
            else
            {
                throw new InvalidOperationException("truck must be assigned before calculating fuel.");
            }
        }
        public decimal CalculateTransportRevenue(decimal rate)
        {

            decimal totalRevenue = DistanceKm * rate;
            return totalRevenue;
        }
        public decimal CalculateRevenueAfterFuel()
        {
            decimal fuelProfit = CalculateTransportRevenue(35m) - CalculateFuelCost();
            return fuelProfit;
        }

    }
}
