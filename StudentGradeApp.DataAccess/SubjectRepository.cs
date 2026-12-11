using System.Collections.Generic;
using System.Data.SqlClient;
using StudentGradeApp.Entities;

namespace StudentGradeApp.DataAccess
{
    public class SubjectRepository
    {
        public List<Subject> GetAll()
        {
            var list = new List<Subject>();
            using (var conn = DbHelper.GetConnection())
            {
                var cmd = new SqlCommand("SELECT Id, Name FROM Subjects", conn);
                conn.Open();
                var dr = cmd.ExecuteReader();
                while (dr.Read())
                    list.Add(new Subject { Id = (int)dr["Id"], Name = dr["Name"].ToString() });
            }
            return list;
        }
    }
}