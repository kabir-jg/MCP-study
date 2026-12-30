using System.ComponentModel;
using System.Net.Http.Json;
using ModelContextProtocol.Server;

namespace McpServer.Tools;

[McpServerToolType]
public class PaymentTools
{
    private readonly IHttpClientFactory _httpClientFactory;
    
    public PaymentTools(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }
    
    [McpServerTool]
    [Description("Creates the payment for an existing club.")]
    public async Task<string> CreatePaymentAsync(
        [Description("The ID of the club receiving the payment")] int clubId,
        [Description("The amount of the payment")] decimal amount,
        [Description("The description of the payment")] string description
        )
    {
      var client = _httpClientFactory.CreateClient("BusinessApi");
      var paymentRequest = new
      {
          ClubId = clubId,
          Amount = amount,
          Description = description
      };
      
      var response = await client.PostAsJsonAsync("/api/payments", paymentRequest);
      var responseContent = await response.Content.ReadAsStringAsync();
      
      return response.IsSuccessStatusCode ? responseContent :  $"Failed to create payment. HTTP status: {(int)
          response
          .StatusCode}. Details: {responseContent}";
    }
    
    // Gets a payment by its ID from the Business API.
    [McpServerTool]
    [Description("Gets a payment by its ID from the Business application.")]
    public async Task<string> GetPaymentByIdAsync(
        [Description("The ID of the payment to retrieve")] int paymentId)
    {
        var client = _httpClientFactory.CreateClient("BusinessApi");
        var response = await client.GetAsync($"/api/payments/{paymentId}");
        var paymentJson = await response.Content.ReadAsStringAsync();
        
        return response.IsSuccessStatusCode ? paymentJson : $"Failed to retrieve payment. HTTP status: {(int)response
            .StatusCode}. Details: {paymentJson}";
    }
   
}