

using Microservices.EmailAPI.Models.Dto;

namespace Microservices.EmailAPI.Services
{
    public interface IEmailService
    {
        Task EmailCartAndLog(CartDto cartDto);
        Task RegisterUserEmailAndLog(string email);
        //Task LogOrderPlaced(RewardsMessage rewardsDto);
    }
}
