using Lab_3_1.Api.Courses.Models;
using Lab_3_1.Api.Courses.Services;
using Microsoft.AspNetCore.Mvc;

namespace Lab_3_1.Api.Courses.Controllers.v1
{
    [ApiController]
    [Route("api/v1/Courses")]
    public class CoursesController(CoursesService courseService) : ControllerBase
    {
        private readonly CoursesService _courseService = courseService;

        /// <summary>
        /// Получить курс по Ид
        /// </summary>
        /// <param name="id">Ид курса</param>
        /// <returns>Курс</returns>
        /// <response code="200">Успешное выполнение</response>
        /// <response code="404">Курс по ид не найден</response>
        /// <response code="400">Ошибка при получении курса</response>
        [HttpGet("CourseById")]
        [ProducesResponseType<CourseDto>(200)]
        [ProducesResponseType<string>(404)]
        [ProducesResponseType<string>(400)]
        [Tags("Courses")]
        public async Task<IActionResult> CourseByIdAsync(int id)
        {
            try
            {
                var course = await _courseService.GetCourseByIdAsync(id);
                return Ok(course);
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
        /// Получить список всех курсов
        /// </summary>
        /// <returns>Список курсов</returns>
        /// <response code="200">Успешное выполнение</response>
        /// <response code="404">Курсы не найдены</response>
        /// <response code="400">Ошибка при получении списка курсов</response>
        [HttpGet("ListCourses")]
        [ProducesResponseType<List<CourseDto>>(200)]
        [ProducesResponseType<string>(404)]
        [ProducesResponseType<string>(400)]
        [Tags("Courses")]
        public async Task<IActionResult> ListCoursesAsync()
        {
            try
            {
                var courses = await _courseService.GetAllCoursesAsync();
                if (courses.Count == 0)
                    return NotFound("Курсы не найдены");

                return Ok(courses);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// Создать новый курс
        /// </summary>
        /// <param name="newCourse">Данные курса</param>
        /// <returns>Созданный курс</returns>
        /// <response code="200">Успешное выполнение</response>
        /// <response code="400">Ошибка при создании курса</response>
        [HttpPost("CreateCourse")]
        [ProducesResponseType<CourseDto>(200)]
        [ProducesResponseType<string>(400)]
        [Tags("Courses")]
        public async Task<IActionResult> CreateCourseAsync([FromBody] NewCourse newCourse)
        {
            try
            {
                var created = await _courseService.CreateCourseAsync(newCourse);
                // сервис возвращает Course — маппим в DTO под объявленный ProducesResponseType
                return Ok(CourseDto.From(created));
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// Обновить данные курса
        /// </summary>
        /// <param name="id">Ид курса</param>
        /// <param name="course">Новые данные курса</param>
        /// <returns>Обновлённый курс</returns>
        /// <response code="200">Успешное выполнение</response>
        /// <response code="404">Курс по ид не найден</response>
        /// <response code="400">Ошибка при обновлении курса</response>
        [HttpPut("UpdateCourse")]
        [ProducesResponseType<CourseDto>(200)]
        [ProducesResponseType<string>(404)]
        [ProducesResponseType<string>(400)]
        [Tags("Courses")]
        public async Task<IActionResult> UpdateCourseAsync(int id, [FromBody] CourseDto course)
        {
            try
            {
                var updated = await _courseService.UpdateCourseAsync(id, course);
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
        /// Удалить курс по Ид
        /// </summary>
        /// <param name="id">Ид курса</param>
        /// <returns>Сообщение об удалении</returns>
        /// <response code="200">Успешное выполнение</response>
        /// <response code="404">Курс по ид не найден</response>
        /// <response code="400">Ошибка при удалении курса</response>
        [HttpDelete("DeleteCourse")]
        [ProducesResponseType<string>(200)]
        [ProducesResponseType<string>(404)]
        [ProducesResponseType<string>(400)]
        [Tags("Courses")]
        public async Task<IActionResult> DeleteCourseAsync(int id)
        {
            try
            {
                var deleted = await _courseService.DeleteCourseAsync(id);
                if (!deleted)
                    return NotFound($"Курс с ID {id} не найден");

                return Ok($"Курс с ID {id} удалён");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// Добавить учителя к курсу
        /// </summary>
        /// <param name="courseId">Ид курса</param>
        /// <param name="teacher">Данные учителя</param>
        /// <returns>Сообщение о добавлении</returns>
        /// <response code="200">Успешное выполнение</response>
        /// <response code="404">Курс по ид не найден</response>
        /// <response code="400">Ошибка при добавлении учителя к курсу</response>
        [HttpPost("AddTeacherToCourse")]
        [ProducesResponseType<string>(200)]
        [ProducesResponseType<string>(404)]
        [ProducesResponseType<string>(400)]
        [Tags("Courses")]
        public async Task<IActionResult> AddTeacherToCourseAsync(int courseId, [FromBody] TeacherDto teacher)
        {
            try
            {
                var message = await _courseService.AddTeacherAsync(courseId, teacher);
                return Ok(message);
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
        /// Удалить учителя из курса
        /// </summary>
        /// <param name="courseId">Ид курса</param>
        /// <param name="teacher">Данные учителя</param>
        /// <returns>Сообщение об удалении</returns>
        /// <response code="200">Успешное выполнение</response>
        /// <response code="404">Курс по ид не найден</response>
        /// <response code="400">Ошибка при удалении учителя из курса</response>
        [HttpDelete("DeleteTeacherFromCourse")]
        [ProducesResponseType<string>(200)]
        [ProducesResponseType<string>(404)]
        [ProducesResponseType<string>(400)]
        [Tags("Courses")]
        public async Task<IActionResult> DeleteTeacherFromCourseAsync(int courseId, [FromBody] TeacherDto teacher)
        {
            try
            {
                var message = await _courseService.DeleteTeacherAsync(courseId, teacher);
                return Ok(message);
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
        /// Добавить студента к курсу
        /// </summary>
        /// <param name="courseId">Ид курса</param>
        /// <param name="student">Данные студента</param>
        /// <returns>Сообщение о добавлении</returns>
        /// <response code="200">Успешное выполнение</response>
        /// <response code="404">Курс по ид не найден</response>
        /// <response code="400">Ошибка при добавлении студента к курсу</response>
        [HttpPost("AddStudentToCourse")]
        [ProducesResponseType<string>(200)]
        [ProducesResponseType<string>(404)]
        [ProducesResponseType<string>(400)]
        [Tags("Courses")]
        public async Task<IActionResult> AddStudentToCourseAsync(int courseId, [FromBody] StudentDto student)
        {
            try
            {
                var message = await _courseService.AddStudentAsync(courseId, student);
                return Ok(message);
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
        /// Удалить студента из курса
        /// </summary>
        /// <param name="courseId">Ид курса</param>
        /// <param name="student">Данные студента</param>
        /// <returns>Сообщение об удалении</returns>
        /// <response code="200">Успешное выполнение</response>
        /// <response code="404">Курс по ид не найден</response>
        /// <response code="400">Ошибка при удалении студента из курса</response>
        [HttpDelete("DeleteStudentFromCourse")]
        [ProducesResponseType<string>(200)]
        [ProducesResponseType<string>(404)]
        [ProducesResponseType<string>(400)]
        [Tags("Courses")]
        public async Task<IActionResult> DeleteStudentFromCourseAsync(int courseId, [FromBody] StudentDto student)
        {
            try
            {
                var message = await _courseService.DeleteStudentAsync(courseId, student);
                return Ok(message);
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
    }
}