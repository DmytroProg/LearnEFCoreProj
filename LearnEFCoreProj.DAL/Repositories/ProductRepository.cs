using LearnEFCoreProj.BLL.Interfaces;
using LearnEFCoreProj.BLL.Models;
using Microsoft.EntityFrameworkCore;

namespace LearnEFCoreProj.DAL.Repositories;

public class ProductRepository : IProductRepository
{
    private readonly DataContext _context;

    public ProductRepository(DataContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Product>> GetAllAsync()
    {
        return await _context.Products.ToArrayAsync();
    }

    public void Add(Product product)
    {
        _context.Add(product);
    }

    public void Update(Product product)
    {
        _context.Update(product);
    }

    public void Remove(Product product)
    {
        _context.Remove(product);
    }
}