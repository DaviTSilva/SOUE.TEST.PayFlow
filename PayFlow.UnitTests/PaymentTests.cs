using Moq;
using PayFlow.Application.DTOs;
using PayFlow.Application.Interfaces;
using PayFlow.Application.Services;
using PayFlow.Infrastructure.Providers;
using PayFlow.Model;

namespace PayFlow.UnitTests
{
	public class PaymentTests
	{
		[Fact]
		public async Task UsesFastPay_ForAmountBelow100()
		{
			var fastMock = new Mock<IPaymentProvider>();
			fastMock.SetupGet(p => p.Name).Returns("FastPay");
			fastMock.Setup(p => p.IsAvailableAsync(It.IsAny<CancellationToken>()))
					.ReturnsAsync(true);
			fastMock.Setup(p => p.ProcessAsync(It.IsAny<decimal>(), It.IsAny<string>(), It.IsAny<CancellationToken>()))
					.ReturnsAsync(new ProviderResult("FP-1", "approved", "Pagamento aprovado"));

			var secureMock = new Mock<IPaymentProvider>();
			secureMock.SetupGet(p => p.Name).Returns("SecurePay");
			secureMock.Setup(p => p.IsAvailableAsync(It.IsAny<CancellationToken>()))
					.ReturnsAsync(true);
			secureMock.Setup(p => p.ProcessAsync(It.IsAny<decimal>(), It.IsAny<string>(), It.IsAny<CancellationToken>()))
					.ReturnsAsync(new ProviderResult("FP-1", "approved", "Pagamento aprovado"));

			var currencyMock = new Mock<ICurrencyService>();
			currencyMock.Setup(c => c.ParseToBRL(It.IsAny<decimal>(), It.IsAny<string>()))
				.Returns(50m);

			var svc = new PaymentService(new[] { fastMock.Object, secureMock.Object }, currencyMock.Object);
			var clientInfo = new ClientInfo("001", "test@emial.com", "REF123");
			var res = await svc.ProcessAsync(50m, "BRL", CancellationToken.None);
			Assert.Equal("FastPay", res.Provider);
		}

		[Fact]
		public async Task UsesSecurePay_ForAmountAbove100()
		{
			var fastMock = new Mock<IPaymentProvider>();
			fastMock.SetupGet(p => p.Name).Returns("FastPay");
			fastMock.Setup(p => p.IsAvailableAsync(It.IsAny<CancellationToken>()))
					.ReturnsAsync(true);
			fastMock.Setup(p => p.ProcessAsync(It.IsAny<decimal>(), It.IsAny<string>(), It.IsAny<CancellationToken>()))
					.ReturnsAsync(new ProviderResult("FP-1", "approved", "Pagamento aprovado"));

			var secureMock = new Mock<IPaymentProvider>();
			secureMock.SetupGet(p => p.Name).Returns("SecurePay");
			secureMock.Setup(p => p.IsAvailableAsync(It.IsAny<CancellationToken>()))
					.ReturnsAsync(true);
			secureMock.Setup(p => p.ProcessAsync(It.IsAny<decimal>(), It.IsAny<string>(), It.IsAny<CancellationToken>()))
					.ReturnsAsync(new ProviderResult("FP-1", "approved", "Pagamento aprovado"));

			var currencyMock = new Mock<ICurrencyService>();
			currencyMock.Setup(c => c.ParseToBRL(It.IsAny<decimal>(), It.IsAny<string>()))
				.Returns(101m);

			var svc = new PaymentService(new[] { fastMock.Object, secureMock.Object }, currencyMock.Object);
			var clientInfo = new ClientInfo("001", "test@emial.com", "REF123");
			var res = await svc.ProcessAsync(101m, "BRL", CancellationToken.None);
			Assert.Equal("SecurePay", res.Provider);
		}

