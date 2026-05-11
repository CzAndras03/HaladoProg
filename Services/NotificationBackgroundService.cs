using HaladoProgBeadando.Data;
using HaladoProgBeadando.Repositories;

namespace HaladoProgBeadando.Services
{
    public class NotificationBackgroundService : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;

        public NotificationBackgroundService(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                using (var scope = _serviceProvider.CreateScope())
                {
                    var courseScheduleRepo = scope.ServiceProvider.GetRequiredService<CourseScheduleRepository>();
                    var courseRepo = scope.ServiceProvider.GetRequiredService<CourseRepository>();
                    var notificationRepo = scope.ServiceProvider.GetRequiredService<NotificationRepository>();
                    var userRepo = scope.ServiceProvider.GetRequiredService<UserRepository>();

                    var now = DateTime.Now;
                    var targetTime = now.AddMinutes(30);

                    var allSchedules = await courseScheduleRepo.GetAllAsync();
                    var upcomingSchedules = allSchedules
                        .Where(s => s.StartTime > now && s.StartTime <= targetTime && !s.NotificationSent)
                        .ToList();

                    foreach (var schedule in upcomingSchedules)
                    {
                        var allCourses = await courseRepo.GetAllAsync();
                        var course = allCourses.FirstOrDefault(c => c.CourseCode == schedule.CourseCode);
                        if (course != null)
                        {
                            var userIds = course.AssignedStudents?.ToList() ?? new List<long>();
                            if (course.AssignedTeachers != null)
                            {
                                userIds.AddRange(course.AssignedTeachers);
                            }

                            foreach (var userId in userIds)
                            {
                                var notification = new NotificationEntity
                                {
                                    UserId = userId,
                                    CourseId = course.Id,
                                    Message = $"Course {course.SubjectCode}-{course.CourseCode} is starting at {schedule.StartTime}.",
                                    CreatedAt = now
                                };
                                await notificationRepo.CreateAsync(notification);
                            }
                        }

                        schedule.NotificationSent = true;

                        await courseScheduleRepo.UpdateAsync(schedule);
                    }
                }

                await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken);
            }
        }
    }
}
