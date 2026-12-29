using System.Data;

namespace Adapter_Equifax.Infrastructure.Data;

public interface IDbConnectionFactory
{
    IDbConnection CreateConnection();
}
