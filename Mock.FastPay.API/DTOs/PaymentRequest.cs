namespace Mock.FastPay.API.DTOs
{
	public class PaymentRequest
	{
		[System.Text.Json.Serialization.JsonPropertyName("transaction_amount")]
		public decimal TransactionAmout { get; set; }

		[System.Text.Json.Serialization.JsonPropertyName("currency")]
		public string? Currency { get; set; }

		[System.Text.Json.Serialization.JsonPropertyName("payer")]
		public Payer? Payer { get; set; }

		[System.Text.Json.Serialization.JsonPropertyName("installments")]
		public int Installments { get; set; }

		[System.Text.Json.Serialization.JsonPropertyName("description")]
		public string? description { get; set; }
	}

	public class Payer
	{
		[System.Text.Json.Serialization.JsonPropertyName("email")]
		public string Email { get; set; }
	}
}
