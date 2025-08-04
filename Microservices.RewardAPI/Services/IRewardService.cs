

using Microservices.RewardAPI.Message;

namespace Microservices.RewardAPI.Services
{
    public interface IRewardService
    {
        Task UpdateRewards(RewardsMessage rewardsMessage);
    }
}
