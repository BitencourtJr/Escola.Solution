using Escola.Domain.Entities;
using Escola.Domain.Interfaces;
using Microsoft.Extensions.Configuration;
using System.Globalization;

namespace Escola.Application.Services
{
	public class AlunoService
	{
		private readonly IAlunoRepository _alunoRepo;
		private readonly IProfessorRepository _profRepo;
		private readonly int _importLockSeconds;
		private readonly CultureInfo _ptBr = CultureInfo.GetCultureInfo("pt-BR");

		public AlunoService(IAlunoRepository alunoRepo, IProfessorRepository profRepo, IConfiguration configuration)
		{
			_alunoRepo = alunoRepo;
			_profRepo = profRepo;
			_importLockSeconds = configuration.GetValue<int>("ImportLockSeconds", 300);
		}

		public Task<IEnumerable<Aluno>> GetByProfessorAsync(int professorId) => _alunoRepo.GetByProfessorAsync(professorId);

		public async Task<(bool Success, string? Error)> ImportFromLinesAsync(int professorId, IEnumerable<string> lines)
		{
			// 1) Valida professor e bloqueio de import
			var (professor, lockError) = await ValidateProfessorAndLockAsync(professorId);
			if (professor == null) return (false, lockError);

			// 2) Carrega alunos existentes para checagem de duplicatas
			var existing = (await GetExistingAlunosAsync(professorId)).ToList();

			// 3) Faz parsing/validação das linhas e checa duplicatas
			var (alunosToAdd, parseErrors) = ParseLines(lines, professorId, existing);

			if (parseErrors.Any())
				return (false, string.Join(" | ", parseErrors));

			if (!alunosToAdd.Any())
				return (false, "Nenhum aluno novo para importar (todos já existem ou arquivo vazio).");

			// 4) Persiste e atualiza o LastImportAt
			await _alunoRepo.AddRangeAsync(alunosToAdd);
			await UpdateProfessorLastImportAsync(professor);

			return (true, null);
		}

		public async Task<(bool Success, string? Error)> DeleteAlunoAsync(int alunoId)
		{
			var aluno = await _alunoRepo.GetByIdAsync(alunoId);
			if (aluno == null) return (false, "Aluno não encontrado.");
			await _alunoRepo.DeleteAsync(aluno);
			return (true, null);
		}

		public Task AddAlunoAsync(Aluno aluno) => _alunoRepo.AddAsync(aluno);

		// ---------- Métodos privados ----------

		private async Task<(Professor? Professor, string? Error)> ValidateProfessorAndLockAsync(int professorId)
		{
			var professor = await _profRepo.GetByIdAsync(professorId);
			if (professor == null) return (null, "Professor não encontrado.");

			if (professor.LastImportAt.HasValue)
			{
				var elapsed = DateTime.UtcNow - professor.LastImportAt.Value;
				if (elapsed.TotalSeconds < _importLockSeconds)
					return (null, $"Importação bloqueada. Aguarde {(int)(_importLockSeconds - elapsed.TotalSeconds)} segundos.");
			}

			return (professor, null);
		}

		private Task<IEnumerable<Aluno>> GetExistingAlunosAsync(int professorId)
		{
			return _alunoRepo.GetByProfessorAsync(professorId);
		}

		private (List<Aluno> Alunos, List<string> Errors) ParseLines(IEnumerable<string> lines, int professorId, List<Aluno> existing)
		{
			var alunos = new List<Aluno>();
			var errors = new List<string>();

			int lineNo = 0;
			foreach (var raw in lines)
			{
				lineNo++;
				if (string.IsNullOrWhiteSpace(raw)) continue;

				if (!TryParseLine(raw, professorId, lineNo, out var aluno, out var error))
				{
					errors.Add(error!);
					continue;
				}

				if (IsDuplicate(aluno, existing) || IsDuplicate(aluno, alunos))
				{
					// Ignora duplicata (já existe no banco ou repetida no próprio arquivo)
					continue;
				}

				alunos.Add(aluno);
			}

			return (alunos, errors);
		}

		private bool TryParseLine(string raw, int professorId, int lineNo, out Aluno? aluno, out string? error)
		{
			aluno = null;
			error = null;

			var parts = raw.Split(new[] { "||" }, StringSplitOptions.None);
			if (parts.Length != 3)
			{
				error = $"Linha {lineNo}: formato inválido.";
				return false;
			}

			var nome = parts[0].Trim();
			if (string.IsNullOrEmpty(nome))
			{
				error = $"Linha {lineNo}: nome vazio.";
				return false;
			}

			// Mensalidade: aceita vírgula ou ponto
			var mensalidadeRaw = parts[1].Trim();
			if (!decimal.TryParse(mensalidadeRaw.Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out var mensalidade))
			{
				if (!decimal.TryParse(mensalidadeRaw, NumberStyles.Any, _ptBr, out mensalidade))
				{
					error = $"Linha {lineNo}: mensalidade inválida.";
					return false;
				}
			}

			// Data no formato dd/MM/yyyy
			var dataRaw = parts[2].Trim();
			if (!DateTime.TryParseExact(dataRaw, "dd/MM/yyyy", _ptBr, DateTimeStyles.None, out var dataVenc))
			{
				error = $"Linha {lineNo}: data inválida (use DD/MM/AAAA).";
				return false;
			}

			aluno = new Aluno
			{
				Nome = nome,
				Mensalidade = mensalidade,
				DataVencimento = dataVenc,
				ProfessorId = professorId
			};

			return true;
		}

		private bool IsDuplicate(Aluno candidate, IEnumerable<Aluno> collection)
		{
			// Critério simples: mesmo nome (ignora case) e mesma data de vencimento
			return collection.Any(e =>
				string.Equals(e.Nome?.Trim(), candidate.Nome?.Trim(), StringComparison.OrdinalIgnoreCase)
				&& e.DataVencimento.Date == candidate.DataVencimento.Date
			);
		}

		private async Task UpdateProfessorLastImportAsync(Professor professor)
		{
			professor.LastImportAt = DateTime.UtcNow;
			await _profRepo.UpdateAsync(professor);
		}
	}
}