using Microsoft.AspNetCore.Mvc;

namespace Mock.SecurePay.API.Controllers
{
	[ApiController]
	[Route("v1/[controller]")]
	public class StatusController : Controller
	{
		[HttpGet]
		[Route("")]
		public IActionResult GetStatus()
		{
			return Ok(new { status = "OK" });
		}
	}
}
