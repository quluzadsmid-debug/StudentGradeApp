using System;
using System.Collections.Generic;
using StudentGradeApp.DataAccess;
using StudentGradeApp.Entities;

namespace StudentGradeApp.Business
{
    public class GradeService
    {
        private readonly GradeRepository _gradeRepo = new GradeRepository();
        private readonly StudentRepository _studentRepo = new StudentRepository();
        private readonly SubjectRepository _subjectRepo = new SubjectRepository();

        public List<Student> GetAllStudents() => _studentRepo.GetAll();
        public List<Subject> GetAllSubjects() => _subjectRepo.GetAll();
        public List<GradeDetail> GetAllGradesWithDetails() => _gradeRepo.GetAllWithDetails();
        public double GetStudentAverage(int studentId) => _gradeRepo.GetAverageByStudent(studentId);

        public void AddGrade(Grade grade)
        {
            if (grade.Score < 0 || grade.Score > 100)
                throw new Exception("Qiymət 0–100 aralığında olmalıdır!");

            if (_gradeRepo.Exists(grade.StudentId, grade.SubjectId))
                throw new Exception("Bu tələbə və fənn üçün artıq qiymət yazılıb! Yeniləmə düyməsindən istifadə edin.");

            _gradeRepo.Add(grade);
        }

        public void UpdateGrade(Grade grade)
        {
            if (grade.Score < 0 || grade.Score > 100)
                throw new Exception("Qiymət 0–100 aralığında olmalıdır!");

            _gradeRepo.Update(grade);
        }

        public void DeleteGrade(int id) => _gradeRepo.Delete(id);
    }
}