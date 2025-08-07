using Microsoft.AspNetCore.Mvc;
using ModelBidingEx.Models;

namespace ModelBidingEx.Controllers
{
	public class HomeController : Controller
	{
		public IActionResult Index()
		{
			return View();
		}

		[HttpGet]
		public IActionResult Create()
		{
			return View();
		}

		[HttpPost]
		public IActionResult Create(Emp rec)
		{
			return View();
		}
	}
}
