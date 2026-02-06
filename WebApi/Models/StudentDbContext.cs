using Microsoft.EntityFrameworkCore;

namespace WebApi.Models
{
    public class StudentDbContext:DbContext
    {
        public StudentDbContext(DbContextOptions<StudentDbContext> options):base(options) { }
        public DbSet<Student> Students { get;   set; }

    }
}
