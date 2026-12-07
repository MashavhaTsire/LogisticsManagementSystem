using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogisticsManagementSystem.Models
{
    internal class MAN : Truck
    {
        public MAN(string brand, string registrationNumber, decimal fuelConsumption, decimal maximumLoadCapacity) : base(brand, registrationNumber, fuelConsumption, maximumLoadCapacity)
        {

        }

    }
}
