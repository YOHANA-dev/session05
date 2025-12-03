using ECommerce.Presentation.Attributes;
using ECommerce.ServiceAbstraction;
using ECommerce.Shared;
using ECommerce.Shared.DTOS.ProductDtos;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Presentation.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    //   ولازم جوه ال  csproj بتاع ال Presentation اضيف السطر ده عشان اقدر استخدم ال ControllerBase
    //    [Route("api/[controller]")] 



    //<ItemGroup>
    //	<FrameworkReference Include = "Microsoft.AspNetCore.App" />

    //   </ ItemGroup >
    public class ProductController : ControllerBase
    {
        private readonly IProductService _productService;

        public ProductController(IProductService productService)
        {
            _productService = productService;
        } // Register in Class Program.cs

        #region Get All Product
        [HttpGet]
        [RedisCache]
        // BaseUrl/api/Products
        public async Task<ActionResult<PaginatedResult<ProductDTO>>> GetAllProduct([FromQuery]ProductQueryParams queryParams ) 
        {
            var Products = await _productService.GetAllProductAsync(queryParams);
            return Ok (Products);
        }

        #endregion

        #region Get Product By Id
        [HttpGet("{id}")]
        // BaseUrl/api/Products/1
        public async Task<ActionResult<ProductDTO>> GetProductById(int id)
        {
            throw new Exception();
            var product = await _productService.GetProductByIdAsync(id);
                return Ok(product);
            

        }

        #endregion

        #region Get All Brands

        [HttpGet("brands")]
        // BaseUrl/api/Products/brands
        public async Task<ActionResult<IEnumerable<BrandDTO>>> GetAllBrands()
        {
            var brands = await _productService.GetAllBrandsAsync();
            return Ok(brands);
        }

        #endregion

        #region Get All Types
        [HttpGet("types")]
        // BaseUrl/api/Products/types
        public async Task<ActionResult<IEnumerable<TypeDTO>>> GetAllTypes()
        {
           
            var types = await _productService.GetAllTypesAsync();
            return Ok(types);
        }


        #endregion
    }
}

//--> This code defines a ProductController class in an ASP.NET Core Web API application for an e-commerce platform. The controller handles HTTP requests related to products, including retrieving all products, getting a product by its ID, and fetching all product brands and types. It uses dependency injection to access the IProductService, which contains the business logic for managing products. Each action method corresponds to a
//specific endpoint and returns appropriate HTTP responses.