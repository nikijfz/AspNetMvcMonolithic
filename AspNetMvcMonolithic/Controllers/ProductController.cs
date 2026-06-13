using AspNetMvcMonolithic.ApplicationServices.Dtos.ProductDtos;
using AspNetMvcMonolithic.ApplicationServices.Services.Contracts;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AspNetMvcMonolithic.Controllers
{
    public class ProductController : Controller
    {
        #region [- Private Fields() -]
        private readonly IProductApplicationService _productApplicationService;
        #endregion

        #region [- Ctor() -]
        public ProductController(IProductApplicationService productApplicationService)
        {
            _productApplicationService = productApplicationService;
        }
        #endregion

        #region [- PostAsync() -]

        #region [- Get -]
        public IActionResult Create()
        {
            return View();
        }
        #endregion

        #region [- Post -]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(PostProductDto postProductDto)
        {
            if (ModelState.IsValid)
            {
                await _productApplicationService.PostAsync(postProductDto);
                return RedirectToAction(nameof(Index));
            }
            return View(postProductDto);
        }
        #endregion

        #endregion

        #region [- PutAsync() -]

        #region [- Get -]
        public async Task<IActionResult> Edit(Guid id)
        {
            if (id == Guid.Empty)
            {
                return NotFound();
            }
            var product = await _productApplicationService.GetProductById(id);
            if (product == null)
            {
                return NotFound();
            }
            var putProductDto = new PutProductDto()
            {
                Id = product.Id,
                ProductName = product.ProductName,
                ProductDescription = product.ProductDescription,
                UnitPrice = product.UnitPrice,
            };
            return View(putProductDto);
        }
        #endregion

        #region [- Post -]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, PutProductDto putProductDto)
        {
            if (id != putProductDto.Id)
            {
                return NotFound();
            }
            if (ModelState.IsValid)
            {
                try
                {
                    await _productApplicationService.PutAsync(putProductDto);
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!await ProductExists(putProductDto.Id))
                    // if (!ProductExists(putProductDto.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(putProductDto);
        }

        private async Task<bool> ProductExists(Guid id)
        {
            var person = await _productApplicationService.GetProductById(id);
            return person != null;
            // return _productApplicationService.Equals(id);
        }
        #endregion

        #endregion

        #region [- Delete() -]

        #region [- Get -]
        [HttpGet]
        public async Task<IActionResult> Delete(Guid id)
        {
            if (id == Guid.Empty)
            {
                return NotFound();
            }

            var productDetail = await _productApplicationService.GetProductById(id);

            if (productDetail == null)
            {
                return NotFound();
            }
            var deleteDto = new DeleteProductDto
            {
                Id = productDetail.Id,
                ProductName = productDetail.ProductName,
                ProductDescription = productDetail.ProductDescription,
                UnitPrice = productDetail.UnitPrice,
            };

            return View(deleteDto);
        }
        #endregion

        #region [- Post -]
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(DeleteProductDto deleteProductDto)
        {
            if (deleteProductDto == null || deleteProductDto.Id == Guid.Empty)
            {
                return NotFound();
            }

            // فراخوانی سرویس برای حذف نهایی
            await _productApplicationService.DeleteAsync(deleteProductDto);

            return RedirectToAction(nameof(Index));
        }
        #endregion

        #endregion

        #region [- GatAll() -]
        //GetAll: Products
        public async Task<IActionResult> Index()
        {
            return View(await _productApplicationService.GetAllProducts());
        }
        #endregion

        #region [- GetById() -]
        public async Task<IActionResult> Details(Guid id)
        {
            if (id == Guid.Empty)
            {
                return NotFound();
            }

            var product = await _productApplicationService.GetProductById(id);
            if (product == null)
            {
                return NotFound();
            }

            return View(product);
        }
        #endregion
    }
}
