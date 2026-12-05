using IamServiceApi.IAM.Domain.Model.Aggregates;
using IamServiceApi.IAM.Domain.Model.Queries;

namespace IamServiceApi.IAM.Domain.Services.Queries;

public interface IUserQueryService
{
    Task<User?> Handle(GetUserByIdQuery query);
}