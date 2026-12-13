using Lab_3_1.Api.Courses.Data;
using Lab_3_1.Api.Courses.Models;

namespace Lab_3_1.Api.Courses.Services
{
    public class TeachersService(AppDbContext context) : BaseService<Teacher>(context)
    {
        public async Task<TeacherDto> GetTeacherByIdAsync(int id)
        {
            var teacher = await GetByIdAsync(id);
            return teacher is not null ? 
                TeacherDto.From(teacher) : 
                throw new InvalidOperationException($"Учитель с ID {id} не найден");
        }
        public async Task<List<TeacherDto>> GetAllTeachersAsync() => [.. (await GetAllAsync()).Select(TeacherDto.From)];
        public async Task<TeacherDto> CreateTeacherAsync(NewTeacher teacher) => TeacherDto.From(await CreateAsync(Teacher.From(teacher)));
        public async Task<TeacherDto> UpdateTeacherAsync(int id, TeacherDto teacher)
        {
            var result = await UpdateAsync(id, Teacher.From(teacher));
            return result is not null ? TeacherDto.From(result) : throw new InvalidOperationException($"Учитель с ID {id} не найден");
        }
        public async Task<bool> DeleteTeacherAsync(int id) => await DeleteAsync(id);
    }
}