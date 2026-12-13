using ECommerce.Application.DTOs.Baskets;
using ECommerce.Domain.Entities.Baskets;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerce.Application.Mapping
{
    public static class BasketMappingExtensions
    {
        // 1. من Entity إلى DTO (عند القراءة من Redis)
        public static BasketDto ToBasketDto(this CustomerBasket basket)
        {
            return new BasketDto
            {
                Id = basket.Id,
                Items = basket.Items.Select(i => i.ToBasketItemDto()).ToList()
            };
        }

        public static BasketItemDto ToBasketItemDto(this BasketItem item)
        {
            return new BasketItemDto
            {
                Id = item.Id,
                ProductName = item.ProductName,
                PictureUrl = item.PictureUrl,
                Price = item.Price,
                Quantity = item.Quantity
            };
        }

        // 2. من DTO إلى Entity (عند الحفظ في Redis)
        public static CustomerBasket ToCustomerBasket(this BasketDto dto)
        {
            return new CustomerBasket
            {
                Id = dto.Id,
                Items = dto.Items.Select(i => i.ToBasketItem()).ToList()
            };
        }

        public static BasketItem ToBasketItem(this BasketItemDto dto)
        {
            return new BasketItem
            {
                Id = dto.Id,
                ProductName = dto.ProductName,
                PictureUrl = dto.PictureUrl ?? string.Empty,
                Price = dto.Price,
                Quantity = dto.Quantity
            };
        }
    }
}
