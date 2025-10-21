using Escola.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Escola.Domain.Interfaces
{
	public interface IProfessorRepository
	{
		Task<IEnumerable<Professor>> GetAllAsync();
		Task<Professor?> GetByIdAsync(int id);
		Task AddAsync(Professor professor);
		Task UpdateAsync(Professor professor);
	}
}