using Microsoft.EntityFrameworkCore;

namespace YouTestApp.Models
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        { }

        public DbSet<Test> Tests { get; set; }
        public DbSet<Question> Questions { get; set; }
        public DbSet<Answer> Answers { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<ResultRule> ResultRules { get; set; }
        public DbSet<UserResult> UserResults { get; set; }
    }
}
