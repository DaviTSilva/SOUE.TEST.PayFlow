namespace Mock.SecurePay.API.DTOs
{
	public class PaymentRequest
	{
		[System.Text.Json.Serialization.JsonPropertyName("amount_cents")]
		public int AmountCents { get; set; }

		[System.Text.Json.Serialization.JsonPropertyName("currency_code")]
		public string? CurrencyCode { get; set; }

		[System.Text.Json.Serialization.JsonPropertyName("client_reference")]
		public string? ClientReference { get; set; }
	}
}
