using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;

namespace Repository.Interfaces
{
    public interface IDapperHelper
    {
        IDbConnection GetConnection();

        Task<IEnumerable<T>> QueryAsync<T>(string sql, object? parameters = null);

        Task<T?> QueryFirstOrDefaultAsync<T>(string sql, object? parameters = null);

        Task<int> ExecuteAsync(string sql, object? parameters = null);
    }
}
