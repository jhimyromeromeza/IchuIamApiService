using IamServiceApi.IAM.Domain.Model.Aggregates;
using IamServiceApi.IAM.Domain.Model.Queries;
using IamServiceApi.IAM.Domain.Repositories;
using IamServiceApi.IAM.Domain.Services.Queries;

namespace IamServiceApi.IAM.Application.Internal.Queries;

public class UserQueryService(
    IUserRepository userRepository
    ): IUserQueryService
{
    public async Task<User?> Handle(GetUserByIdQuery query)
    {
        return await userRepository.FindByIdAsync(query.Id);
    }
}