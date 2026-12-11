namespace StudentGradeApp.Entities
{
    public class GradeDetail
    {
        public int Id { get; set; }
        public int StudentId { get; set; }
        public int SubjectId { get; set; }
        public string StudentName { get; set; }
        public string SubjectName { get; set; }
        public int Score { get; set; }
    }
}