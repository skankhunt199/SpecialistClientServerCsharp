namespace Lab_3_1.Api.Courses.Models
{
    public record NewCourse(string Title, int Duration, string? Description);
    public record CourseDto(int Id, string Title, int Duration, string? Description, List<TeacherDto> Teachers, List<StudentDto> Students)
    {
        public static CourseDto From(Course course) => 
            new(course.Id, course.Title, course.Duration, course.Description, [.. course.Teachers.Select(TeacherDto.From)], [.. course.Students.Select(StudentDto.From)]);
    }
    public record NewStudent(string Name, int Age);
    public record StudentDto(int Id, string Name, int Age)
    {
        public static StudentDto From(Student student) => new(student.Id, student.Name, student.Age);
    }
    public record NewTeacher(string Name);
    public record TeacherDto(int Id, string Name)
    {
        public static TeacherDto From(Teacher teacher) => new(teacher.Id, teacher.Name);
    }    
}
