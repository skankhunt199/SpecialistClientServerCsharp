namespace Lab_3_1.Api.Courses.Models
{
    public class Course
    {
        public int Id { get; set; }
        public required string Title { get; set; }
        public required int Duration { get; set; }
        public string? Description { get; set; }

        public virtual List<Teacher> Teachers { get; set; } = [];
        public virtual List<Student> Students { get; set; } = [];

        public static Course From(NewCourse newCourse)
        {
            return new Course
            {
                Title = newCourse.Title,
                Duration = newCourse.Duration,
                Description = newCourse.Description
            };
        }
        public static Course From(CourseDto courseDto)
        {
            return new Course
            {
                Id = courseDto.Id,
                Title = courseDto.Title,
                Duration = courseDto.Duration,
                Description = courseDto.Description
            };
        }
    }

    public class Student
    {
        public int Id { get; set; }
        public required string Name { get; set; }
        public required int Age { get; set; }

        public virtual List<Course> Courses { get; set; } = [];

        public static Student From(NewStudent newStudent)
        {
            return new Student
            {
                Name = newStudent.Name,
                Age = newStudent.Age
            };
        }
        public static Student From(StudentDto studentDto)
        {
            return new Student
            {
                Id = studentDto.Id,
                Name = studentDto.Name,
                Age = studentDto.Age
            };
        }
    }

    public class Teacher
    {
        public int Id { get; set; }
        public required string Name { get; set; }

        public virtual List<Course> Courses { get; set; } = [];

        public static Teacher From(NewTeacher newTeacher)
        {
            return new Teacher
            {
                Name = newTeacher.Name
            };
        }

        public static Teacher From(TeacherDto teacherDto)
        {
            return new Teacher
            {
                Id = teacherDto.Id,
                Name = teacherDto.Name
            };
        }
    }
}
