using HaladoProgBeadando.Data;
using HaladoProgBeadando.Repositories;
using HaladoProgBeadando.Requests;
using Microsoft.AspNetCore.Mvc;

namespace HaladoProgBeadando.Controllers
{
    [ApiController]
    [Route("api/courses")]
    public class CourseController(CourseRepository courseRepository, UserRepository userRepository, CourseScheduleRepository courseScheduleRepository, SubjectRepository subjectRepository) : ControllerBase
    {
        [HttpGet("{courseId:long}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Get(long courseId)
        {
            var course = await courseRepository.GetByIdAsync(courseId);
            if (course == null)
            {
                return NotFound();
            }
            return Ok(course);
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Create([FromBody] CourseRegisterRequest request)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var allSubjects = await subjectRepository.GetAllAsync();
            var subject = allSubjects.SingleOrDefault(s => s.Code == request.SubjectCode);
            if (subject == null) return BadRequest("Subject not found");
            if (!subject.IsActive) return BadRequest("Cannot create course for inactive subject");
            if (request.MaxStudents <= 0) return BadRequest("MaxStudents must be greater than 0");
            if (request.AssignedTeachers == null || request.AssignedTeachers.Length == 0) return BadRequest("At least one teacher must be assigned");

            foreach (var teacherId in request.AssignedTeachers)
            {
                var teacher = await userRepository.GetByIdAsync(teacherId);
                if (teacher == null || teacher.Role != Role.Teacher || !teacher.IsActive)
                {
                    return BadRequest($"Invalid teacher: {teacherId}");
                }
            }

            var courseEntity = new CourseEntity
            {
                CourseCode = request.CourseCode,
                SubjectCode = request.SubjectCode,
                Semester = request.Semester,
                MaxStudents = request.MaxStudents,
                Type = request.Type,
                Form = request.Form,
                WeeklyHours = request.WeeklyHours ?? 0,
                SemesterHours = request.SemesterHours ?? 0,
                AssignedTeachers = request.AssignedTeachers
            };
            await courseRepository.CreateAsync(courseEntity);
            return Ok();
        }

        [HttpPut("{courseId:long}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Update(long courseId, [FromBody] CourseUpdateRequest request)
        {
            var courseEntity = await courseRepository.GetByIdAsync(courseId);
            if (courseEntity == null) return NotFound();
            if (request.CourseCode != null) courseEntity.CourseCode = request.CourseCode;
            if (request.SubjectCode != null)
            {
                var allSubjects = await subjectRepository.GetAllAsync();
                var subject = allSubjects.SingleOrDefault(s => s.Code == request.SubjectCode);
                if (subject == null) return BadRequest("Subject not found.");
                if (!subject.IsActive) return BadRequest("Cannot move course to inactive subject.");
                courseEntity.SubjectCode = request.SubjectCode;
            }
            if (request.Semester != null) courseEntity.Semester = request.Semester;
            if (request.MaxStudents != null)
            {
                if (request.MaxStudents.Value <= 0) return BadRequest("MaxStudents must be greater than 0.");
                var enrolledCount = courseEntity.AssignedStudents?.Length ?? 0;
                if (request.MaxStudents.Value < enrolledCount) return BadRequest("MaxStudents cannot be less than current enrolled students.");
                courseEntity.MaxStudents = request.MaxStudents.Value;
            }
            if (request.AssignedStudents != null) courseEntity.AssignedStudents = request.AssignedStudents;
            if (request.Type != null) courseEntity.Type = request.Type.Value;
            if (request.Form != null) courseEntity.Form = request.Form.Value;
            if (request.WeeklyHours != null) courseEntity.WeeklyHours = request.WeeklyHours.Value;
            if (request.SemesterHours != null) courseEntity.SemesterHours = request.SemesterHours.Value;
            await courseRepository.UpdateAsync(courseEntity);
            return Ok();
        }

        [HttpDelete("{courseId:long}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Delete(long courseId)
        {
            var course = await courseRepository.GetByIdAsync(courseId);
            if (course == null) return NotFound();

            if (course.AssignedStudents != null && course.AssignedStudents.Any())
            {
                return BadRequest("Course cannot be deleted while students are enrolled");
            }

            await courseRepository.DeleteAsync(course);
            return Ok();
        }

        [HttpPost("change")]
        public async Task<IActionResult> ChangeCourse([FromBody] CourseChangeRequest request)
        {
            var student = await userRepository.GetByIdAsync(request.StudentId);
            if (student == null) return BadRequest("Invalid student.");
            if (student.Role != Role.Student) return BadRequest("Invalid student.");
            if (!student.IsActive) return BadRequest("Student is inactive.");

            var fromCourse = await courseRepository.GetByIdAsync(request.FromCourseId);
            var toCourse = await courseRepository.GetByIdAsync(request.ToCourseId);

            if (fromCourse == null || toCourse == null) return BadRequest("Course missing.");
            if (fromCourse.SubjectCode != toCourse.SubjectCode) return BadRequest("Not the same subject.");
            if (fromCourse.Type != toCourse.Type) return BadRequest("Not the same type.");
            if (fromCourse.Semester != toCourse.Semester) return BadRequest("Not the same semester.");

            if (fromCourse.AssignedStudents == null || !fromCourse.AssignedStudents.Contains(request.StudentId)) return BadRequest("Student not on fromCourse.");

            if (toCourse.Form != Form.TagozatNelkuli)
            {
                if (student.IsLevelezos && toCourse.Form != Form.Levelezos) return BadRequest("Cannot take this form.");
                if (!student.IsLevelezos && toCourse.Form != Form.Nappalis) return BadRequest("Cannot take this form.");
            }

            if (toCourse.AssignedStudents != null && toCourse.AssignedStudents.Length >= toCourse.MaxStudents) return BadRequest("Target course is full.");

            var fromStudents = fromCourse.AssignedStudents.ToList();
            fromStudents.Remove(student.Id);
            fromCourse.AssignedStudents = fromStudents.ToArray();

            var toStudents = toCourse.AssignedStudents?.ToList() ?? new List<long>();
            if (!toStudents.Contains(student.Id)) toStudents.Add(student.Id);
            toCourse.AssignedStudents = toStudents.ToArray();

            await courseRepository.UpdateAsync(fromCourse);
            await courseRepository.UpdateAsync(toCourse);

            return Ok();
        }

        [HttpGet("{courseId:long}/students")]
        public async Task<IActionResult> GetStudents(long courseId)
        {
            var course = await courseRepository.GetByIdAsync(courseId);
            if (course == null) return NotFound();

            var studentIds = course.AssignedStudents ?? Array.Empty<long>();
            var students = new List<UserEntity>();
            foreach (var id in studentIds)
            {
                var s = await userRepository.GetByIdAsync(id);
                if (s != null) students.Add(s);
            }

            return Ok(students.Select(s => new { s.Id, s.Name, s.Email }));
        }

        /// <summary>
        /// Órarendi időpont(ok) megadása egy kurzushoz.
        /// </summary>
        /// <remarks>
        /// Heti órák (IsWeekly = true):
        /// - 14 héten keresztül generálja a rendszer az időpontokat a megadott naptól kezdve.
        /// - A DayOfWeek, StartTime, EndTime kötelező
        /// - Példa:
        ///     POST /api/courses/1/schedule
        ///     {
        ///       "isWeekly": true,
        ///       "dayOfWeek": 1,
        ///       "startTime": "08:00:00",
        ///       "endTime": "10:00:00"
        ///     }
        /// Specifikus órák (IsWeekly = false):
        /// - Több, egymástól független dátum.
        /// - A SpecificDates, StartTime, EndTime kötelező
        /// - Példa:
        ///     POST /api/courses/1/schedule
        ///     {
        ///       "isWeekly": false,
        ///       "startTime": "08:00:00",
        ///       "endTime": "16:00:00",
        ///       "specificDates": [
        ///         "2023-10-10T00:00:00Z",
        ///         "2023-10-11T00:00:00Z"
        ///       ]
        ///     }
        /// </remarks>
        [HttpPost("{courseId:long}/schedule")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> AddSchedule(long courseId, [FromBody] CourseScheduleRequest request)
        {
            var course = await courseRepository.GetByIdAsync(courseId);
            if (course == null) return NotFound("Course not found");

            var schedules = new List<CourseScheduleEntity>();

            if (request.IsWeekly)
            {
                if (request.DayOfWeek == null || request.StartTime == null || request.EndTime == null)
                {
                    return BadRequest("Weekly schedules require DayOfWeek, StartTime, and EndTime");
                }
                if (request.StartTime >= request.EndTime) return BadRequest("StartTime must be earlier than EndTime");

                DateTime startDay = DateTime.Today;
                while (startDay.DayOfWeek != request.DayOfWeek.Value)
                {
                    startDay = startDay.AddDays(1);
                }

                for (int i = 0; i < 14; i++)
                {
                    var currentDay = startDay.AddDays(i * 7);
                    schedules.Add(new CourseScheduleEntity
                    {
                        CourseCode = course.CourseCode,
                        StartTime = currentDay.Add(request.StartTime.Value),
                        EndTime = currentDay.Add(request.EndTime.Value)
                    });
                }
            }
            else
            {
                if (request.SpecificDates == null || !request.SpecificDates.Any() || request.StartTime == null || request.EndTime == null)
                {
                    return BadRequest("Non-weekly schedules require SpecificDates, StartTime, and EndTime");
                }
                if (request.StartTime >= request.EndTime) return BadRequest("StartTime must be earlier than EndTime");

                foreach (var date in request.SpecificDates)
                {
                    schedules.Add(new CourseScheduleEntity
                    {
                        CourseCode = course.CourseCode,
                        StartTime = date.Date.Add(request.StartTime.Value),
                        EndTime = date.Date.Add(request.EndTime.Value)
                    });
                }
            }

            foreach (var schedule in schedules)
            {
                await courseScheduleRepository.CreateAsync(schedule);
            }

            return Ok("Schedules added.");
        }

        /// <summary>
        /// Órarendi időpontok módosítása egy kurzushoz.
        /// </summary>
        /// <remarks>
        /// Heti rendszerességű órák felülírása:
        /// - Kitörli majd újragenerálja 14 héten keresztül az adott időpontokat.
        /// - Példa:
        ///     POST /api/courses/1/schedule/modify
        ///     {
        ///       "isWeekly": true,
        ///       "dayOfWeek": 2,
        ///       "startTime": "10:00:00",
        ///       "endTime": "12:00:00"
        ///     }
        /// Specifikus órák felülírása:
        /// - A SpecificDates tömbben található új dátumokra módosítja.
        /// - Példa:
        ///     POST /api/courses/1/schedule/modify
        ///     {
        ///       "isWeekly": false,
        ///       "startTime": "09:00:00",
        ///       "endTime": "12:00:00",
        ///       "specificDates": [
        ///         "2023-11-20T00:00:00Z"
        ///       ]
        ///     }
        /// </remarks>
        [HttpPost("{courseId:long}/schedule/modify")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> ModifySchedule(long courseId, [FromBody] CourseScheduleRequest request)
        {
            var course = await courseRepository.GetByIdAsync(courseId);
            if (course == null) return NotFound("Course not found.");

            if (request.IsWeekly)
            {
                if (request.DayOfWeek == null || request.StartTime == null || request.EndTime == null)
                    return BadRequest("Weekly schedules require DayOfWeek, StartTime, and EndTime.");
                if (request.StartTime >= request.EndTime) return BadRequest("StartTime must be earlier than EndTime");
            }
            else
            {
                if (request.SpecificDates == null || !request.SpecificDates.Any() || request.StartTime == null || request.EndTime == null)
                {
                    return BadRequest("Non-weekly schedules require SpecificDates, StartTime, and EndTime");
                }
                if (request.StartTime >= request.EndTime) return BadRequest("StartTime must be earlier than EndTime");
            }

            var existingSchedules = await courseScheduleRepository.GetAllAsync();
            
            var courseSchedules = existingSchedules.Where(s => s.CourseCode == course.CourseCode).ToList();
            foreach (var schedule in courseSchedules)
            {
                await courseScheduleRepository.DeleteAsync(schedule);
            }

            var schedules = new List<CourseScheduleEntity>();
            if (request.IsWeekly)
            {
                DateTime startDay = DateTime.Today;
                while (startDay.DayOfWeek != request.DayOfWeek!.Value)
                {
                    startDay = startDay.AddDays(1);
                }

                for (int i = 0; i < 14; i++)
                {
                    var currentDay = startDay.AddDays(i * 7);
                    schedules.Add(new CourseScheduleEntity
                    {
                        CourseCode = course.CourseCode,
                        StartTime = currentDay.Add(request.StartTime!.Value),
                        EndTime = currentDay.Add(request.EndTime!.Value)
                    });
                }
            }
            else
            {
                foreach (var date in request.SpecificDates!)
                {
                    schedules.Add(new CourseScheduleEntity
                    {
                        CourseCode = course.CourseCode,
                        StartTime = date.Date.Add(request.StartTime!.Value),
                        EndTime = date.Date.Add(request.EndTime!.Value)
                    });
                }
            }

            foreach (var schedule in schedules)
            {
                await courseScheduleRepository.CreateAsync(schedule);
            }

            return Ok("Schedules modified.");
        }
    }
}
