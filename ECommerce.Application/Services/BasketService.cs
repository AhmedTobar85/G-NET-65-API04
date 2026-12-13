using ECommerce.Application.Common;
using ECommerce.Application.Contracts;
using ECommerce.Application.DTOs.Baskets;
using ECommerce.Application.Mapping;
using ECommerce.Domain.Contracts;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerce.Application.Services
{
    internal class BasketService : IBasketService
    {
        private readonly IBasketRepository _basketRepository;

        public BasketService(IBasketRepository basketRepository)
        {
            _basketRepository = basketRepository;
        }
        public async Task<Result<BasketDto>> CreateOrUpdateBasketAsync(
       BasketDto basketDto,
       TimeSpan? timeToLive = null,
       CancellationToken ct = default)
        {
            var customerBasket = basketDto.ToCustomerBasket();
            var createdOrUpdated = await _basketRepository.CreateOrUpdateBasketAsync(customerBasket, timeToLive, ct);

            if (createdOrUpdated is null)
                return Error.Failure("Basket.CreateFailure", "Could not create or update the basket.");

            return createdOrUpdated.ToBasketDto();
        }
        public async Task<Result<bool>> DeleteBasketAsync(string basketId, CancellationToken ct = default)
        {
            var isDeleted = await _basketRepository.DeleteBasketAsync(basketId, ct);

            if (!isDeleted)
                return Error.Failure("Basket.DeleteFailure", $"Could not delete basket with id '{basketId}'.");

            return true;
        }

        public async Task<Result<BasketDto>> GetBasketAsync(string basketId, CancellationToken ct = default)
        {
            var basket = await _basketRepository.GetBasketAsync(basketId, ct);

            if (basket is null)
                return Error.NotFound("Basket.NotFound", $"Basket with id '{basketId}' was not found.");

            return basket.ToBasketDto();
        }


    }
}
