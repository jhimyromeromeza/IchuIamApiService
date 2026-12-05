using IamServiceApi.IAM.Application.Internal.OutboundServices;
//using IamServiceApi.Subscriptions.Interfaces.ACL;

namespace IamServiceApi.IAM.Infrastructure.Subscriptions.Services;

public class SubscriptionService(
    //ISubscriptionsContextFacade subscriptionsContextFacade
    ): ISubscriptionService
{
    public async Task<bool> CreateSubscription(int userId, int? planId, DateOnly startDate, DateOnly endDate, string status)
    {

        return false;
        //var subscription = await subscriptionsContextFacade.CreateSubscription(userId, planId, startDate, endDate, status);
        //return subscription is not null;
    }
}