using AspNetMvcMonolithic.Models.DomainModels.ProductAggrigates;
using AspNetMvcMonolithic.Models.Services.Contracts;
using Microsoft.EntityFrameworkCore;

namespace AspNetMvcMonolithic.Models.Services.Repositories
{
    public class ProductRepository : IProductRepository
    {
        #region [- Private Fields() -]
        private readonly ProjectDbContext _context;
        #endregion

        #region [- Ctor() -]
        public ProductRepository(ProjectDbContext context)
        {
            _context = context;
        }
        #endregion

        #region [- Insert() -]
        public Task Insert(Product product)
        {
            try
            {
                _context.Add(product);
                return _context.SaveChangesAsync();
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region [- Update() -]
        public async Task Update(Product product)
        {
            try
            {
                _context.Product.Update(product);
                await _context.SaveChangesAsync();
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region [- Delete() -]
        public async Task Delete(Product product)
        {
            try
            {
                //  var product = await _context.Product.FirstOrDefaultAsync(x => x.Id == id);
                if (product != null)
                {
                    _context.Remove(product);
                    await _context.SaveChangesAsync();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        #endregion

        #region [- Select() -]

        #region [- SelectAll() -]
        public async Task<IEnumerable<Product>> SelectAll()
        {
            try
            {
                return await _context.Product.ToListAsync();
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region [- SelectById() -]
        public async Task<Product> SelectById(Guid id)
        {
            try
            {
                return await _context.Product.FirstAsync(p => p.Id == id);

            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion 

        #endregion
    }
}
