using HaladoProgBeadando.Data;
using Microsoft.EntityFrameworkCore;

namespace HaladoProgBeadando.Services;

public static class DatabaseSeeder
{
    public static async Task SeedIfEmptyAsync(IServiceProvider services, ILogger logger, CancellationToken cancellationToken = default)
    {
        using var scope = services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationContext>();

        await context.Database.MigrateAsync(cancellationToken);

        var hasAnyCoreData =
            await context.Users.AnyAsync(cancellationToken) ||
            await context.Subjects.AnyAsync(cancellationToken) ||
            await context.Courses.AnyAsync(cancellationToken);

        if (hasAnyCoreData)
        {
            logger.LogInformation("Database already contains data. Seed skipped.");
            return;
        }

        logger.LogInformation("Database is empty. Seeding test data...");

        var users = new List<UserEntity>
        {
            new()
            {
                Name = "Admin User",
                Email = "admin@uni.local",
                Password = "admin123",
                Role = Role.Admin,
                IsLevelezos = false
            },
            new()
            {
                Name = "Teacher One",
                Email = "teacher1@uni.local",
                Password = "teacher123",
                Role = Role.Teacher,
                IsLevelezos = false
            },
            new()
            {
                Name = "Teacher Two",
                Email = "teacher2@uni.local",
                Password = "teacher123",
                Role = Role.Teacher,
                IsLevelezos = false
            },
            new()
            {
                Name = "Teacher Three",
                Email = "teacher3@uni.local",
                Password = "teacher123",
                Role = Role.Teacher,
                IsLevelezos = false
            },
            new()
            {
                Name = "Teacher Four",
                Email = "teacher4@uni.local",
                Password = "teacher123",
                Role = Role.Teacher,
                IsLevelezos = false
            },
            new()
            {
                Name = "Student One",
                Email = "student1@uni.local",
                Password = "student123",
                Role = Role.Student,
                IsLevelezos = false
            },
            new()
            {
                Name = "Student Two",
                Email = "student2@uni.local",
                Password = "student123",
                Role = Role.Student,
                IsLevelezos = false
            },
            new()
            {
                Name = "Student Three",
                Email = "student3@uni.local",
                Password = "student123",
                Role = Role.Student,
                IsLevelezos = false
            },
            new()
            {
                Name = "Student Four",
                Email = "student4@uni.local",
                Password = "student123",
                Role = Role.Student,
                IsLevelezos = false
            },
            new()
            {
                Name = "Student Five",
                Email = "student5@uni.local",
                Password = "student123",
                Role = Role.Student,
                IsLevelezos = false
            },
            new()
            {
                Name = "Student Six",
                Email = "student6@uni.local",
                Password = "student123",
                Role = Role.Student,
                IsLevelezos = false
            },
            new()
            {
                Name = "Student Seven",
                Email = "student7@uni.local",
                Password = "student123",
                Role = Role.Student,
                IsLevelezos = false
            },
            new()
            {
                Name = "Student Eight",
                Email = "student8@uni.local",
                Password = "student123",
                Role = Role.Student,
                IsLevelezos = false
            }
        };

        await context.Users.AddRangeAsync(users, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);

        var teacher1Id = users.Single(u => u.Email == "teacher1@uni.local").Id;
        var teacher2Id = users.Single(u => u.Email == "teacher2@uni.local").Id;
        var teacher3Id = users.Single(u => u.Email == "teacher3@uni.local").Id;
        var teacher4Id = users.Single(u => u.Email == "teacher4@uni.local").Id;
        var student1Id = users.Single(u => u.Email == "student1@uni.local").Id;
        var student2Id = users.Single(u => u.Email == "student2@uni.local").Id;
        var student3Id = users.Single(u => u.Email == "student3@uni.local").Id;
        var student4Id = users.Single(u => u.Email == "student4@uni.local").Id;
        var student5Id = users.Single(u => u.Email == "student5@uni.local").Id;
        var student6Id = users.Single(u => u.Email == "student6@uni.local").Id;
        var student7Id = users.Single(u => u.Email == "student7@uni.local").Id;
        var student8Id = users.Single(u => u.Email == "student8@uni.local").Id;

        var subjects = new List<SubjectEntity>
        {
            new()
            {
                Code = "CS101",
                Name = "Introduction to Computer Science",
                Credit = 5,
                IsActive = true
            },
            new()
            {
                Code = "CS201",
                Name = "Advanced Programming",
                Credit = 6,
                IsActive = true
            },
            new()
            {
                Code = "CS301",
                Name = "Database Systems",
                Credit = 4,
                IsActive = true
            },
            new()
            {
                Code = "CS401",
                Name = "Web Development",
                Credit = 5,
                IsActive = true
            },
            new()
            {
                Code = "MATH101",
                Name = "Calculus I",
                Credit = 4,
                IsActive = true
            },
            new()
            {
                Code = "MATH201",
                Name = "Linear Algebra",
                Credit = 4,
                IsActive = true
            },
            new()
            {
                Code = "PHYS101",
                Name = "Physics I",
                Credit = 5,
                IsActive = true
            },
            new()
            {
                Code = "ENG101",
                Name = "English Communication",
                Credit = 3,
                IsActive = true
            },
            new()
            {
                Code = "CS999",
                Name = "Archived Systems Course",
                Credit = 3,
                IsActive = false
            }
        };

        await context.Subjects.AddRangeAsync(subjects, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);

        const string semester = "2026-1";
        var courses = new List<CourseEntity>
        {
            new()
            {
                CourseCode = "CS101-LEC-01",
                SubjectCode = "CS101",
                Semester = semester,
                MaxStudents = 40,
                Type = CourseType.Elmelet,
                Form = Form.Nappalis,
                WeeklyHours = 2,
                SemesterHours = 28,
                AssignedTeachers = new[] { teacher1Id },
                AssignedStudents = new[] { student1Id, student2Id, student3Id }
            },
            new()
            {
                CourseCode = "CS101-LAB-01",
                SubjectCode = "CS101",
                Semester = semester,
                MaxStudents = 20,
                Type = CourseType.Gyakorlat,
                Form = Form.Nappalis,
                WeeklyHours = 2,
                SemesterHours = 28,
                AssignedTeachers = new[] { teacher1Id },
                AssignedStudents = new[] { student1Id, student2Id, student3Id }
            },
            new()
            {
                CourseCode = "CS101-SEM-01",
                SubjectCode = "CS101",
                Semester = semester,
                MaxStudents = 15,
                Type = CourseType.Labor,
                Form = Form.Nappalis,
                WeeklyHours = 1,
                SemesterHours = 14,
                AssignedTeachers = new[] { teacher1Id },
                AssignedStudents = new[] { student1Id, student2Id, student3Id }
            },
            new()
            {
                CourseCode = "CS201-LEC-01",
                SubjectCode = "CS201",
                Semester = semester,
                MaxStudents = 35,
                Type = CourseType.Elmelet,
                Form = Form.Nappalis,
                WeeklyHours = 3,
                SemesterHours = 42,
                AssignedTeachers = new[] { teacher2Id },
                AssignedStudents = new[] { student4Id, student5Id, student6Id }
            },
            new()
            {
                CourseCode = "CS201-LAB-01",
                SubjectCode = "CS201",
                Semester = semester,
                MaxStudents = 20,
                Type = CourseType.Gyakorlat,
                Form = Form.Nappalis,
                WeeklyHours = 2,
                SemesterHours = 28,
                AssignedTeachers = new[] { teacher2Id },
                AssignedStudents = new[] { student4Id, student5Id, student6Id }
            },
            new()
            {
                CourseCode = "CS301-LEC-01",
                SubjectCode = "CS301",
                Semester = semester,
                MaxStudents = 30,
                Type = CourseType.Elmelet,
                Form = Form.Nappalis,
                WeeklyHours = 3,
                SemesterHours = 42,
                AssignedTeachers = new[] { teacher3Id },
                AssignedStudents = new[] { student7Id, student8Id }
            },
            new()
            {
                CourseCode = "CS301-PRAC-01",
                SubjectCode = "CS301",
                Semester = semester,
                MaxStudents = 15,
                Type = CourseType.Labor,
                Form = Form.Nappalis,
                WeeklyHours = 2,
                SemesterHours = 28,
                AssignedTeachers = new[] { teacher3Id },
                AssignedStudents = new[] { student7Id, student8Id }
            },
            new()
            {
                CourseCode = "CS401-LEC-01",
                SubjectCode = "CS401",
                Semester = semester,
                MaxStudents = 25,
                Type = CourseType.Elmelet,
                Form = Form.Nappalis,
                WeeklyHours = 2,
                SemesterHours = 28,
                AssignedTeachers = new[] { teacher4Id },
                AssignedStudents = new[] { student1Id, student4Id, student7Id }
            },
            new()
            {
                CourseCode = "CS401-PROJ-01",
                SubjectCode = "CS401",
                Semester = semester,
                MaxStudents = 10,
                Type = CourseType.Labor,
                Form = Form.Nappalis,
                WeeklyHours = 3,
                SemesterHours = 42,
                AssignedTeachers = new[] { teacher4Id },
                AssignedStudents = new[] { student1Id, student4Id, student7Id }
            },
            new()
            {
                CourseCode = "MATH101-LEC-01",
                SubjectCode = "MATH101",
                Semester = semester,
                MaxStudents = 60,
                Type = CourseType.Elmelet,
                Form = Form.Nappalis,
                WeeklyHours = 4,
                SemesterHours = 56,
                AssignedTeachers = new[] { teacher1Id },
                AssignedStudents = new[] { student2Id, student5Id }
            },
            new()
            {
                CourseCode = "MATH101-PRAC-01",
                SubjectCode = "MATH101",
                Semester = semester,
                MaxStudents = 30,
                Type = CourseType.Gyakorlat,
                Form = Form.Nappalis,
                WeeklyHours = 2,
                SemesterHours = 28,
                AssignedTeachers = new[] { teacher1Id },
                AssignedStudents = new[] { student2Id, student5Id }
            },
            new()
            {
                CourseCode = "PHYS101-LEC-01",
                SubjectCode = "PHYS101",
                Semester = semester,
                MaxStudents = 50,
                Type = CourseType.Elmelet,
                Form = Form.Nappalis,
                WeeklyHours = 3,
                SemesterHours = 42,
                AssignedTeachers = new[] { teacher2Id },
                AssignedStudents = new[] { student3Id, student6Id }
            },
            new()
            {
                CourseCode = "ENG101-LEC-01",
                SubjectCode = "ENG101",
                Semester = semester,
                MaxStudents = 40,
                Type = CourseType.Elmelet,
                Form = Form.Nappalis,
                WeeklyHours = 2,
                SemesterHours = 28,
                AssignedTeachers = new[] { teacher4Id },
                AssignedStudents = new[] { student1Id, student2Id, student3Id, student4Id, student5Id, student6Id, student7Id, student8Id }
            }
        };

        await context.Courses.AddRangeAsync(courses, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);

        var nextDay = DateTime.Today.AddDays(1);
        var schedules = new List<CourseScheduleEntity>
        {
            new()
            {
                CourseCode = "CS101-LEC-01",
                StartTime = nextDay.AddHours(8),
                EndTime = nextDay.AddHours(10),
                NotificationSent = false
            },
            new()
            {
                CourseCode = "CS101-LEC-01",
                StartTime = nextDay.AddDays(2).AddHours(8),
                EndTime = nextDay.AddDays(2).AddHours(10),
                NotificationSent = false
            },
            new()
            {
                CourseCode = "CS101-LAB-01",
                StartTime = nextDay.AddHours(10),
                EndTime = nextDay.AddHours(12),
                NotificationSent = false
            },
            new()
            {
                CourseCode = "CS101-SEM-01",
                StartTime = nextDay.AddHours(13),
                EndTime = nextDay.AddHours(14),
                NotificationSent = false
            },
            new()
            {
                CourseCode = "CS201-LEC-01",
                StartTime = nextDay.AddDays(1).AddHours(9),
                EndTime = nextDay.AddDays(1).AddHours(11),
                NotificationSent = false
            },
            new()
            {
                CourseCode = "CS201-LAB-01",
                StartTime = nextDay.AddDays(1).AddHours(14),
                EndTime = nextDay.AddDays(1).AddHours(16),
                NotificationSent = false
            },
            new()
            {
                CourseCode = "CS301-LEC-01",
                StartTime = nextDay.AddDays(3).AddHours(10),
                EndTime = nextDay.AddDays(3).AddHours(12),
                NotificationSent = false
            },
            new()
            {
                CourseCode = "CS301-PRAC-01",
                StartTime = nextDay.AddDays(3).AddHours(14),
                EndTime = nextDay.AddDays(3).AddHours(16),
                NotificationSent = false
            },
            new()
            {
                CourseCode = "CS401-LEC-01",
                StartTime = nextDay.AddDays(4).AddHours(8),
                EndTime = nextDay.AddDays(4).AddHours(9),
                NotificationSent = false
            },
            new()
            {
                CourseCode = "CS401-PROJ-01",
                StartTime = nextDay.AddDays(4).AddHours(10),
                EndTime = nextDay.AddDays(4).AddHours(13),
                NotificationSent = false
            },
            new()
            {
                CourseCode = "MATH101-LEC-01",
                StartTime = nextDay.AddDays(5).AddHours(8),
                EndTime = nextDay.AddDays(5).AddHours(10),
                NotificationSent = false
            },
            new()
            {
                CourseCode = "MATH101-PRAC-01",
                StartTime = nextDay.AddDays(5).AddHours(10),
                EndTime = nextDay.AddDays(5).AddHours(12),
                NotificationSent = false
            },
            new()
            {
                CourseCode = "PHYS101-LEC-01",
                StartTime = nextDay.AddDays(6).AddHours(11),
                EndTime = nextDay.AddDays(6).AddHours(13),
                NotificationSent = false
            },
            new()
            {
                CourseCode = "ENG101-LEC-01",
                StartTime = nextDay.AddDays(6).AddHours(14),
                EndTime = nextDay.AddDays(6).AddHours(15),
                NotificationSent = false
            }
        };

        await context.CourseSchedules.AddRangeAsync(schedules, cancellationToken);

        var notifications = new List<NotificationEntity>
        {
            new()
            {
                UserId = student1Id,
                CourseId = courses.Single(c => c.CourseCode == "CS101-LEC-01").Id,
                Message = "Reminder: CS101 Lecture begins in 30 minutes.",
                CreatedAt = DateTime.Now.AddMinutes(-30)
            },
            new()
            {
                UserId = student2Id,
                CourseId = courses.Single(c => c.CourseCode == "CS201-LEC-01").Id,
                Message = "Reminder: CS201 Lecture begins in 30 minutes.",
                CreatedAt = DateTime.Now.AddMinutes(-30)
            },
            new()
            {
                UserId = teacher1Id,
                CourseId = courses.Single(c => c.CourseCode == "CS101-LAB-01").Id,
                Message = "Reminder: CS101 Lab session begins in 30 minutes.",
                CreatedAt = DateTime.Now.AddMinutes(-30)
            },
            new()
            {
                UserId = student3Id,
                CourseId = courses.Single(c => c.CourseCode == "MATH101-LEC-01").Id,
                Message = "Reminder: MATH101 Lecture begins in 30 minutes.",
                CreatedAt = DateTime.Now.AddMinutes(-30)
            },
            new()
            {
                UserId = teacher2Id,
                CourseId = courses.Single(c => c.CourseCode == "CS301-LEC-01").Id,
                Message = "Reminder: CS301 Lecture begins in 30 minutes.",
                CreatedAt = DateTime.Now.AddMinutes(-30)
            },
            new()
            {
                UserId = student4Id,
                CourseId = courses.Single(c => c.CourseCode == "ENG101-LEC-01").Id,
                Message = "Reminder: ENG101 Lecture begins in 30 minutes.",
                CreatedAt = DateTime.Now
            }
        };

        await context.Notifications.AddRangeAsync(notifications, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);

        logger.LogInformation("Database seed completed successfully.");
    }
}