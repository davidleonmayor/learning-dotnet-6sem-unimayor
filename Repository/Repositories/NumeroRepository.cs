using System.Collections.Generic;
using System.Threading.Tasks;
using Repository.Interfaces;
using Repository.Modelos;

namespace Repository.Repositories
{
    /// <summary>
    /// Repository for the Numero entity.
    /// Table: 'Numero' | Columns: 'Arabigo' (INT), 'Romano' (TEXT)
    /// </summary>
    public class NumeroRepository : INumeroRepository
    {
        private readonly IDapperHelper _dapper;
        private const string Table = "Numero";

        public NumeroRepository(IDapperHelper dapper)
        {
            _dapper = dapper;
        }

        public async Task<IEnumerable<Numero>> GetAllAsync()
        {
            var sql = $"SELECT Arabigo, Romano FROM {Table}";
            return await _dapper.QueryAsync<Numero>(sql);
        }

        public async Task<Numero?> GetByIdAsync(object id)
        {
            var sql = $"SELECT Arabigo, Romano FROM {Table} WHERE Arabigo = @Id";
            return await _dapper.QueryFirstOrDefaultAsync<Numero>(sql, new { Id = id });
        }

        public async Task<int> AddAsync(Numero entity)
        {
            var sql = $"INSERT INTO {Table} (Arabigo, Romano) VALUES (@Arabigo, @Romano)";
            return await _dapper.ExecuteAsync(sql, entity);
        }

        public async Task<int> UpdateAsync(Numero entity)
        {
            var sql = $"UPDATE {Table} SET Romano = @Romano WHERE Arabigo = @Arabigo";
            return await _dapper.ExecuteAsync(sql, entity);
        }

        public async Task<int> DeleteAsync(object id)
        {
            var sql = $"DELETE FROM {Table} WHERE Arabigo = @Id";
            return await _dapper.ExecuteAsync(sql, new { Id = id });
        }

        // --- INumeroRepository specific methods ---

        public async Task<IEnumerable<Numero>> FindByRomanoAsync(string romanoPattern)
        {
            var sql = $"SELECT Arabigo, Romano FROM {Table} WHERE Romano LIKE @Pattern";
            return await _dapper.QueryAsync<Numero>(sql, new { Pattern = romanoPattern });
        }

        public async Task<bool> ExistsAsync(int arabigo)
        {
            var sql = $"SELECT COUNT(1) FROM {Table} WHERE Arabigo = @Arabigo";
            var count = await _dapper.QueryFirstOrDefaultAsync<int>(sql, new { Arabigo = arabigo });
            return count > 0;
        }
    }
}
