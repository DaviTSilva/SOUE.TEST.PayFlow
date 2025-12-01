using PayFlow.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using static System.Net.WebRequestMethods;

namespace PayFlow.Infrastructure.Providers
{
	public class SecurePayProvider : IPaymentProvider
	{
		private readonly HttpClient _httpClient;
		public string Name => "SecurePay";

		public SecurePayProvider(HttpClient httpClient)
		{
			_httpClient = httpClient;
		}

		public async Task<bool> IsAvailableAsync(CancellationToken cancellationToken)
		{
			try
			{
				var response = await _httpClient.GetAsync("/v1/status", cancellationToken);

				if (!response.IsSuccessStatusCode)
					return false;

				var json = await response.Content.ReadFromJsonAsync<JsonElement>(cancellationToken: cancellationToken);
				return json.GetProperty("status").GetString() == "OK";
			}
			catch
			{
				return false;
			}
		}

		public async Task<ProviderResult> ProcessAsync(decimal amount, string currency,  CancellationToken cancellationToken)
		{
			var payload = GenerateSecurePayPayload(amount, currency);

			var response = await _httpClient.PostAsJsonAsync("/v1/payments", payload, cancellationToken);
			response.EnsureSuccessStatusCode();
			var jsonResult = await response.Content.ReadFromJsonAsync<JsonElement>(cancellationToken: cancellationToken);

			return ParseSecurePayResult(jsonResult);
		}

		private static object GenerateSecurePayPayload(decimal amount, string currency)
		{
			var payload = new
			{
				amount_cents = (int)Math.Round(amount * 100M),
				currency_code = currency,
				client_reference = $"ORD-{DateTime.UtcNow:yyyyMMddHHmmss}"
			};
			return payload;
		}

		private static ProviderResult ParseSecurePayResult(JsonElement jsonResult)
		{
			string result = jsonResult.GetProperty("result").GetString();
			var status = result == "success" ? "approved" : "failed";
			string? id = jsonResult.GetProperty("transaction_id").GetString();

			return new ProviderResult
			{
				ExternalId = id,
				Status = status,
			};
		}
	}
}
