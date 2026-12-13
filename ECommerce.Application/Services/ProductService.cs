using ECommerce.Application.Common;
using ECommerce.Application.Common;
using ECommerce.Application.Common.Settings;
using ECommerce.Application.Contracts;
using ECommerce.Application.DTOs.Products;
using ECommerce.Application.Mapping;
using ECommerce.Application.Specifications;
using ECommerce.Domain.Contracts;
using Microsoft.Extensions.Options;
using Microsoft.VisualBasic.FileIO;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerce.Application.Services
{
    internal class ProductService(IUnitOfWork unitOfWork,IOptions<UrlSettings> ulrOptions) : IProductService
    {
        private readonly string _baseUrl = ulrOptions.Value.BaseUrl;
        public async Task<Result<PaginatedResult<ProductDto>>> GetAllProductsAsync(ProductQueryParams queryParams , CancellationToken ct = default)
        {
            var spec = new ProductWithTypeAndBrandSpec(queryParams);
            var products = await unitOfWork.Products.GetAllAsync(spec, ct);
            var data = products.ToProductDto(_baseUrl);
            var countSpec = new ProductCountSpecifications(queryParams);
            var countOfAllProducts = await unitOfWork.Products.CountAsync(countSpec);
            var result = new PaginatedResult<ProductDto>(queryParams.PageIndex, queryParams.PageSize, countOfAllProducts, data);
            return Result<PaginatedResult<ProductDto>>.Ok(result);

        }
        public async Task<Result<ProductDto>> GetProductByIdAsync(int id, CancellationToken ct = default)
        {
            var spec = new ProductWithTypeAndBrandSpec(id);
            if (id <= 0)
                return Error.Validation("Product.InvalidId", "Product ID must be greater than zero.");
            var product = await unitOfWork.Products.GetByIdAsync(spec, ct);
            if (product is null)
                return Error.NotFound("Product.NotFound", $"Product with id {id} is not found.");
            return product.ToProductDto(_baseUrl);
        }

        public async Task<Result<IReadOnlyList<BrandDto>>> GetAllBrandsAsync(CancellationToken ct = default)
        {
            var brands = await unitOfWork.Brands.GetAllAsync(ct);
            return Result<IReadOnlyList<BrandDto>>.Ok( brands.ToBrandDto());
        }

    
        public async Task<Result<IReadOnlyList<TypeDto>>> GetAllTypesAsync(CancellationToken ct = default)
        {
            var types = await unitOfWork.Types.GetAllAsync(ct);
            return Result<IReadOnlyList<TypeDto>>.Ok(types.ToTypeDto());
        }

        
    }
}
