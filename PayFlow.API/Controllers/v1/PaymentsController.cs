using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PayFlow.Application.DTOs;
using PayFlow.Application.Interfaces;
using PayFlow.Model;
using System.Security.Claims;

namespace PayFlow.API.Controllers.v1
{
	[ApiController]
	[Route("v1/[controller]")]
	public class PaymentsController : Controller
	{
		private readonly IPaymentService _paymentService;

		public PaymentsController(IPaymentService paymentService)
		{
			_paymentService = paymentService;
		}

		[HttpPost]
		[Route("")]
		public async Task<IActionResult> ProcessPayment([FromBody] PaymentRequest paymentRequest, CancellationToken cancellationToken)
		{
			try
			{
				ClientInfo clientInfo = GetClientFromRequest();

				var result =	await _paymentService.ProcessAsync(paymentRequest.Amount, paymentRequest.Currency, cancellationToken);
				return Ok(result);
			}
			catch (ArgumentException argEx)
			{
				return BadRequest(new { error = argEx.Message });
			}
			catch (ApplicationException appEx)
			{
				return StatusCode(502, new { error = appEx.Message });
			}
			catch (Exception ex)
			{
				return StatusCode(500, new { error = "An unexpected error occurred." });
			}


		}

		private ClientInfo GetClientFromRequest()
		{
			return new ClientInfo(
				clientId: User.FindFirst(ClaimTypes.NameIdentifier)?.Value,
				email: User.FindFirst("email")?.Value,
				referenceCode: User.FindFirst("reference_code")?.Value
			);
		}
	}
}
