using Microsoft.AspNetCore.Mvc;
using Mock.FastPay.API.DTOs;

namespace Mock.FastPay.API.Controllers
{
	[ApiController]
	[Route("v1/[controller]")]
	public class PaymentsController : Controller
	{
		[HttpPost]
		[Route("")]
		public IActionResult ProcessPayment([FromBody] PaymentRequest paymentRequest)
		{
			return Ok(new PaymentResponse()
			{
				Id = "FP-884512",
				Status = "approved",
				StatusDetail = "The payment has been approved successfully."
			});
		}
	}
}
