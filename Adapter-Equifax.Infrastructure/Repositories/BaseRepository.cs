using Adapter_Equifax.Infrastructure.Data;

namespace Adapter_Equifax.Infrastructure.Repositories;

public abstract class BaseRepository
{
    protected readonly IDbConnectionFactory ConnectionFactory;

    protected BaseRepository(IDbConnectionFactory connectionFactory)
    {
        ConnectionFactory = connectionFactory;
    }
}
