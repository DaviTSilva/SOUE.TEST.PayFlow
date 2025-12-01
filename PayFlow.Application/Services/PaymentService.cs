using PayFlow.Application.DTOs;
using PayFlow.Application.Interfaces;
using PayFlow.Model;
using PayFlow.Infrastructure.Providers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PayFlow.Application.Services
{
	public class PaymentService : IPaymentService
	{
		private readonly IEnumerable<IPaymentProvider> _providers;
		private readonly ICurrencyService _currencyService;
		public PaymentService(IEnumerable<IPaymentProvider> providers, ICurrencyService currencyService)
		{
			_providers = providers;
			_currencyService = currencyService;
		}

		public async Task<PaymentResponse> ProcessAsync(decimal amount, string currency, CancellationToken cancellationToken)
		{
			if(amount <= 0)
				throw new ArgumentException("Amount must be greater than zero", nameof(amount));

			var brlAmount = _currencyService.ParseToBRL(amount, currency);
			var primary = brlAmount < 100m ? "FastPay" : "SecurePay";
			var ordered = _providers
					 .OrderBy(p => p.Name == primary ? 0 : 1)
					 .ToList();

			Exception lastEx = null;
			foreach (var p in ordered)
			{
				try
				{
					bool isAvailable = await p.IsAvailableAsync(cancellationToken);
					if(isAvailable == false) {
						continue;
					}

					var result = await p.ProcessAsync(amount, currency, cancellationToken);
					var fee = CalculateFee(p.Name, amount);
					var netAmount = Math.Round(amount - fee, 2, MidpointRounding.AwayFromZero);

					return new PaymentResponse(
						id: new Random().Next(1, 10000), // apenas para simular um ID, em um cenário real isso viria do banco de dados
						externalId: result.ExternalId,
						status: result.Status,
						provider: p.Name,
						grossAmount: amount,
						fee: fee,
						netAmount: netAmount
					);
				}
				catch (Exception ex)
				{
					lastEx = ex;
				}
			}
			throw new ApplicationException($"No payment provider is available or succeded: {lastEx?.Message}", lastEx);
		}

		private decimal CalculateFee(string providerName, decimal amount)
		{
			return providerName switch
			{
				"FastPay" => Math.Round(amount * 0.0349m, 2, MidpointRounding.AwayFromZero),
				"SecurePay" => Math.Round(amount * 0.0299m + 0.40m, 2, MidpointRounding.AwayFromZero),
				_ => 0m
			};
		}
	}
}
