using ECommerce.Application.Common;
using ECommerce.Domain.Entities.Products;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerce.Application.Specifications
{
    internal class ProductCountSpecifications:BaseSpecification<Product,int>
    {
        public ProductCountSpecifications(ProductQueryParams queryParams)
            :base(p => (!queryParams.brandId.HasValue || p.BrandId == queryParams.brandId.Value)
            && (!queryParams.typeId.HasValue || p.TypeId == queryParams.typeId.Value)
            && (string.IsNullOrWhiteSpace(queryParams.SearchValue) || p.Name.ToLower().Contains(queryParams.SearchValue.ToLower())))
        {
            
        }
    }
}
