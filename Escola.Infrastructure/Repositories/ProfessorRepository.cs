using Escola.Domain.Entities;
using Escola.Domain.Interfaces;
using Escola.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Escola.Infrastructure.Repositories
{
	public class ProfessorRepository : IProfessorRepository
	{
		private readonly AppDbContext _ctx;
		public ProfessorRepository(AppDbContext ctx) => _ctx = ctx;

		public async Task AddAsync(Professor professor)
		{
			_ctx.Professores.Add(professor);
			await _ctx.SaveChangesAsync();
		}

		public async Task<IEnumerable<Professor>> GetAllAsync()
		{
			return await _ctx.Professores.AsNoTracking().ToListAsync();
		}

		public async Task<Professor?> GetByIdAsync(int id)
		{
			return await _ctx.Professores.FindAsync(id);
		}

		public async Task UpdateAsync(Professor professor)
		{
			_ctx.Professores.Update(professor);
			await _ctx.SaveChangesAsync();
		}
	}
}