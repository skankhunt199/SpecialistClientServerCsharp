using Lab_3_1.Api.Courses.Data;
using Lab_3_1.Api.Courses.Models;

namespace Lab_3_1.Api.Courses.Services
{
    public class StudentsService(AppDbContext context) : BaseService<Student>(context)
    {
        public async Task<StudentDto> GetStudentByIdAsync(int id)
        {
            var student = await GetByIdAsync(id);
            return student is not null ? 
                StudentDto.From(student) : 
                throw new InvalidOperationException($"Студент с ID {id} не найден");
        }
        public async Task<List<StudentDto>> GetAllStudentsAsync() => [.. (await GetAllAsync()).Select(StudentDto.From)];
        public async Task<StudentDto> CreateStudentAsync(NewStudent student) => StudentDto.From(await CreateAsync(Student.From(student)));
        public async Task<StudentDto> UpdateStudentAsync(int id, StudentDto student)
        {
            var result = await UpdateAsync(id, Student.From(student));
            return result is not null ? StudentDto.From(result) : throw new InvalidOperationException($"Студент с ID {id} не найден");
        }
        public async Task<bool> DeleteStudentAsync(int id) => await DeleteAsync(id);
    }
}