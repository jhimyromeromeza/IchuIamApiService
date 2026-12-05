using IamServiceApi.IAM.Domain.Model.Aggregates;
using IamServiceApi.IAM.Interfaces.Rest.Resources;

namespace IamServiceApi.IAM.Interfaces.Rest.Transform;

public static class AuthenticatedUserResourceFromEntityAssembler
{
    public static AuthenticatedUserResource ToResourceFromEntity(User user, string token)
    {
        return new AuthenticatedUserResource(user.Id, user.Email, token);
    }
}