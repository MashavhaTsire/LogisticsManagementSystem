using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogisticsManagementSystem.Models
{
    internal class IndividualCustomer : Customer
    {
        public string IDNumber { get; private set; }
        public IndividualCustomer(int customerID, string customerName, string phone, string email, string address, string idNumber) : base(customerID, customerName, phone, email, address)
        {
            if (string.IsNullOrWhiteSpace(idNumber))
            {
                throw new ArgumentException("Customer ID Number cannot be empty");
            }
            IDNumber = idNumber;
        }
        public override void DisplayCustomerInfo()
        {
            base.DisplayCustomerInfo();
            Console.WriteLine($"ID Number is :{IDNumber}");
        }


    }
}
