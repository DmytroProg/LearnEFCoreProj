using LearnEFCoreProj.BLL.Interfaces;
using LearnEFCoreProj.BLL.Models;
using Microsoft.EntityFrameworkCore;

namespace LearnEFCoreProj.DAL;

public class DataContext : DbContext, IUnitOfWork
{
    public DataContext(DbContextOptions<DataContext> options) : base(options)
    {
    }
    
    public DbSet<Product> Products { get; set; }
    public async Task SaveChangesAsync()
    {
        await SaveChangesAsync(default);
    }
}