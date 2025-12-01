using Microsoft.AspNetCore.Mvc;
using Mock.SecurePay.API.DTOs;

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
				transactionId = "SP-19283",
				Result = "success",
			});
		}
	}
}
