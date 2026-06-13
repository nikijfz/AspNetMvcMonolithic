using AspNetMvcMonolithic.Models.DomainModels.ProductAggrigates;

namespace AspNetMvcMonolithic.Models.Services.Contracts
{
    public interface IProductRepository
    {
        Task Insert(Product product);
        Task Update(Product product);
        Task Delete(Product product);
        Task<IEnumerable<Product>> SelectAll();
        Task<Product> SelectById(Guid id);
    }
}
