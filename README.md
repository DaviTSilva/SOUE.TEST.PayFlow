# PayFlow – Sistema de Processamento de Pagamentos (Desafio Técnico)

Este projeto implementa uma API de processamento de pagamentos utilizando .NET 8, arquitetura em camadas, comunicação com provedores externos via HttpClient e resiliência com Polly.  
O repositório também inclui dois serviços mockados (**FastPay** e **SecurePay**) para simular provedores de pagamento externos.

---

## Arquitetura Adotada

A solução segue uma **arquitetura em camadas**, organizada da seguinte forma:

### **1. PayFlow.API**
- Camada de apresentação.
- Exposição de endpoints REST.
- Configuração de DI, HttpClients e políticas de resiliência (Retry, Timeout, Circuit Breaker).
- Redireciona as requisições para o `PaymentService`.

### **2. PayFlow.Application**
Contém a lógica de negócio da aplicação.

Principais responsabilidades:
- Implementação de `PaymentService`, responsável pela orquestração dos provedores.
- Definição de interfaces (ex.: `IPaymentService`, `ICurrencyService`).
- DTOs de entrada e saída.

Regras principais:
- Valores **< R$ 100** são processados preferencialmente pela **FastPay**
- Valores **≥ R$ 100** são processados pela **SecurePay**
- Caso um provedor falhe, o próximo é tentado (fallback)

### **3. PayFlow.Infrastructure**
Contém implementações concretas de integração:

- `FastPayProvider`
- `SecurePayProvider`

Cada provider usa `HttpClient` para se comunicar com os serviços externos mockados.

### **4. PayFlow.Model**
Modelos de domínio compartilhados.

### **5. Mock.FastPay.API & Mock.SecurePay.API**
APIs simuladas para testes locais da integração.

### **6. Testes**
A solução também contém:
- **PayFlow.UnitTests** (testes unitários)

---

##  Tecnologias Utilizadas
- **.NET 8**
- **ASP.NET Core Web API**
- **HttpClient Factory**
- **Polly (Retry, Timeout, Circuit Breaker)**
- **Docker & Docker Compose**
- **xUnit (testes automatizados)**
- **Swagger**

---

##  Como Executar com Docker Compose

### **1. Pré-requisitos**
- Docker instalado  
- Docker Compose instalado  

### **2. Subir todos os serviços**

Na raiz do projeto (onde está o `docker-compose.yml`), execute:

```sh
docker-compose up --build
```

### **3. Testar a API**

Para executar um pagamento você deve fazer uma requisição no seguinte formato (por exemplo):
- URL: http://localhost:8085/v1/payments
- METHOD: POST
- BODY: 
{
    "amount" : 50.09,
    "currency": "BRL"
}

