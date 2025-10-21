using Escola.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Escola.Domain.Interfaces
{
	public interface IAlunoRepository
	{
		Task<IEnumerable<Aluno>> GetByProfessorAsync(int professorId);
		Task AddRangeAsync(IEnumerable<Aluno> alunos);
		Task AddAsync(Aluno aluno);
		Task<Aluno?> GetByIdAsync(int id);
		Task DeleteAsync(Aluno aluno);
	}
}