using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankS
{
    static class ConnectionStrings
    {
        public static string ConnectionString { get; set; } = "Server=5K-309-06\\SQLEXPRESS;Database=BankSystemS;Trusted_Connection=true;TrustServerCertificate=true;";
    }
}
