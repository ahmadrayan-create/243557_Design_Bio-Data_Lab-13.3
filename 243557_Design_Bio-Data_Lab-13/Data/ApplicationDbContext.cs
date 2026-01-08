using Microsoft.EntityFrameworkCore;
using _243557_Design_Bio_Data_Lab_13.Models;

namespace _243557_Design_Bio_Data_Lab_13.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        //This creates a 'Students' table in my database
        public DbSet<Student> Students { get; set; }
    }
}