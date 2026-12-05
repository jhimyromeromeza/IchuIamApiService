namespace IamServiceApi.IAM.Application.Internal.OutboundServices;

public interface ISubscriptionService
{
    Task<bool> CreateSubscription(int userId, int? planId, DateOnly startDate, DateOnly endDate, string status);
}