using Lab_3_1.Api.Courses.Models;
using Lab_3_1.Api.Courses.Services;
using Microsoft.AspNetCore.Mvc;

namespace Lab_3_1.Api.Courses.Controllers.v1
{
    [ApiController]
    [Route("api/v1/Students")]
    public class StudentsController(StudentsService studentService) : ControllerBase
    {
        private readonly StudentsService _studentService = studentService;

        /// <summary>
        /// Получить студента по Ид
        /// </summary>
        /// <param name="id">Ид студента</param>
        /// <returns>Студент</returns>
        /// <response code="200">Успешное выполнение</response>
        /// <response code="404">Студент по ид не найден</response>
        /// <response code="400">Ошибка при получении студента</response>
        [HttpGet("StudentById")]
        [ProducesResponseType<StudentDto>(200)]
        [ProducesResponseType<string>(404)]
        [ProducesResponseType<string>(400)]
        [Tags("Students")]
        public async Task<IActionResult> StudentByIdAsync(int id)
        {
            try
            {
                var student = await _studentService.GetStudentByIdAsync(id);
                return Ok(student);
            }
            catch (InvalidOperationException ex)
            {
                return NotFound(ex.Message);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// Получить список всех студентов
        /// </summary>
        /// <returns>Список студентов</returns>
        /// <response code="200">Успешное выполнение</response>
        /// <response code="404">Студенты не найдены</response>
        /// <response code="400">Ошибка при получении списка студентов</response>
        [HttpGet("ListStudents")]
        [ProducesResponseType<List<StudentDto>>(200)]
        [ProducesResponseType<string>(404)]
        [ProducesResponseType<string>(400)]
        [Tags("Students")]
        public async Task<IActionResult> ListStudentsAsync()
        {
            try
            {
                var students = await _studentService.GetAllStudentsAsync();
                if (students.Count == 0)
                    return NotFound("Студенты не найдены");

                return Ok(students);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// Создать нового студента
        /// </summary>
        /// <param name="newStudent">Данные студента</param>
        /// <returns>Созданный студент</returns>
        /// <response code="200">Успешное выполнение</response>
        /// <response code="400">Ошибка при создании студента</response>
        [HttpPost("CreateStudent")]
        [ProducesResponseType<StudentDto>(200)]
        [ProducesResponseType<string>(400)]
        [Tags("Students")]
        public async Task<IActionResult> CreateStudentAsync([FromBody] NewStudent newStudent)
        {
            try
            {
                var created = await _studentService.CreateStudentAsync(newStudent);
                return Ok(created);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// Обновить данные студента
        /// </summary>
        /// <param name="id">Ид студента</param>
        /// <param name="student">Новые данные студента</param>
        /// <returns>Обновлённый студент</returns>
        /// <response code="200">Успешное выполнение</response>
        /// <response code="404">Студент по ид не найден</response>
        /// <response code="400">Ошибка при обновлении студента</response>
        [HttpPut("UpdateStudent")]
        [ProducesResponseType<StudentDto>(200)]
        [ProducesResponseType<string>(404)]
        [ProducesResponseType<string>(400)]
        [Tags("Students")]
        public async Task<IActionResult> UpdateStudentAsync(int id, [FromBody] StudentDto student)
        {
            try
            {
                var updated = await _studentService.UpdateStudentAsync(id, student);
                return Ok(updated);
            }
            catch (InvalidOperationException ex)
            {
                return NotFound(ex.Message);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// Удалить студента по Ид
        /// </summary>
        /// <param name="id">Ид студента</param>
        /// <returns>Сообщение об удалении</returns>
        /// <response code="200">Успешное выполнение</response>
        /// <response code="404">Студент по ид не найден</response>
        /// <response code="400">Ошибка при удалении студента</response>
        [HttpDelete("DeleteStudent")]
        [ProducesResponseType<string>(200)]
        [ProducesResponseType<string>(404)]
        [ProducesResponseType<string>(400)]
        [Tags("Students")]
        public async Task<IActionResult> DeleteStudentAsync(int id)
        {
            try
            {
                var deleted = await _studentService.DeleteStudentAsync(id);
                if (!deleted)
                    return NotFound($"Студент с ID {id} не найден");
                return Ok($"Студент с ID {id} удалён");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}