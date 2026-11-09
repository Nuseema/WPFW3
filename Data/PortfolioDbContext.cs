using Microsoft.EntityFrameworkCore;
using WPFW3.Models;

namespace WPFW3.Data;

public class PortfolioDbContext : DbContext
{
    public PortfolioDbContext(
        DbContextOptions<PortfolioDbContext> options)
        : base(options)
    {
    }

    public DbSet<Project> Projects { get; set; }

    public DbSet<BlogPost> BlogPosts { get; set; }
}