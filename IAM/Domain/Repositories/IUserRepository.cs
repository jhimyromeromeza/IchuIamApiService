using IamServiceApi.IAM.Domain.Model.Aggregates;
using IamServiceApi.Shared.Domain.Repositories;

namespace IamServiceApi.IAM.Domain.Repositories;

public interface IUserRepository: IBaseRepository<User>
{
    Task<User?> FindByEmailAsync(string email);
    bool ExistsByEmail(string email);
}