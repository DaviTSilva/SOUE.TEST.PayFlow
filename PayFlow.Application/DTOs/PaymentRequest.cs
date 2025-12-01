using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PayFlow.Application.DTOs
{
	public class PaymentRequest
	{
		public decimal Amount { get; set; }
		public string Currency { get; set; }

		public PaymentRequest(decimal amount, string currency)
		{
			Amount = amount;
			Currency = currency;
		}
	}
}
