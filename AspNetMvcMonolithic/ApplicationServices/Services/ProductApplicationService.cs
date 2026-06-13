using AspNetMvcMonolithic.ApplicationServices.Dtos.ProductDtos;
using AspNetMvcMonolithic.ApplicationServices.Services.Contracts;
using AspNetMvcMonolithic.Models.DomainModels.ProductAggrigates;
using AspNetMvcMonolithic.Models.Services.Contracts;

namespace AspNetMvcMonolithic.ApplicationServices.Services
{
    public class ProductApplicationService : IProductApplicationService
    {
        #region [- Private Fields() -]
        private readonly IProductRepository _productRepository;
        #endregion

        #region [- Ctor() -]
        public ProductApplicationService(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }
        #endregion

        #region [- PostProduct() -]
        public Task PostAsync(PostProductDto postProductDto)
        {
            var product = new Product()
            {
                //   Id = Guid.NewGuid(),
                ProductName = postProductDto.ProductName,
                ProductDescription = postProductDto.ProductDescription,
                UnitPrice = postProductDto.UnitPrice,
            };
            return _productRepository.Insert(product);
        }
        #endregion

        #region [- PutProduct() -]
        public async Task PutAsync(PutProductDto putProductDto)
        {
            var product = await _productRepository.SelectById(putProductDto.Id);
            if (product == null)
            {
                throw new Exception("Product Not Found");
            }
            product.ProductName = putProductDto.ProductName;
            product.ProductDescription = putProductDto.ProductDescription;
            product.UnitPrice = putProductDto.UnitPrice;
            await _productRepository.Update(product);
        }
        #endregion

        #region [- DeleteProduct() -]
        public async Task DeleteAsync(DeleteProductDto deleteProductDto)
        {
            var product = new Product()
            {
                Id = deleteProductDto.Id,
                ProductName = deleteProductDto.ProductName,
                ProductDescription = deleteProductDto.ProductDescription,
                UnitPrice = deleteProductDto.UnitPrice,
            };
            await _productRepository.Delete(product);
        }
        #endregion

        #region [- Get() -]

        #region [- GetAllProducts() -]
        public async Task<List<GetProductDto>> GetAllProducts()
        {
            var products = await Task.FromResult(await _productRepository.SelectAll());
            if (products == null || !products.Any())
            {
                return new List<GetProductDto>();
            }
            var getProductsDto = new List<GetProductDto>();

            foreach (var product in products)
            {
                var GetProductDto = new GetProductDto
                {
                    Id = product.Id,
                    ProductName = product.ProductName,
                    ProductDescription = product.ProductDescription,
                    UnitPrice = product.UnitPrice,
                };
                getProductsDto.Add(GetProductDto);
            }
            return getProductsDto;
        }
        #endregion

        #region [- GetProductById() -]
        public async Task<GetProductDetailDto> GetProductById(Guid id)
        {
            var product = await _productRepository.SelectById(id);
            if (product == null)
            {
                return null;
            }
            var productDetail = new GetProductDetailDto();
            productDetail.Id = product.Id;
            productDetail.ProductName = product.ProductName;
            productDetail.ProductDescription = product.ProductDescription;
            productDetail.UnitPrice = product.UnitPrice;
            return productDetail;
        }
        #endregion 

        #endregion
    }
}
