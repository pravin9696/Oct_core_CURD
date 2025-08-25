using Microsoft.EntityFrameworkCore;
namespace Oct_core_CURD.Models
{
    public class StudentDBContext:DbContext
    {
        public StudentDBContext(DbContextOptions<StudentDBContext> options):base(options)
        {

        }
        public DbSet<Student>tblStudents { get; set; }

    }
}
