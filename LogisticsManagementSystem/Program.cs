
using System;
using System.Collections.Generic;
using LogisticsManagementSystem.Models;
using LogisticsManagementSystem.Enums;

namespace LogisticsManagementSystem
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Dictionary<int, Employee> employeeDictionary = new Dictionary<int, Employee>();

            if (employeeDictionary.ContainsKey(101))
            {
                Console.WriteLine("Employee already exists");
            }
            else
            {
                employeeDictionary.Add(101, new Manager(101, "9001015800081", "Michael", "0821111111", "Polokwane"));
            }

            if (employeeDictionary.ContainsKey(102))
            {
                Console.WriteLine("Employee already exists");
            }
            else
            {
                employeeDictionary.Add(102, new Controller(102, "9205055800082", "Sarah", "0832222222", "Pretoria"));
            }

            if (employeeDictionary.ContainsKey(103))
            {
                Console.WriteLine("Employee already exists");
            }
            else
            {
                employeeDictionary.Add(103, new Driver(103, "9503035800083", "David", "0843333333", "Johannesburg", "Code C", "PDP-1001"));
            }

            if (employeeDictionary.TryGetValue(102, out Employee foundEmployee))
            {
                foundEmployee.UpdateAddress("Johannesburg");
                foundEmployee.UpdatePhone("0839999999");
                foundEmployee.DisplayEmployeeInfo();
            }
            else
            {
                Console.WriteLine("Employee not Found");
            }

            foreach (var employee in employeeDictionary)
            {
                employee.Value.DisplayEmployeeInfo();
            }

            

            Dictionary<int, Customer> customerDictionary = new Dictionary<int, Customer>();

            if (customerDictionary.TryGetValue(201, out Customer foundCustomer))
            {
                Console.WriteLine("Customer Exist");
            }
            else
            {
                customerDictionary.Add(201, new BusinessCustomer(201, "Mashavha Logistics", "0151112222", "info@mashavhalogistics.co.za", "Polokwane", "2024/123456/07"));
            }

            if (customerDictionary.TryGetValue(202, out Customer CustomerFound))
            {
                Console.WriteLine("Customer Exist");
            }
            else
            {
                customerDictionary.Add(202, new IndividualCustomer(202, "John Smith", "0821112222", "john@example.com", "Johannesburg", "9001015800081"));
            }

            if (customerDictionary.TryGetValue(201, out Customer customer1))
            {
                customer1.UpdatePhone("0157778888");
                customer1.UpdateEmail("bookings@mashavhalogistics.co.za");
                customer1.UpdateAddress("Pretoria");
            }
            else
            {
                Console.WriteLine("Customer not found");
            }

            if (customerDictionary.ContainsKey(202))
            {
                customerDictionary.Remove(202);
                Console.WriteLine("Customer removed successfully");
            }
            else
            {
                Console.WriteLine("Customer not found");
            }

            foreach (var customer in customerDictionary)
            {
                customer.Value.DisplayCustomerInfo();
            }

            Dictionary<string, Truck> truckDictionary = new Dictionary<string, Truck>();

            if (truckDictionary.ContainsKey("KLM 123 LP"))
            {
                Console.WriteLine("Truck already exist");
            }
            else
            {
                truckDictionary.Add("KLM 123 LP", new Volvo("Volvo", "KLM 123 LP", 28.5m, 34m));
            }

            if (truckDictionary.ContainsKey("ABC 456 LP"))
            {
                Console.WriteLine("Truck already exist");
            }
            else
            {
                truckDictionary.Add("ABC 456 LP", new MAN("MAN", "ABC 456 LP", 32.0m, 36m));
            }

            if (truckDictionary.ContainsKey("XYZ 789 LP"))
            {
                Console.WriteLine("Truck already exist");
            }
            else
            {
                truckDictionary.Add("XYZ 789 LP", new FAW("FAW", "XYZ 789 LP", 30.5m, 34));
            }

            if (truckDictionary.TryGetValue("ABC 456 LP", out Truck truck))
            {
                truck.DisplayTruckInfo();

                truck.AssignTruck();
                truck.DisplayTruckInfo();

                truck.ReleaseTruck();
                truck.DisplayTruckInfo();
            }
            else
            {
                Console.WriteLine("Truck not found");
            }

            if (truckDictionary.TryGetValue("XYZ 789 LP", out Truck truck1))
            {
                truck1.DisplayTruckInfo();
                truck1.SendToMaintenance();
                truck1.DisplayTruckInfo();
                truck1.CompleteMaintenance();
                truck1.DisplayTruckInfo();

                truck1.AssignTruck();
                truck1.DisplayTruckInfo();

                truck1.ReleaseTruck();
                truck1.DisplayTruckInfo();
            }

            Dictionary<string, Delivery> deliveryDictionary = new Dictionary<string, Delivery>();

            if (deliveryDictionary.ContainsKey("DEL001"))
            {
                Console.WriteLine("Delivery already exists.");
            }
            else
            {
                deliveryDictionary.Add("DEL001", new Delivery("DEL001", "Petroleum", 32m, "Secunda", "Bulawayo", 500.0m, 35m));
                Console.WriteLine("Delivery registered successfully.");
            }

            if (deliveryDictionary.ContainsKey("DEL002"))
            {
                Console.WriteLine("Delivery already exists.");
            }
            else
            {
                deliveryDictionary.Add("DEL002", new Delivery("DEL002", "Diesel", 20m, "Secunda", "Polokwane", 200m, 35m));
            }

            if (deliveryDictionary.TryGetValue("DEL001", out Delivery delivery1))
            {
                delivery1.DisplayDeliveryinfo();

                if (employeeDictionary.TryGetValue(103, out Employee employee1))
                {
                    if (employee1 is Driver driverFound)
                    {
                        delivery1.AssignDriver(driverFound);
                    }
                    else
                    {
                        Console.WriteLine("Employee is not a Driver.");
                    }
                }
                else
                {
                    Console.WriteLine("Employee does not exist.");
                }

                if (truckDictionary.TryGetValue("KLM 123 LP", out Truck truck2))
                {
                    delivery1.AssignTruck(truck2);

                    Console.WriteLine($"Fuel Used: {delivery1.CalculateFuelUsed()} Litres");
                    Console.WriteLine($"Fuel Cost: R{delivery1.CalculateFuelCost():N2}");
                    Console.WriteLine($"total Revenue: R{delivery1.CalculateTransportRevenue(35m):N2}");
                    Console.WriteLine($"total Profit: R{delivery1.CalculateRevenueAfterFuel():N2}");

                    delivery1.StartDelivery();
                    delivery1.CompleteDelivery();

               
                    if (deliveryDictionary.TryGetValue("DEL002", out Delivery delivery2))
                    {
                        if (employeeDictionary.TryGetValue(103, out Employee employee2))
                        {
                            if (employee2 is Driver driver)
                            {
                                delivery2.AssignDriver(driver);
                            }
                            else
                            {
                                Console.WriteLine("Employee is not a Driver.");
                            }
                        }
                        else
                        {
                            Console.WriteLine("Employee does not exist");
                        }

                        if (employeeDictionary.TryGetValue(103, out Employee employeeFound1))
                        {
                            if (employeeFound1 is Driver drive)
                            {
                                Console.WriteLine($"Driver Status: {drive.Status}");
                            }
                        }
                        else
                        {
                            Console.WriteLine("The Employee does not exist");
                        }

                        if (truckDictionary.TryGetValue("ABC 456 LP", out Truck truck3))
                        {
                            delivery2.AssignTruck(truck3);

                            Console.WriteLine($"Fuel Used: {delivery2.CalculateFuelUsed()} Litres");
                            Console.WriteLine($"Fuel Cost: R{delivery2.CalculateFuelCost():N2}");
                            Console.WriteLine($"total Revenue: R{delivery2.CalculateTransportRevenue(35m):N2}");
                            Console.WriteLine($"total Profit: R{delivery2.CalculateRevenueAfterFuel():N2}");

                            delivery2.CancelDelivery();

                            if (employeeDictionary.TryGetValue(103, out Employee employee3))
                            {
                                if (employee3 is Driver driver3)
                                {
                                    Console.WriteLine($"Driver Status: {driver3.Status}");
                                }
                            }

                            Console.WriteLine($"Truck Status: {truck3.Status}");
                            delivery2.DisplayDeliveryinfo();
                        }
                    }

                    delivery1.DisplayDeliveryinfo();
                    truck2.DisplayTruckInfo();
                }
            }
            else
            {
                Console.WriteLine("Delivery not found.");
            }

            if (employeeDictionary.ContainsKey(102))
            {
                employeeDictionary.Remove(102);
                Console.WriteLine("Employee removed successfully");
            }
            else
            {
                Console.WriteLine("Employee not found");
            }

            foreach (var trucks in truckDictionary)
            {
                trucks.Value.DisplayTruckInfo();
            }

            foreach (var delivery in deliveryDictionary)
            {
                delivery.Value.DisplayDeliveryinfo();
            }
        }
    }
}
