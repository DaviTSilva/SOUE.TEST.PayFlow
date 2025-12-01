namespace Mock.FastPay.API.DTOs
{
	public class PaymentResponse
	{
		[System.Text.Json.Serialization.JsonPropertyName("id")]
		public string Id { get; set; }

		[System.Text.Json.Serialization.JsonPropertyName("status")]
		public string Status { get; set; }

		[System.Text.Json.Serialization.JsonPropertyName("status_detail")]
		public string StatusDetail { get; set; }
	}
}
