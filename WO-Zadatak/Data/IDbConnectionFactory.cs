using System.Data;

namespace WO_Zadatak.Data
{
	public interface IDbConnectionFactory
	{
		Task<IDbConnection> CreateOpenConnectionAsync(CancellationToken cancellationToken = default);
	}
}
