using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogisticsManagementSystem.Enums
{
    internal enum DeliveryStatus
    {
        Pending,
        Assigned,
        InTransit,
        Delayed,
        Completed,
        Cancelled
    }
}
