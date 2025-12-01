using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using PayFlow.Application.Interfaces;
using PayFlow.Application.Services;
using PayFlow.Infrastructure.Providers;
using Polly;
using Polly.Extensions.Http;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Services

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddTransient<IPaymentService, PaymentService>();
builder.Services.AddTransient<ICurrencyService, MockCurrencyService>();

//HTTP Factory
var retryPolicy = HttpPolicyExtensions
	.HandleTransientHttpError()
	.WaitAndRetryAsync(2, retryAttempt =>
		TimeSpan.FromSeconds(Math.Pow(2, retryAttempt)));

var timeoutPolicy = Policy.TimeoutAsync<HttpResponseMessage>(5);

var circuitBreakerPolicy = HttpPolicyExtensions
	.HandleTransientHttpError()
	.CircuitBreakerAsync(
		handledEventsAllowedBeforeBreaking: 3,
		durationOfBreak: TimeSpan.FromSeconds(30)
	);

builder.Services.AddHttpClient("FastPay", client =>
{
	client.BaseAddress = new Uri(builder.Configuration["FastPayBaseUrl"]);
})
.AddPolicyHandler(retryPolicy)
.AddPolicyHandler(timeoutPolicy)
.AddPolicyHandler(circuitBreakerPolicy);

builder.Services.AddHttpClient("SecurePay", client =>
{
	client.BaseAddress = new Uri(builder.Configuration["SecurePayBaseUrl"]);
})
.AddPolicyHandler(retryPolicy)
.AddPolicyHandler(timeoutPolicy)
.AddPolicyHandler(circuitBreakerPolicy);

// Providers
builder.Services.AddTransient<IPaymentProvider>(sp =>
{
	var factory = sp.GetRequiredService<IHttpClientFactory>();
	var client = factory.CreateClient("FastPay");
	return new FastPayProvider(client);
});

builder.Services.AddTransient<IPaymentProvider>(sp =>
{
	var factory = sp.GetRequiredService<IHttpClientFactory>();
	var client = factory.CreateClient("SecurePay");
	return new SecurePayProvider(client);
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
