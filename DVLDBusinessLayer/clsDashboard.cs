using DVLDDataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLDBusinessLayer
{
    public class clsDashboard
    {
        public static DataTable GetDashboardStats()
        {
            return clsDashboardDataAccess.GetDashboardStats();
        }
    }
}
