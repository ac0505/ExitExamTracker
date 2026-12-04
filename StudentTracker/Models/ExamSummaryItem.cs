namespace ExitExamTracker
{
    public sealed class ExamSummaryItem
    {
        public string CourseCode { get; set; } = string.Empty;
        public int TotalStudents { get; set; }
        public int Passed { get; set; }
        public int Completion { get; set; }
        public string Term { get; set; } = string.Empty;
        public string AcademicYear { get; set; } = string.Empty;
    }
}
