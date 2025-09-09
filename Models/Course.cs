namespace StudentCoursesApi.Models
{
    public class Course
    {
        public int Id { get; set; }
        public string CourseName { get; set; } = string.Empty;
        public string CourseNumber { get; set; } = string.Empty;
        public string CourseClassroomLocation { get; set; } = string.Empty;
    }
}
