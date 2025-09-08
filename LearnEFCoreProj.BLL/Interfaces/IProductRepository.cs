using LearnEFCoreProj.BLL.Models;

namespace LearnEFCoreProj.BLL.Interfaces;

public interface IProductRepository
{
    Task<IEnumerable<Product>> GetAllAsync();
    void Add(Product product);
    void Update(Product product);
    void Remove(Product product);
}