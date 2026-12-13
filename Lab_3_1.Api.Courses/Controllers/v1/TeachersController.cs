using Lab_3_1.Api.Courses.Models;
using Lab_3_1.Api.Courses.Services;
using Microsoft.AspNetCore.Mvc;

namespace Lab_3_1.Api.Courses.Controllers.v1
{
    [ApiController]
    [Route("api/v1/Teachers")]
    public class TeachersController(TeachersService teacherService) : ControllerBase
    {
        private readonly TeachersService _teacherService = teacherService;

        /// <summary>
        /// Получить учителя по Ид
        /// </summary>
        /// <param name="id">Ид учителя</param>
        /// <returns>Учитель</returns>
        /// <response code="200">Успешное выполнение</response>
        /// <response code="404">Учитель по ид не найден</response>
        /// <response code="400">Ошибка при получении учителя</response>
        [HttpGet("TeacherById")]
        [ProducesResponseType<TeacherDto>(200)]
        [ProducesResponseType<string>(404)]
        [ProducesResponseType<string>(400)]
        [Tags("Teachers")]
        public async Task<IActionResult> TeacherByIdAsync(int id)
        {
            try
            {
                var teacher = await _teacherService.GetTeacherByIdAsync(id);
                return Ok(teacher);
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
        /// Получить список всех учителей
        /// </summary>
        /// <returns>Список учителей</returns>
        /// <response code="200">Успешное выполнение</response>
        /// <response code="404">Список учителей пуст</response>
        /// <response code="400">Ошибка при получении списка учителей</response>
        [HttpGet("ListTeachers")]
        [ProducesResponseType<List<TeacherDto>>(200)]
        [ProducesResponseType<string>(404)]
        [ProducesResponseType<string>(400)]
        [Tags("Teachers")]
        public async Task<IActionResult> ListTeachersAsync()
        {
            try
            {
                var teachers = await _teacherService.GetAllTeachersAsync();
                if (teachers.Count == 0)
                    return NotFound("Список учителей пуст");
                return Ok(teachers);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// Создать нового учителя
        /// </summary>
        /// <param name="newTeacher">Данные учителя</param>
        /// <returns>Созданный учитель</returns>
        /// <response code="200">Успешное выполнение</response>
        /// <response code="400">Ошибка при создании учителя</response>
        [HttpPost("CreateTeacher")]
        [ProducesResponseType<TeacherDto>(200)]
        [ProducesResponseType<string>(400)]
        [Tags("Teachers")]
        public async Task<IActionResult> CreateTeacherAsync([FromBody] NewTeacher newTeacher)
        {
            try
            {
                var created = await _teacherService.CreateTeacherAsync(newTeacher);
                return Ok(created);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// Обновить данные учителя
        /// </summary>
        /// <param name="id">Ид учителя</param>
        /// <param name="teacher">Новые данные учителя</param>
        /// <returns>Обновлённый учитель</returns>
        /// <response code="200">Успешное выполнение</response>
        /// <response code="404">Учитель по ид не найден</response>
        /// <response code="400">Ошибка при обновлении учителя</response>
        [HttpPut("UpdateTeacher")]
        [ProducesResponseType<TeacherDto>(200)]
        [ProducesResponseType<string>(404)]
        [ProducesResponseType<string>(400)]
        [Tags("Teachers")]
        public async Task<IActionResult> UpdateTeacherAsync(int id, [FromBody] TeacherDto teacher)
        {
            try
            {
                var updated = await _teacherService.UpdateTeacherAsync(id, teacher);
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
        /// Удалить учителя по Ид
        /// </summary>
        /// <param name="id">Ид учителя</param>
        /// <returns>Сообщение об результате</returns>
        /// <response code="200">Успешное выполнение</response>
        /// <response code="404">Учитель по ид не найден</response>
        /// <response code="400">Ошибка при удалении учителя</response>
        [HttpDelete("DeleteTeacher")]
        [ProducesResponseType<string>(200)]
        [ProducesResponseType<string>(404)]
        [ProducesResponseType<string>(400)]
        [Tags("Teachers")]
        public async Task<IActionResult> DeleteTeacherAsync(int id)
        {
            try
            {
                var deleted = await _teacherService.DeleteTeacherAsync(id);
                if (!deleted)
                    return NotFound($"Учитель с ID {id} не найден!");
                return Ok("Учитель успешно удален!");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}