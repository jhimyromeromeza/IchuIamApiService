namespace IamServiceApi.IAM.Infrastructure.Messaging.Events;

public record UserRegisteredEvent(
    int UserId
    );