using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PayFlow.Model
{
	public class ProviderResult
	{
		public string? ExternalId { get; set; }
		public string? Status { get; set; }
		public string? StatusDetail { get; set; }

		public ProviderResult(string? externalId, string? status, string? statusDetail)
		{
			ExternalId = externalId;
			Status = status;
			StatusDetail = statusDetail;
		}

		public ProviderResult()
		{
		}
	}
}
