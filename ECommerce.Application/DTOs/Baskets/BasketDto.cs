using ECommerce.Domain.Entities.Baskets;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace ECommerce.Application.DTOs.Baskets
{
    public class BasketDto
    {
        [Required(ErrorMessage = "Basket Id is required.")]
        public string Id { get; set; } = default!;
        public ICollection<BasketItemDto> Items { get; set; } = [];
    }
}
