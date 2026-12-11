using System.Configuration;
using System.Data.SqlClient;

namespace StudentGradeApp.DataAccess
{
    public static class DbHelper
    {
        public static SqlConnection GetConnection()
        {
            return new SqlConnection(ConfigurationManager.ConnectionStrings["GradeConn"].ConnectionString);
        }
    }
}