using Adapter_Equifax.Application.DTOs;

namespace Adapter_Equifax.Application.Interfaces;

public interface IEquifaxHttpService
{
    Task<EquifaxApiResponse?> ExecuteDecisionOrchestrationAsync(EquifaxApiRequest request, CancellationToken cancellationToken = default);
}
