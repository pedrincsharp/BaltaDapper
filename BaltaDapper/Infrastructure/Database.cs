using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Text;

namespace BaltaDapper.Infrastructure;
public static class Database
{
    private const string CONNECTION_STRING = "Server=localhost,1433;Database=Blog;User Id=sa;Password=1q2w3e4r@#$;TrustServerCertificate=True;";
    public static SqlConnection GetConnection()
    {
        return new SqlConnection(CONNECTION_STRING);
    }
}
