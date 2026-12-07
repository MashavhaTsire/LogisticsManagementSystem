using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogisticsManagementSystem.Models
{
    internal abstract class Customer 
    {
      
            public int CustomerID { get; private set; }
            public string CustomerName { get; private set; }
            public string Phone { get; private set; }
            public string Email { get; private set; }
            public string Address { get; private set; }

            public Customer(int customerID, string customerName, string phone, string email, string address)
            {
                if (customerID <= 0)
                {
                    throw new ArgumentException("Customer ID number must be greater than zero");
                }
                else if (string.IsNullOrWhiteSpace(customerName))
                {
                    throw new ArgumentException("Customer Name cannot be empty");
                }
                else if (string.IsNullOrWhiteSpace(phone))
                {
                    throw new ArgumentException("Phone Number cannot be empty");
                }
                else if (string.IsNullOrWhiteSpace(email))
                {
                    throw new ArgumentException("Email cannot be empty");
                }
                else if (string.IsNullOrWhiteSpace(address))
                {
                    throw new ArgumentException("residential Address cannot be empty");
                }

                CustomerID = customerID;
                CustomerName = customerName;
                Phone = phone;
                Email = email;
                Address = address;


            }
            public virtual void DisplayCustomerInfo()
            {
                Console.WriteLine("Display Customer Info");
                Console.WriteLine($"Customer ID is :{CustomerID}");
                Console.WriteLine($"Customer Name is : {CustomerName}");
                Console.WriteLine($"Phone Number is : {Phone}");
                Console.WriteLine($"Email Address is : {Email}");
                Console.WriteLine($"Customer Addres is : {Address}");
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

            public void UpdateEmail(string newEmail)
            {
                if (!string.IsNullOrWhiteSpace(newEmail))
                {
                    Email = newEmail;
                }
                else
                {
                    Console.WriteLine("Email Address cannot be empty.");
                }
            }

            public void UpdateAddress(string newAddress)
            {
                if (!string.IsNullOrWhiteSpace(newAddress))
                {
                    Address = newAddress;
                }
                else
                {
                    Console.WriteLine("Address cannot be empty.");
                }
            }

        }
    }

