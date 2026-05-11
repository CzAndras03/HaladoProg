using HaladoProgBeadando.Data;
using Microsoft.EntityFrameworkCore;

namespace HaladoProgBeadando
{
    public class ApplicationContext(DbContextOptions<ApplicationContext> options) : DbContext(options)
    {
        public DbSet<UserEntity> Users { get; set; }
        public DbSet<CourseEntity> Courses { get; set; }
        public DbSet<SubjectEntity> Subjects { get; set; }
        public DbSet<CourseScheduleEntity> CourseSchedules { get; set; }
        public DbSet<NotificationEntity> Notifications { get; set; }
    }
}
