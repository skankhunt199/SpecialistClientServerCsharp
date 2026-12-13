using Lab_3_1.Api.Courses.Data;
using Lab_3_1.Api.Courses.Models;
using Microsoft.EntityFrameworkCore;

namespace Lab_3_1.Api.Courses.Services
{
    public class CoursesService(AppDbContext context) : BaseService<Course>(context)
    {
        public async Task<CourseDto> GetCourseByIdAsync(int id)
        {
            var course = await _context.Courses
            .Include(c => c.Students)
            .Include(c => c.Teachers)
            .FirstOrDefaultAsync(c => c.Id == id);
            return course is not null ? 
                CourseDto.From(course) : 
                throw new InvalidOperationException($"Курс с Id: {id} не найден");
        }
        private async Task<Course> GetDomainCourseByIdAsync(int id) => 
            await GetByIdAsync(id) ?? throw new InvalidOperationException($"Курс с Id: {id} не найден");
        public async Task<List<CourseDto>> GetAllCoursesAsync()
        {
            var courses = await _context.Courses
            .Include(c => c.Students)
            .Include(c => c.Teachers)
            .ToListAsync();
            return [.. courses.Select(CourseDto.From)];
        }        
        public async Task<Course> CreateCourseAsync(NewCourse course) => await CreateAsync(Course.From(course));
        public async Task<CourseDto> UpdateCourseAsync(int id, CourseDto course)
        {
            var result = await UpdateAsync(id, Course.From(course));
            return result is not null ? CourseDto.From(result) : throw new InvalidOperationException($"Курс с Id: {id} не найден");
        }
        public async Task<bool> DeleteCourseAsync(int id) => await DeleteAsync(id);
        public async Task<string> AddTeacherAsync(int courseId, TeacherDto teacher)
        {
            var course = await GetDomainCourseByIdAsync(courseId);
            course.Teachers.Add(Teacher.From(teacher));
            await _context.SaveChangesAsync();
            return $"Учитель: {teacher.Name} добавлен к курсу: {course.Title} успешно!";
        }
        public async Task<string> DeleteTeacherAsync(int courseId, TeacherDto teacher)
        {
            var course = await GetDomainCourseByIdAsync(courseId);
            course.Teachers.Remove(Teacher.From(teacher));
            await _context.SaveChangesAsync();
            return $"Учитель: {teacher.Name} удален из курса: {course.Title} успешно!";
        }
        public async Task<string> AddStudentAsync(int courseId, StudentDto student)
        {
            var course = await GetDomainCourseByIdAsync(courseId);
            course.Students.Add(Student.From(student));
            await _context.SaveChangesAsync();
            return $"Студент: {student.Name} добавлен к курсу: {course.Title} успешно!";
        }
        public async Task<string> DeleteStudentAsync(int courseId, StudentDto student)
        {
            var course = await GetDomainCourseByIdAsync(courseId);
            course.Students.Remove(Student.From(student));
            await _context.SaveChangesAsync();
            return $"Студент: {student.Name} удален из курса: {course.Title} успешно!";
        }
    }
}