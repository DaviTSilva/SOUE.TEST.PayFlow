using PayFlow.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using static System.Net.WebRequestMethods;

namespace PayFlow.Infrastructure.Providers
{
	public class FastPayProvider : IPaymentProvider
	{
		private readonly HttpClient _httpClient;
		public string Name => "FastPay";

		public FastPayProvider(HttpClient httpClient)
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
			var payload = GenarateFastPayPayload(amount, currency);

			var response = await _httpClient.PostAsJsonAsync("/v1/payments", payload, cancellationToken);
			response.EnsureSuccessStatusCode();
			var jsonResult = await response.Content.ReadFromJsonAsync<JsonElement>(cancellationToken: cancellationToken);

			return ParseFastPayRespose(jsonResult);
		}

		private static object GenarateFastPayPayload(decimal amount, string currency)
		{
			return new
			{
				transaction_amount = amount,
				currency = currency,
				payer = new { email = "cliente@teste.com" },
				installments = 1,
				description = "Compra via FastPay"
			};
		}

		private static ProviderResult ParseFastPayRespose(JsonElement jsonResult)
		{
			string? status = jsonResult.GetProperty("status").GetString().Equals("approved") ? "approved" : "failed";
			string? id = jsonResult.GetProperty("id").GetString();
			string? details = jsonResult.GetProperty("status_detail").GetString();
			return new ProviderResult
			{
				ExternalId = id,
				Status = status,
				StatusDetail = details
			};
		}
	}
}
