// Created this simple MCP client to Testing MCP Server tools from here 

using Microsoft.Extensions.AI;
using ModelContextProtocol.Client;
using ModelContextProtocol.Protocol;

var transport = new StdioClientTransport(
    new StdioClientTransportOptions
    {
        Name = "McpClient",
        Command = "dotnet",
        Arguments = 
            [
                "run",
                "--project",
                @"C:\Users\KabirHossain\Desktop\McpStudy\McpServer\McpServer.csproj"
            ],
        WorkingDirectory = @"C:\Users\KabirHossain\Desktop\McpStudy\McpServer"
    });
    
await using var client = await McpClient.CreateAsync(transport);

// var result = await client.CallToolAsync(
//     "create_club",
//     new Dictionary<string, object?>
//     {
//         ["name"] = "London United FC",
//         ["email"] = "info@londonunited.com",
//         ["address"] = "London, UK"
//     },
//     cancellationToken: CancellationToken.None);
//
// foreach (var content in result.Content)
// {
//     if (content is TextContentBlock textContent)
//     {
//         Console.WriteLine(textContent.Text);
//     }
// }

// Call the get_club tool 
var result = await client.CallToolAsync(
    "get_club_by_id",
    new Dictionary<string, object?>
    {
        ["clubId"] = 1
    },
    cancellationToken: CancellationToken.None
);

// Display the result
foreach (var res in result.Content)
{
    if (res is TextContentBlock textContent)
    {
        Console.WriteLine(textContent.Text);
    }
}

// var tools = await client.ListToolsAsync();

// Console.WriteLine("Available MCP tools:");
//
// foreach (var tool in tools)
// {
//     Console.WriteLine($"{tool.Name} - {tool.Description}");
// }