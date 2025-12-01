using Microsoft.AspNetCore.Mvc;

namespace Mock.FastPay.API.Controllers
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
