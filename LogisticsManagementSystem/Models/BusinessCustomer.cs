using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogisticsManagementSystem.Models
{
      internal class BusinessCustomer : Customer
    {
        public string CompanyRegistrationNumber { get; private set; }
        public BusinessCustomer(int customerID, string customerName, string phone, string email, string address, string companyRegistrationNumber) : base(customerID, customerName, phone, email, address)
        {

            if (string.IsNullOrWhiteSpace(companyRegistrationNumber))
            {
                throw new ArgumentException(" Company Registration Number cannot be empty");
            }
            CompanyRegistrationNumber = companyRegistrationNumber;
        }
        public override void DisplayCustomerInfo()
        {
            base.DisplayCustomerInfo();
            Console.WriteLine($"Company Registration Number is :{CompanyRegistrationNumber}");
        }
    }
}
