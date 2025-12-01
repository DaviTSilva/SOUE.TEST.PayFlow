using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PayFlow.Application.DTOs
{
	public class PaymentResponse
	{
		public long Id { get; set; }
		public string? ExternalId { get; set; }
		public string? Status { get; set; }
		public string? Provider { get; set; }
		public decimal GrossAmount { get; set; }
		public decimal Fee { get; set; }
		public decimal NetAmount { get; set; }

		public PaymentResponse(long id, string? externalId, string? status, string? provider, decimal grossAmount, decimal fee, decimal netAmount)
		{
			Id = id;
			ExternalId = externalId;
			Status = status;
			Provider = provider;
			GrossAmount = grossAmount;
			Fee = fee;
			NetAmount = netAmount;
		}
	}
}
