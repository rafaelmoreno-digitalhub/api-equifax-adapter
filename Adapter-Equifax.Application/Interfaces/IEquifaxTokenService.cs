namespace Adapter_Equifax.Application.Interfaces;

public interface IEquifaxTokenService
{
    Task<string> GetAccessTokenAsync(CancellationToken cancellationToken = default);
}
