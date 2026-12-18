using CSharpPack0506.DataLayer.Models;
using Microsoft.EntityFrameworkCore;

namespace CSharpPack0506.DataLayer.DbContexts;

public class AppDbContext : DbContext
{
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer(
            "Data Source=.;Database=CSharpPack0506DB_CodeFirstApproach;Integrated Security=True;Persist Security Info=False;Pooling=False;MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=True;Application Name=&quot;CSharpPack0506.MyWinFormsApp&quot;");
    }

    public DbSet<Course> Courses { get; set; }
    public DbSet<Master> Masters { get; set; }
    public DbSet<StudentTerm> StudentTerms { get; set; }
    public DbSet<Student> Students { get; set; }
    public DbSet<Term> Terms { get; set; }
}