		[Fact]
		public async Task UsesSecurePay_ForAmountBelow100_WithFastPayNotAvailable()
		{
			var fastMock = new Mock<IPaymentProvider>();
			fastMock.SetupGet(p => p.Name).Returns("FastPay");
			fastMock.Setup(p => p.IsAvailableAsync(It.IsAny<CancellationToken>()))
					.ReturnsAsync(false);
			fastMock.Setup(p => p.ProcessAsync(It.IsAny<decimal>(), It.IsAny<string>(), It.IsAny<CancellationToken>()))
					.ReturnsAsync(new ProviderResult("FP-1", "approved", "Pagamento aprovado"));

			var secureMock = new Mock<IPaymentProvider>();
			secureMock.SetupGet(p => p.Name).Returns("SecurePay");
			secureMock.Setup(p => p.IsAvailableAsync(It.IsAny<CancellationToken>()))
					.ReturnsAsync(true);
			secureMock.Setup(p => p.ProcessAsync(It.IsAny<decimal>(), It.IsAny<string>(), It.IsAny<CancellationToken>()))
					.ReturnsAsync(new ProviderResult("FP-1", "approved", "Pagamento aprovado"));

			var currencyMock = new Mock<ICurrencyService>();
			currencyMock.Setup(c => c.ParseToBRL(It.IsAny<decimal>(), It.IsAny<string>()))
				.Returns(50m);

			var svc = new PaymentService(new[] { fastMock.Object, secureMock.Object }, currencyMock.Object);
			var clientInfo = new ClientInfo("001", "test@emial.com", "REF123");
			var res = await svc.ProcessAsync(50m, "BRL", CancellationToken.None);
			Assert.Equal("SecurePay", res.Provider);
		}

		[Fact]
		public async Task UsesSecurePay_ForAmountBelow100_WithFastPayFailed()
		{
			var fastMock = new Mock<IPaymentProvider>();
			fastMock.SetupGet(p => p.Name).Returns("FastPay");
			fastMock.Setup(p => p.IsAvailableAsync(It.IsAny<CancellationToken>()))
					.ReturnsAsync(true);
			fastMock.Setup(p => p.ProcessAsync(It.IsAny<decimal>(), It.IsAny<string>(), It.IsAny<CancellationToken>()))
					.ThrowsAsync(new Exception());

			var secureMock = new Mock<IPaymentProvider>();
			secureMock.SetupGet(p => p.Name).Returns("SecurePay");
			secureMock.Setup(p => p.IsAvailableAsync(It.IsAny<CancellationToken>()))
						.ReturnsAsync(true);
			secureMock.Setup(p => p.ProcessAsync(It.IsAny<decimal>(), It.IsAny<string>(), It.IsAny<CancellationToken>()))
					.ReturnsAsync(new ProviderResult("FP-1", "approved", "Pagamento aprovado"));

			var currencyMock = new Mock<ICurrencyService>();
			currencyMock.Setup(c => c.ParseToBRL(It.IsAny<decimal>(), It.IsAny<string>()))
				.Returns(50m);

			var svc = new PaymentService(new[] { fastMock.Object, secureMock.Object }, currencyMock.Object);
			var clientInfo = new ClientInfo("001", "test@emial.com", "REF123");
			var res = await svc.ProcessAsync(50m, "BRL", CancellationToken.None);
			Assert.Equal("SecurePay", res.Provider);
		}

		[Fact]
		public async Task UsesFastPay_ForAmountAbove100_WithSecurePayNotAvailable()
		{
			var fastMock = new Mock<IPaymentProvider>();
			fastMock.SetupGet(p => p.Name).Returns("FastPay");
			fastMock.Setup(p => p.IsAvailableAsync(It.IsAny<CancellationToken>()))
					.ReturnsAsync(true);
			fastMock.Setup(p => p.ProcessAsync(It.IsAny<decimal>(), It.IsAny<string>(), It.IsAny<CancellationToken>()))
					.ReturnsAsync(new ProviderResult("FP-1", "approved", "Pagamento aprovado"));

			var secureMock = new Mock<IPaymentProvider>();
			secureMock.SetupGet(p => p.Name).Returns("SecurePay");
			secureMock.Setup(p => p.IsAvailableAsync(It.IsAny<CancellationToken>()))
					.ReturnsAsync(false);
			secureMock.Setup(p => p.ProcessAsync(It.IsAny<decimal>(), It.IsAny<string>(), It.IsAny<CancellationToken>()))
					.ReturnsAsync(new ProviderResult("FP-1", "approved", "Pagamento aprovado"));

			var currencyMock = new Mock<ICurrencyService>();
			currencyMock.Setup(c => c.ParseToBRL(It.IsAny<decimal>(), It.IsAny<string>()))
				.Returns(101m);

			var svc = new PaymentService(new[] { fastMock.Object, secureMock.Object }, currencyMock.Object);
			var clientInfo = new ClientInfo("001", "test@emial.com", "REF123");
			var res = await svc.ProcessAsync(101m, "BRL", CancellationToken.None);
			Assert.Equal("FastPay", res.Provider);
		}

