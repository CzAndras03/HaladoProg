using HaladoProgBeadando.Data;

namespace HaladoProgBeadando.Repositories
{
    public class CourseRepository(ApplicationContext context) : BaseRepository<CourseEntity>(context)
    {
    }
}
