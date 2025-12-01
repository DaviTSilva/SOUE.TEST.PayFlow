using PayFlow.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PayFlow.Infrastructure.Providers
{
	public interface IPaymentProvider
	{
		string Name { get; }
		Task<ProviderResult> ProcessAsync(decimal amount, string currency,  CancellationToken cancellationToken);
		Task<bool> IsAvailableAsync(CancellationToken cancellationToken);
	}
}