		[Fact]
		public async Task UsesFastPay_ForAmountAbove100_WithSecurePayFailed()
		{
			var fastMock = new Mock<IPaymentProvider>();
			fastMock.SetupGet(p => p.Name).Returns("FastPay");
			fastMock.Setup(p => p.IsAvailableAsync(It.IsAny<CancellationToken>()))
					.ReturnsAsync(true);
			fastMock.Setup(p => p.ProcessAsync(It.IsAny<decimal>(), It.IsAny<string>(), It.IsAny<CancellationToken>()))
					.ReturnsAsync(new ProviderResult("FP-1", "approved", "Pagamento aprovado"));

			var secureMock = new Mock<IPaymentProvider>();
			secureMock.SetupGet(p => p.Name).Returns("SecurePay");
			secureMock.Setup(p => p.IsAvailableAsync(It.IsAny<CancellationToken>()))
					.ReturnsAsync(true);
			secureMock.Setup(p => p.ProcessAsync(It.IsAny<decimal>(), It.IsAny<string>(), It.IsAny<CancellationToken>()))
					.ThrowsAsync(new Exception());

			var currencyMock = new Mock<ICurrencyService>();
			currencyMock.Setup(c => c.ParseToBRL(It.IsAny<decimal>(), It.IsAny<string>()))
				.Returns(101m);

			var svc = new PaymentService(new[] { fastMock.Object, secureMock.Object }, currencyMock.Object);
			var clientInfo = new ClientInfo("001", "test@emial.com", "REF123");
			var res = await svc.ProcessAsync(101m, "BRL", CancellationToken.None);
			Assert.Equal("FastPay", res.Provider);
		}

		[Fact]
		public async Task ProcessPayment_ShouldThrow_WhenAmountIsZero()
		{
			var fastPayMock = new Mock<IPaymentProvider>();
			var securePayMock = new Mock<IPaymentProvider>();
			var currencyMock = new Mock<ICurrencyService>();
			currencyMock.Setup(c => c.ParseToBRL(It.IsAny<decimal>(), It.IsAny<string>()))
				.Returns(0m);

			var svc = new PaymentService(new[] { fastPayMock.Object, securePayMock.Object }, currencyMock.Object);
			var clientInfo = new ClientInfo("001", "test@emial.com", "REF123");

			await Assert.ThrowsAsync<ArgumentException>(() =>
				svc.ProcessAsync(0, "BRL", CancellationToken.None)
			);
		}

		[Fact]
		public async Task ProcessPayment_ShouldThrow_WhenAmountIsNegative()
		{
			var fastPayMock = new Mock<IPaymentProvider>();
			var securePayMock = new Mock<IPaymentProvider>();
			var currencyMock = new Mock<ICurrencyService>();
			currencyMock.Setup(c => c.ParseToBRL(It.IsAny<decimal>(), It.IsAny<string>()))
				.Returns(-10m);

			var svc = new PaymentService(new[] { fastPayMock.Object, securePayMock.Object }, currencyMock.Object);
			var clientInfo = new ClientInfo("001", "test@emial.com", "REF123");

			await Assert.ThrowsAsync<ArgumentException>(() =>
				svc.ProcessAsync(-10, "BRL", CancellationToken.None)
			);
		}
	}
}