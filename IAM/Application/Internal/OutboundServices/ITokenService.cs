using IamServiceApi.IAM.Domain.Model.Aggregates;

namespace IamServiceApi.IAM.Application.Internal.OutboundServices;

public interface ITokenService
{
    string GenerateToken(User user);
    Task<int?> ValidateToken(string token);
}