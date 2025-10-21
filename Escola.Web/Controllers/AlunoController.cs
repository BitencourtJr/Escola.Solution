using Escola.Application.Services;
using Escola.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace Escola.Web.Controllers
{
	public class AlunoController : Controller
	{
		private readonly AlunoService _service;
		private readonly ProfessorService _profService;

		public AlunoController(AlunoService service, ProfessorService profService)
		{
			_service = service;
			_profService = profService;
		}

		// Lista de alunos por professor
		public async Task<IActionResult> Index(int professorId)
		{
			var professor = await _profService.GetByIdAsync(professorId);
			if (professor == null) return NotFound();

			ViewBag.Professor = professor;
			var alunos = await _service.GetByProfessorAsync(professorId);
			return View(alunos);
		}

		[HttpPost]
		public async Task<IActionResult> Delete(int id)
		{
			var result = await _service.DeleteAlunoAsync(id);
			if (!result.Success) return Json(new { success = false, error = result.Error });
			return Json(new { success = true });
		}

		[HttpPost]
		public async Task<IActionResult> Import(int professorId)
		{
			var file = Request.Form.Files.FirstOrDefault();
			if (file == null) return Json(new { success = false, error = "Arquivo não encontrado." });

			using var sr = new StreamReader(file.OpenReadStream());
			var lines = new System.Collections.Generic.List<string>();
			while (!sr.EndOfStream)
			{
				lines.Add(await sr.ReadLineAsync() ?? "");
			}

			var result = await _service.ImportFromLinesAsync(professorId, lines);
			if (!result.Success) return Json(new { success = false, error = result.Error });
			return Json(new { success = true });
		}
	}
}