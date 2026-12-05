using Microsoft.EntityFrameworkCore;
using IamServiceApi.IAM.Domain.Model.Aggregates;
using IamServiceApi.IAM.Domain.Repositories;
using IamServiceApi.Shared.Infrastructure.Persistence.EFC.Configuration;
using IamServiceApi.Shared.Infrastructure.Persistence.EFC.Repositories;

namespace IamServiceApi.IAM.Infrastructure.Persistence.EFC.Repositories;

public class UserRepository(AppDbContext context): BaseRepository<User>(context) ,IUserRepository
{
    public async Task<User?> FindByEmailAsync(string email)
    {
        return await Context.Set<User>().FirstOrDefaultAsync(user => user.Email.Equals(email));
    }

    public bool ExistsByEmail(string email)
    {
        return Context.Set<User>().Any(user => user.Email.Equals(email));
    }
}