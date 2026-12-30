using System.ComponentModel;
using System.Net.Http.Json;
using ModelContextProtocol.Server;

namespace McpServer.Tools;

[McpServerToolType]
public class ClubTools
{
    private readonly IHttpClientFactory _httpClientFactory;
    
    public ClubTools(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }
    
    // Get Club by ID Tool 
    [McpServerTool]
    [Description("Gets a club by its ID from the Business API.")]
    public async Task<string> GetClubByIdAsync(
        [Description("The ID of the club to retrieve")] int clubId)
    {
        var client = _httpClientFactory.CreateClient("BusinessApi");
        var response = await client.GetAsync($"/api/clubs/{clubId}");
        
        if (!response.IsSuccessStatusCode)
        {
            return $"Error: Unable to retrieve club with ID {clubId}. Status Code: {(int)response.StatusCode}";
        }

        var clubJson = await response.Content.ReadAsStringAsync();
        return clubJson;
    }
    
    // Create Club Tool
    [McpServerTool]
    [Description("Creates a new club in the Business API.")]
    public async Task<string> CreateClubAsync
    (
        [Description("The name of the club ")] string name,
        [Description("The email of the club")] string email,
        [Description("The address of the club")]
        string address
    )
    {
        var client = _httpClientFactory.CreateClient("BusinessApi");
        var request = new
        {
            Name = name,
            Email = email,
            Address = address
        };
        var response = await client.PostAsJsonAsync("/api/clubs", request);
        var responseContent = await response.Content.ReadAsStringAsync();
        
        if (!response.IsSuccessStatusCode)
        {
            return $"Error: Unable to create club. Status Code: {(int)response.StatusCode}. Details: {responseContent}";
        }

        return responseContent;
    }
    
}