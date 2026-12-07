using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace LogisticsManagementSystem.Models
{
    internal abstract class Employee
    {
        
            public int EmployeeNumber { get; private set; }
            public string IDNumber { get; private set; }
            public string FullName { get; private set; }
            public string Phone { get; private set; }
            public string ResidentialAddress { get; private set; }

            public Employee(int employeeNumber, string idNumber, string fullName, string phone, string residentialAddress)
            {
                if (employeeNumber <= 0)
                {
                    throw new ArgumentException("Employee number must be greater than zero");
                }
                else if (string.IsNullOrWhiteSpace(idNumber))
                {
                    throw new ArgumentException("ID number cannot be empty");
                }
                else if (string.IsNullOrWhiteSpace(fullName))
                {
                    throw new ArgumentException("Employee Name cannot be empty");
                }
                else if (string.IsNullOrWhiteSpace(phone))
                {
                    throw new ArgumentException("Phone number cannot be empty");
                }
                else if (string.IsNullOrWhiteSpace(residentialAddress))
                {
                    throw new ArgumentException("residential Address cannot be empty");
                }

                EmployeeNumber = employeeNumber;
                IDNumber = idNumber;
                FullName = fullName;
                Phone = phone;
                ResidentialAddress = residentialAddress;
            }
            public virtual void DisplayEmployeeInfo()
            {
                Console.WriteLine("Display Employee Info");
                Console.WriteLine($"Employee Number is : {EmployeeNumber}");
                Console.WriteLine($"Employee ID Number is : {IDNumber}");
                Console.WriteLine($"Employee FullName is : {FullName}");
                Console.WriteLine($"Employee Phone Number is : {Phone}");
                Console.WriteLine($"Employee Residential Address is : {ResidentialAddress}");
            }
            public void UpdatePhone(string newPhone)
            {
                if (!string.IsNullOrWhiteSpace(newPhone))
                {
                    Phone = newPhone;
                }
                else
                {
                    Console.WriteLine("Phone number cannot be empty.");
                }
            }
            public void UpdateAddress(string newAddress)
            {
                if (!string.IsNullOrWhiteSpace(newAddress))
                {
                    ResidentialAddress = newAddress;
                }
                else
                {
                    Console.WriteLine("Residential Address cannot be empty.");
                }
            }
        }
    }

