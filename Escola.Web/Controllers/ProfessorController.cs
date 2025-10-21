using Escola.Application.Services;
using Escola.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Escola.Web.Controllers
{
	public class ProfessorController : Controller
	{
		private readonly ProfessorService _service;
		public ProfessorController(ProfessorService service) => _service = service;

		public async Task<IActionResult> Index()
		{
			var list = await _service.GetAllAsync();
			return View(list);
		}

		public IActionResult Create() => View();

		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> Create(Professor model)
		{
			if (!ModelState.IsValid) return View(model);
			await _service.AddAsync(model);
			return RedirectToAction(nameof(Index));
		}
	}
}