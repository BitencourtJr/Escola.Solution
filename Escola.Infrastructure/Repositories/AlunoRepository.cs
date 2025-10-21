using Escola.Domain.Entities;
using Escola.Domain.Interfaces;
using Escola.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Escola.Infrastructure.Repositories
{
	public class AlunoRepository : IAlunoRepository
	{
		private readonly AppDbContext _ctx;
		public AlunoRepository(AppDbContext ctx) => _ctx = ctx;

		public async Task AddAsync(Aluno aluno)
		{
			_ctx.Alunos.Add(aluno);
			await _ctx.SaveChangesAsync();
		}

		public async Task AddRangeAsync(IEnumerable<Aluno> alunos)
		{
			_ctx.Alunos.AddRange(alunos);
			await _ctx.SaveChangesAsync();
		}

		public async Task DeleteAsync(Aluno aluno)
		{
			_ctx.Alunos.Remove(aluno);
			await _ctx.SaveChangesAsync();
		}

		public async Task<Aluno?> GetByIdAsync(int id)
		{
			return await _ctx.Alunos.FindAsync(id);
		}

		public async Task<IEnumerable<Aluno>> GetByProfessorAsync(int professorId)
		{
			return await _ctx.Alunos
				.Where(a => a.ProfessorId == professorId)
				.AsNoTracking()
				.OrderBy(a => a.Nome)
				.ToListAsync();
		}
	}
}