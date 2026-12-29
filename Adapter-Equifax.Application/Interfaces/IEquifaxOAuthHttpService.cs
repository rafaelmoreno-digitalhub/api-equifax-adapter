using Adapter_Equifax.Application.DTOs;

namespace Adapter_Equifax.Application.Interfaces;

public interface IEquifaxOAuthHttpService
{
    Task<EquifaxTokenResponse?> GetTokenAsync(EquifaxTokenRequest request, string authHeader, CancellationToken cancellationToken = default);
}
