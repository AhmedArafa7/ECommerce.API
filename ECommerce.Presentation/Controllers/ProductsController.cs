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
    public class ProductsController : ControllerBase
    {
        private readonly IProductService _productService;

        public ProductsController(IProductService productService)
        {
            _productService=productService;
        } // register

        #region Get all Products

        [HttpGet]
        [RedisCache]
        // BaseUrl/api/Products/
        public async Task<ActionResult<PaginatedResult<ProductDTO>>> GetAll([FromQuery]ProductQueryParams QueryParams)
        {
            var Products = await _productService.GetAllProductsAsync(QueryParams);
            return Ok(Products);
        }
        #endregion

        #region Get Product by id

        [HttpGet("{id}")]
        // BaseUrl/api/Products/1
        public async Task<ActionResult<ProductDTO>> GetProductById(int id)
        {
            var Product = await _productService.GetProductByIdAsync(id);
            return Ok(Product);
        }
        #endregion

        #region Get all Brands

        [HttpGet("brands")]
        // BaseUrl/api/Products/brands
        public async Task<ActionResult<IEnumerable<ProductDTO>>> GetAllBrands()
        {
            var Brands = await _productService.GetAllBrendsAsync();
            return Ok(Brands);
        }
        #endregion

        #region Get all Types

        [HttpGet("types")]
        // BaseUrl/api/Products/types
        public async Task<ActionResult<IEnumerable<ProductDTO>>> GetAllTypes()
        {
            var Types = await _productService.GetAllTypesAsync();
            return Ok(Types);
        }
        #endregion
    }
}
