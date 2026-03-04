using System.Collections.Generic;
using System.Threading.Tasks;

namespace Repository.Interfaces
{
    /// <summary>
    /// Generic interface for async CRUD operations.
    /// Designed to work with IDapperHelper.
    /// </summary>
    /// <typeparam name="T">Entity type (must be a reference type).</typeparam>
    public interface IGenericRepository<T> where T : class
    {
        Task<IEnumerable<T>> GetAllAsync();

        /// <summary>Returns the entity matching the given id, or null if not found.</summary>
        Task<T?> GetByIdAsync(object id);

        /// <summary>Inserts an entity. Returns the number of affected rows.</summary>
        Task<int> AddAsync(T entity);

        /// <summary>Updates an entity. Returns the number of affected rows.</summary>
        Task<int> UpdateAsync(T entity);

        /// <summary>Deletes an entity by id. Returns the number of affected rows.</summary>
        Task<int> DeleteAsync(object id);
    }
}
