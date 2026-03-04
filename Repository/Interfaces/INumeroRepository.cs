using System.Collections.Generic;
using System.Threading.Tasks;
using Repository.Modelos;

namespace Repository.Interfaces
{
    /// <summary>
    /// Specific repository interface for the Numero entity.
    /// Extends IGenericRepository with domain-specific query methods.
    /// </summary>
    public interface INumeroRepository : IGenericRepository<Numero>
    {
        /// <summary>Finds all entries whose Roman numeral matches the given LIKE pattern.</summary>
        Task<IEnumerable<Numero>> FindByRomanoAsync(string romanoPattern);

        /// <summary>Returns true if an entry with the given Arabic number exists.</summary>
        Task<bool> ExistsAsync(int arabigo);
    }
}
