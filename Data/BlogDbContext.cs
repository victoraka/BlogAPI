using Microsoft.EntityFrameworkCore;
using SecondAPI.Model;

namespace SecondAPI.Data;

public class BlogDbContext(DbContextOptions<BlogDbContext> options):  DbContext(options)
{
    public DbSet<Post> Posts => Set<Post>();
    
}