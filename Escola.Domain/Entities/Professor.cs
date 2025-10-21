using System;

namespace Escola.Domain.Entities
{
	public class Professor
	{
		public int Id { get; set; }
		public string Nome { get; set; } = null!;
		public DateTime? LastImportAt { get; set; }
	}
}