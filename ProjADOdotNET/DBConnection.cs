using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjADOdotNET
{
    public class DBConnection
    {
        public string ConnectionString { get; private set; } = string.Empty;
        public static string GetConnectionString()
        {
            return "INSIRA SUA CONEXÃO AQUI";
        }


    }
}
