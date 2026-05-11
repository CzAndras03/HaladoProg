using HaladoProgBeadando.Data;
using HaladoProgBeadando.Repositories;
using HaladoProgBeadando.Requests;
using Microsoft.AspNetCore.Mvc;

namespace HaladoProgBeadando.Controllers
{
    [ApiController]
    [Route("api/subjects")]
    public class SubjectController(SubjectRepository subjectRepository, CourseRepository courseRepository, UserRepository userRepository) : ControllerBase
    {
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAll()
        {
            var subjects = await subjectRepository.GetAllAsync();
            return Ok(subjects);
        }

        [HttpGet("{id:long}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Get(long id)
        {
            var subject = await subjectRepository.GetByIdAsync(id);
            return subject != null ? Ok(subject) : NotFound();
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Create([FromBody] SubjectRegisterRequest request)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var subjectEntity = new SubjectEntity
            {
                Code = request.Code,
                Name = request.Name,
                Credit = request.Credit
            };
            await subjectRepository.CreateAsync(subjectEntity);
            return Ok();
        }

        [HttpPut("{subjectId:long}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> Update(long subjectId, [FromBody] SubjectUpdateRequest request)
        {
            var subjectEntity = await subjectRepository.GetByIdAsync(subjectId);
            if (subjectEntity == null) return NotFound();
            if (subjectEntity.IsActive == false) return Forbid("Cannot update an inactive subject");
            if (request.Code != null) subjectEntity.Code = request.Code;
            if (request.Name != null) subjectEntity.Name = request.Name;
            if (request.Credit != null) subjectEntity.Credit = request.Credit.Value;
            await subjectRepository.UpdateAsync(subjectEntity);
            return Ok();
        }

        [HttpPost("{id:long}/deactivate")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Deactivate(long id)
        {
            var subjectEntity = await subjectRepository.GetByIdAsync(id);
            if (subjectEntity == null) return NotFound();
            subjectEntity.IsActive = false;
            await subjectRepository.UpdateAsync(subjectEntity);
            return Ok();
        }

        [HttpPost("{id:long}/reactivate")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Reactivate(long id)
        {
            var subjectEntity = await subjectRepository.GetByIdAsync(id);
            if (subjectEntity == null) return NotFound();
            subjectEntity.IsActive = true;
            await subjectRepository.UpdateAsync(subjectEntity);
            return Ok();
        }

        [HttpPost("{subjectId:long}/register")]
        public async Task<IActionResult> Register(long subjectId, [FromBody] SubjectEnrollRequest request)
        {
            var student = await userRepository.GetByIdAsync(request.StudentId);
            if (student == null || student.Role != Role.Student) return BadRequest("Invalid student");
            if (!student.IsActive) return BadRequest("Student is inactive");

            var subject = await subjectRepository.GetByIdAsync(subjectId);
            if (subject == null) return NotFound();
            if (!subject.IsActive) return BadRequest("Subject is inactive");

            var courses = new List<CourseEntity>();
            foreach (var cid in request.CourseIds)
            {
                var c = await courseRepository.GetByIdAsync(cid);
                if (c == null) return BadRequest($"Course {cid} not found");
                if (c.SubjectCode != subject.Code) return BadRequest($"Course {cid} does not belong to subject");
                courses.Add(c);
            }

            if (!courses.Any()) return BadRequest("No courses selected.");

            var semester = courses.First().Semester;
            if (courses.Any(c => c.Semester != semester)) return BadRequest("All courses must be in the same semester");

            foreach (var c in courses)
            {
                if (c.Form != Form.TagozatNelkuli)
                {
                    if (student.IsLevelezos && c.Form != Form.Levelezos) return BadRequest($"Student is levelezos, cannot take {c.Form} course");
                    if (!student.IsLevelezos && c.Form != Form.Nappalis) return BadRequest($"Student is nappalis, cannot take {c.Form} course");
                }
                if (c.AssignedStudents != null && c.AssignedStudents.Length >= c.MaxStudents) return BadRequest($"Course {c.Id} is full");
            }

            var allSubjectCourses = await courseRepository.GetAllAsync();
            var availableTypes = allSubjectCourses
                .Where(c => c.SubjectCode == subject.Code && c.Semester == semester && (c.Form == Form.TagozatNelkuli || (student.IsLevelezos ? c.Form == Form.Levelezos : c.Form == Form.Nappalis)))
                .Select(c => c.Type)
                .Distinct()
                .ToList();

            var selectedTypes = courses.Select(c => c.Type).ToList();
            if (availableTypes.Count != selectedTypes.Count || availableTypes.Except(selectedTypes).Any() || selectedTypes.Distinct().Count() != selectedTypes.Count)
            {
                return BadRequest("Must select exactly one course of each available type");
            }

            foreach (var c in courses)
            {
                var students = c.AssignedStudents?.ToList() ?? new List<long>();
                if (!students.Contains(student.Id))
                {
                    students.Add(student.Id);
                    c.AssignedStudents = students.ToArray();
                    await courseRepository.UpdateAsync(c);
                }
            }

            return Ok();
        }

        [HttpPost("{subjectId:long}/unregister")]
        public async Task<IActionResult> Unregister(long subjectId, [FromBody] SubjectUnenrollRequest request)
        {
            var subject = await subjectRepository.GetByIdAsync(subjectId);
            if (subject == null) return NotFound();

            var student = await userRepository.GetByIdAsync(request.StudentId);
            if (student == null || student.Role != Role.Student) return BadRequest("Invalid student");
            if (!student.IsActive) return BadRequest("Student is inactive");

            var allCourses = await courseRepository.GetAllAsync();
            var enrolledCourses = allCourses.Where(c => c.SubjectCode == subject.Code && c.Semester == request.Semester && c.AssignedStudents != null && c.AssignedStudents.Contains(request.StudentId)).ToList();

            foreach (var c in enrolledCourses)
            {
                var students = c.AssignedStudents!.ToList();
                students.Remove(request.StudentId);
                c.AssignedStudents = students.ToArray();
                await courseRepository.UpdateAsync(c);
            }

            return Ok();
        }

        [HttpGet("{subjectId:long}/students")]
        public async Task<IActionResult> GetStudents(long subjectId, [FromQuery] string semester)
        {
            var subject = await subjectRepository.GetByIdAsync(subjectId);
            if (subject == null) return NotFound();

            var allCourses = await courseRepository.GetAllAsync();
            var enrolledCourses = allCourses.Where(c => c.SubjectCode == subject.Code && c.Semester == semester).ToList();

            var studentIds = enrolledCourses.SelectMany(c => c.AssignedStudents ?? Array.Empty<long>()).Distinct().ToList();
            var students = new List<UserEntity>();
            foreach (var id in studentIds)
            {
                var s = await userRepository.GetByIdAsync(id);
                if (s != null) students.Add(s);
            }

            return Ok(students.Select(s => new { s.Id, s.Name, s.Email }));
        }
    }
}
