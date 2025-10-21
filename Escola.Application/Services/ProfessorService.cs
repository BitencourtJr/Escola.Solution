using Escola.Domain.Entities;
using Escola.Domain.Interfaces;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Escola.Application.Services
{
	public class ProfessorService
	{
		private readonly IProfessorRepository _repo;
		public ProfessorService(IProfessorRepository repo) => _repo = repo;

		public Task<IEnumerable<Professor>> GetAllAsync() => _repo.GetAllAsync();

		public Task<Professor?> GetByIdAsync(int id) => _repo.GetByIdAsync(id);

		public Task AddAsync(Professor professor) => _repo.AddAsync(professor);

		public Task UpdateAsync(Professor professor) => _repo.UpdateAsync(professor);
	}
}