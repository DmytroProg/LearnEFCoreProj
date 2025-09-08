using LearnEFCoreProj.BLL.Interfaces;
using LearnEFCoreProj.BLL.Models;

namespace LearnEFCoreProj.Services;

public class ProductService
{
    private readonly IProductRepository _repository;
    private readonly IUnitOfWork _unitOfWork;

    public ProductService(IProductRepository repository, 
                          IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<IEnumerable<Product>> GetAllProducts()
    {
        return await _repository.GetAllAsync();
    }

    public async Task AddProductAsync(Product product)
    {
        // validation

        try
        {
            _repository.Add(product);

            // end transaction
            await _unitOfWork.SaveChangesAsync();
        }
        catch (Exception)
        {
            
        }
    }
}