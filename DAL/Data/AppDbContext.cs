using Microsoft.EntityFrameworkCore;
using DAL.Models;

namespace DAL.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(
            DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Student> students { get; set; }

        public DbSet<Course> courses { get; set; }

        public DbSet<Semester> semesters { get; set; }

        public DbSet<Registration> registrations { get; set; }
    }
}