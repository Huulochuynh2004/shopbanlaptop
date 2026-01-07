using System.Data.SqlClient;

namespace LaptopShop.Data
{
    public static class Database
    {
        private static string connStr =
            @"Server=LAPTOP-1VO28O2D\SQLEXPRESS;
              Database=LaptopShopDB;
              Trusted_Connection=True;";

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(connStr);
        }
    }
}
