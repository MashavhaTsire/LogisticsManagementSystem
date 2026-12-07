using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogisticsManagementSystem.Models
{
    internal class Controller : Employee
    {
        
        
            public Controller(int employeeNumber, string idNumber, string fullName, string phone, string residentialAddress) : base(employeeNumber, idNumber, fullName, phone, residentialAddress)
            {

            }
        
    }
}
