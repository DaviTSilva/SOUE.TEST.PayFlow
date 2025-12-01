namespace Mock.SecurePay.API.DTOs
{
	public class PaymentResponse
	{
		[System.Text.Json.Serialization.JsonPropertyName("transaction_id")]
		public string transactionId { get; set; }

		[System.Text.Json.Serialization.JsonPropertyName("result")]
		public string Result { get; set; }
	}
}
