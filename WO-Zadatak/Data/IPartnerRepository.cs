using System.Data;
using WO_Zadatak.Models;

namespace WO_Zadatak.Data
{
    public interface IPartnerRepository
    {
        Task<IReadOnlyList<PartnerListItemDto>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<PagedResult<PartnerListItemDto>> GetFilteredAndPagedAsync(PartnerListQuery query, CancellationToken cancellationToken = default);
        Task<PartnerDetailsDto?> GetByIdAsync(int partnerId, CancellationToken cancellationToken = default);
        Task<PartnerListItemDto?> GetListItemByIdAsync(int partnerId, CancellationToken cancellationToken = default);
        Task<IReadOnlyList<PolicyDto>> GetPoliciesByPartnerIdAsync(int partnerId, CancellationToken cancellationToken = default);
        Task<int> CreateAsync(PartnerDto partner, CancellationToken cancellationToken = default);
        Task<int> CreatePolicyAsync(PolicyDto policy, CancellationToken cancellationToken = default);
        Task<IReadOnlyDictionary<string, int>> BulkInsertPartnersAsync(DataTable partners, CancellationToken cancellationToken = default);
        Task BulkInsertPoliciesAsync(DataTable policies, CancellationToken cancellationToken = default);
    }
}
