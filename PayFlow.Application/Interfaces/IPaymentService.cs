using PayFlow.Application.DTOs;
using PayFlow.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PayFlow.Application.Interfaces
{
	public interface IPaymentService
	{
		Task<PaymentResponse> ProcessAsync(decimal amount, string currency,  CancellationToken cancellationToken);
	}
}
