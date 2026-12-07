using LogisticsManagementSystem.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogisticsManagementSystem.Models
{
    internal class Driver : Employee
    {
        public string Licence { get; private set; }
        public string PDP { get; private set; }
        public DriverStatus Status { get; private set; }

        public Driver(int employeeNumber, string idNumber, string fullName, string phone, string residentialAddress, string licence, string pdp) : base(employeeNumber, idNumber, fullName, phone, residentialAddress)
        {
            if (string.IsNullOrWhiteSpace(licence))
            {
                throw new ArgumentException("License cannot be empty");
            }
            else if (string.IsNullOrWhiteSpace(pdp))
            {
                throw new ArgumentException("PDP cannot be empty");
            }
            Licence = licence;
            PDP = pdp;
            Status = DriverStatus.Available;

        }
        public override void DisplayEmployeeInfo()
        {
            base.DisplayEmployeeInfo();

            Console.WriteLine($"Licence: {Licence}");
            Console.WriteLine($"PDP: {PDP}");
        }
        public void AssignDriver()
        {
            if (Status == DriverStatus.Available)
            {
                Status = DriverStatus.Assigned;
            }
            else
            {
                Console.WriteLine("Driver Already Assigned");
            }

        }
        public void ReleaseDriver()
        {
            if (Status == DriverStatus.Assigned)
            {
                Status = DriverStatus.Available;
            }
            else
            {
                Console.WriteLine("Driver cannot be released because they are not assigned.");
            }
        }
        public void PutDriverOnLeave()
        {
            if (Status == DriverStatus.Available)
            {
                Status = DriverStatus.OnLeave;
            }
            else
            {
                Console.WriteLine("The Driver on Leave");
            }
        }
        public void ReturnFromLeave()
        {
            if (Status == DriverStatus.OnLeave)
            {
                Status = DriverStatus.Available;
            }
            else
            {
                Console.WriteLine("The Driver Return From Leave");
            }
        }

    }
}
