using PayFlow.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PayFlow.Application.Services
{
	public class MockCurrencyService : ICurrencyService
	{
		//Em uma aplicação real isso deveria vir de um banco de dados ou aplicação externa. Apenas para esse exercício vou mockar os dados
		public decimal ParseToBRL(decimal amount, string currency)
		{
			switch (currency)
			{
				case "BRL":
					return amount;
				case "USD":
					return Math.Round(amount * 5.39m, 2, MidpointRounding.AwayFromZero);
				case "EUR":
					return Math.Round(amount * 6.27m, 2, MidpointRounding.AwayFromZero);
				default:
					return amount;
			}
		}
	}
}
