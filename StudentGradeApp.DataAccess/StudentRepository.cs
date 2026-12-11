using System.Collections.Generic;
using System.Data.SqlClient;
using StudentGradeApp.Entities;

namespace StudentGradeApp.DataAccess
{
    public class StudentRepository
    {
        public List<Student> GetAll()
        {
            var list = new List<Student>();
            using (var conn = DbHelper.GetConnection())
            {
                var cmd = new SqlCommand("SELECT Id, FullName FROM Students", conn);
                conn.Open();
                var dr = cmd.ExecuteReader();
                while (dr.Read())
                    list.Add(new Student { Id = (int)dr["Id"], FullName = dr["FullName"].ToString() });
            }
            return list;
        }
    }
}