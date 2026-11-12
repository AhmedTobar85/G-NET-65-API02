using ECommerceProject.Application.Common;
using ECommerceProject.Application.Contracts;
using ECommerceProject.Application.DTOs.Products;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ECommerceProject.Api.Controllers
{

    public class ProductsController(IProductService service) : ApiBaseController
    {
        [HttpGet]
        public async Task<ActionResult<IReadOnlyList<ProductDto>>>GetAllProducts(CancellationToken ct)
        {
            var result = await service.GetAllProductsAsync(ct);
            return ToActionResult(result);
        }
        [HttpGet("{id}")]
  
        [ProducesResponseType(typeof(ProblemDetails),StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ProductDto>>GetProduct(int id,CancellationToken ct)
        {
            var result = await service.GetProductByIdAsync(id,ct);
           
            return ToActionResult(result);
        }
        [HttpGet("brands")]
        public async Task<ActionResult<IReadOnlyList<BrandDto>>>GetAllBrands(CancellationToken ct)
        {
            var result = await service.GetAllBrandsAsync();
            return ToActionResult(result);
        }
        [HttpGet("types")]
        public async Task<ActionResult<IReadOnlyList<TypeDto>>> GetAllTypes(CancellationToken ct)
        {
            var result = await service.GetAllTypesAsync();
            return ToActionResult(result);
        }
    }
}
