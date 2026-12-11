using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using StudentGradeApp.Entities;

namespace StudentGradeApp.DataAccess
{
    public class GradeRepository
    {
        public void Add(Grade grade)
        {
            using (var conn = DbHelper.GetConnection())
            {
                string sql = "INSERT INTO Grades (StudentId, SubjectId, Score) VALUES (@StudentId, @SubjectId, @Score)";
                var cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@StudentId", grade.StudentId);
                cmd.Parameters.AddWithValue("@SubjectId", grade.SubjectId);
                cmd.Parameters.AddWithValue("@Score", grade.Score);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Update(Grade grade)
        {
            using (var conn = DbHelper.GetConnection())
            {
                string sql = "UPDATE Grades SET StudentId = @StudentId, SubjectId = @SubjectId, Score = @Score WHERE Id = @Id";
                var cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@StudentId", grade.StudentId);
                cmd.Parameters.AddWithValue("@SubjectId", grade.SubjectId);
                cmd.Parameters.AddWithValue("@Score", grade.Score);
                cmd.Parameters.AddWithValue("@Id", grade.Id);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Delete(int id)
        {
            using (var conn = DbHelper.GetConnection())
            {
                var cmd = new SqlCommand("DELETE FROM Grades WHERE Id = @Id", conn);
                cmd.Parameters.AddWithValue("@Id", id);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public bool Exists(int studentId, int subjectId)
        {
            using (var conn = DbHelper.GetConnection())
            {
                string sql = "SELECT COUNT(*) FROM Grades WHERE StudentId = @StudentId AND SubjectId = @SubjectId";
                var cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@StudentId", studentId);
                cmd.Parameters.AddWithValue("@SubjectId", subjectId);
                conn.Open();
                return (int)cmd.ExecuteScalar() > 0;
            }
        }

        public List<GradeDetail> GetAllWithDetails()
        {
            var list = new List<GradeDetail>();
            using (var conn = DbHelper.GetConnection())
            {
                string sql = @"SELECT g.Id, g.StudentId, g.SubjectId, s.FullName AS StudentName, sub.Name AS SubjectName, g.Score
                               FROM Grades g
                               INNER JOIN Students s ON g.StudentId = s.Id
                               INNER JOIN Subjects sub ON g.SubjectId = sub.Id";
                var cmd = new SqlCommand(sql, conn);
                conn.Open();
                var dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    list.Add(new GradeDetail
                    {
                        Id = (int)dr["Id"],
                        StudentId = (int)dr["StudentId"],
                        SubjectId = (int)dr["SubjectId"],
                        StudentName = dr["StudentName"].ToString(),
                        SubjectName = dr["SubjectName"].ToString(),
                        Score = (int)dr["Score"]
                    });
                }
            }
            return list;
        }

        public double GetAverageByStudent(int studentId)
        {
            using (var conn = DbHelper.GetConnection())
            {
                string sql = "SELECT ISNULL(AVG(Score * 1.0), 0) FROM Grades WHERE StudentId = @StudentId";
                var cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@StudentId", studentId);
                conn.Open();
                return Convert.ToDouble(cmd.ExecuteScalar());
            }
        }
    }
}