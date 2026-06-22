using System.Data;
using Dapper;
using WO_Zadatak.Models;

namespace WO_Zadatak.Data
{
    public sealed class PartnerRepository : IPartnerRepository
    {
        private readonly IDbConnectionFactory _connectionFactory;

        public PartnerRepository(IDbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public async Task<IReadOnlyList<PartnerListItemDto>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            using var connection = await _connectionFactory.CreateOpenConnectionAsync(cancellationToken);
            var command = new CommandDefinition(
                "Partners_GetAll",
                commandType: CommandType.StoredProcedure,
                cancellationToken: cancellationToken);

            var rows = await connection.QueryAsync<PartnerListItemDto>(command);
            return rows.AsList();
        }

        public async Task<PagedResult<PartnerListItemDto>> GetFilteredAndPagedAsync(PartnerListQuery query, CancellationToken cancellationToken = default)
        {
            using var connection = await _connectionFactory.CreateOpenConnectionAsync(cancellationToken);
            var command = new CommandDefinition(
                "Partners_GetFilteredAndPaged",
                new
                {
                    Page = query.PageNumber,
                    Results = query.PageSize,
                    query.Name,
                    query.PartnerNumber,
                    query.CroatianPIN,
                    query.PartnerTypeId
                },
                commandType: CommandType.StoredProcedure,
                cancellationToken: cancellationToken);

            using var multi = await connection.QueryMultipleAsync(command);
            var meta = await multi.ReadSingleAsync<PagedMeta>();
            var rows = (await multi.ReadAsync<PartnerListItemDto>()).AsList();

            return new PagedResult<PartnerListItemDto>
            {
                Items = rows,
                TotalCount = meta.TotalCount,
                PageNumber = meta.Page,
                PageSize = meta.Results
            };
        }

        private sealed record PagedMeta(int TotalCount, int Page, int Results);

        public async Task<PartnerDetailsDto?> GetByIdAsync(int partnerId, CancellationToken cancellationToken = default)
        {
            using var connection = await _connectionFactory.CreateOpenConnectionAsync(cancellationToken);
            var command = new CommandDefinition(
                "Partners_GetById",
                new { PartnerId = partnerId },
                commandType: CommandType.StoredProcedure,
                cancellationToken: cancellationToken);

            return await connection.QuerySingleOrDefaultAsync<PartnerDetailsDto>(command);
        }

        public async Task<PartnerListItemDto?> GetListItemByIdAsync(int partnerId, CancellationToken cancellationToken = default)
        {
            using var connection = await _connectionFactory.CreateOpenConnectionAsync(cancellationToken);
            var command = new CommandDefinition(
                "Partners_GetListItemById",
                new { PartnerId = partnerId },
                commandType: CommandType.StoredProcedure,
                cancellationToken: cancellationToken);

            return await connection.QuerySingleOrDefaultAsync<PartnerListItemDto>(command);
        }
        public async Task<IReadOnlyList<PolicyDto>> GetPoliciesByPartnerIdAsync(int partnerId, CancellationToken cancellationToken = default)
        {
            using var connection = await _connectionFactory.CreateOpenConnectionAsync(cancellationToken);
            var command = new CommandDefinition(
                "Policies_GetByPartnerId",
                new { PartnerId = partnerId },
                commandType: CommandType.StoredProcedure,
                cancellationToken: cancellationToken);

            var rows = await connection.QueryAsync<PolicyDto>(command);
            return rows.AsList();
        }

        public async Task<int> CreateAsync(PartnerDto partner, CancellationToken cancellationToken = default)
        {
            using var connection = await _connectionFactory.CreateOpenConnectionAsync(cancellationToken);
            var command = new CommandDefinition(
                "Partners_Insert",
                new
                {
                    partner.FirstName,
                    partner.LastName,
                    partner.Address,
                    partner.PartnerNumber,
                    partner.CroatianPIN,
                    partner.PartnerTypeId,
                    partner.CreatedByUser,
                    partner.IsForeign,
                    partner.ExternalCode,
                    partner.Gender
                },
                commandType: CommandType.StoredProcedure,
                cancellationToken: cancellationToken);

            return await connection.QuerySingleAsync<int>(command);
        }

        public async Task<int> CreatePolicyAsync(PolicyDto policy, CancellationToken cancellationToken = default)
        {
            using var connection = await _connectionFactory.CreateOpenConnectionAsync(cancellationToken);
            var command = new CommandDefinition(
                "Policies_Insert",
                new
                {
                    policy.PartnerId,
                    policy.PolicyNumber,
                    policy.Amount
                },
                commandType: CommandType.StoredProcedure,
                cancellationToken: cancellationToken);

            return await connection.QuerySingleAsync<int>(command);
        }

        public async Task<IReadOnlyDictionary<string, int>> BulkInsertPartnersAsync(DataTable partners, CancellationToken cancellationToken = default)
        {
            using var connection = await _connectionFactory.CreateOpenConnectionAsync(cancellationToken);
            var command = new CommandDefinition(
                "Partners_BulkInsert",
                new { Partners = partners.AsTableValuedParameter("dbo.PartnerInsertTableType") },
                commandType: CommandType.StoredProcedure,
                cancellationToken: cancellationToken);

            var rows = await connection.QueryAsync(command);

            var map = new Dictionary<string, int>(StringComparer.Ordinal);
            foreach (var row in rows)
            {
                string partnerNumber = ((string)row.PartnerNumber).Trim();
                map[partnerNumber] = (int)row.PartnerId;
            }

            return map;
        }

        public async Task BulkInsertPoliciesAsync(DataTable policies, CancellationToken cancellationToken = default)
        {
            if (policies.Rows.Count == 0)
            {
                return;
            }

            using var connection = await _connectionFactory.CreateOpenConnectionAsync(cancellationToken);
            var command = new CommandDefinition(
                "Policies_BulkInsert",
                new { Policies = policies.AsTableValuedParameter("dbo.PolicyInsertTableType") },
                commandType: CommandType.StoredProcedure,
                cancellationToken: cancellationToken);

            await connection.ExecuteAsync(command);
        }
    }
}
