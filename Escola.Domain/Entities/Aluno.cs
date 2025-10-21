using System;

namespace Escola.Domain.Entities
{
	public class Aluno
	{
		public int Id { get; set; }
		public string Nome { get; set; } = null!;
		public decimal Mensalidade { get; set; }
		public DateTime DataVencimento { get; set; }

		// FK
		public int ProfessorId { get; set; }
		public Professor? Professor { get; set; }
	}
}