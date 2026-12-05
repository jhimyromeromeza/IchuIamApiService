using IamServiceApi.Shared.Domain.Repositories;
using IamServiceApi.Shared.Infrastructure.Persistence.EFC.Configuration;

namespace IamServiceApi.Shared.Infrastructure.Persistence.EFC.Repositories;

public class UnitOfWork(AppDbContext appDbContext): IUnitOfWork
{
    public async Task CompleteAsync()
    {
        await appDbContext.SaveChangesAsync();
    }
}