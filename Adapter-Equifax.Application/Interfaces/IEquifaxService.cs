using Adapter_Equifax.Application.DTOs;

namespace Adapter_Equifax.Application.Interfaces;

public interface IEquifaxService
{
    Task<EquifaxApiResponse?> ConsultarAsync(ConsultaEquifaxRequest request, CancellationToken cancellationToken = default);
}
