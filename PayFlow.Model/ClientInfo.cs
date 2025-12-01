using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PayFlow.Model
{
	public class ClientInfo
	{
		public string? ClientId { get; set; }
		public string? Email { get; set; }
		public string? ReferenceCode { get; set; }

		public ClientInfo(string? clientId, string? email, string? referenceCode)
		{
			ClientId = clientId;
			Email = email;
			ReferenceCode = referenceCode;
		}
	}
}
