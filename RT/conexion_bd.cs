using System.Data;
using Microsoft.Data.SqlClient;

namespace RT
{
    public class conexion_bd
    {
        private readonly string cadenaconexion =
            "server=localhost; database=rt; integrated security=true; TrustServerCertificate=true";

    }
}