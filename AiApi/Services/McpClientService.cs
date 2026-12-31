using AiApi.DTOs;
using ModelContextProtocol.Client;
using ModelContextProtocol.Protocol;

namespace AiApi.Services;

public class McpClientService
{
    public async Task<List<string>> GetAvailableToolsAsync()
    {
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
        var tools = await client.ListToolsAsync();

        return tools
            .Select(tool => $"{tool.Name} - {tool.Description}")
            .ToList();
    }

    public async Task<string> CallToolAsync(string toolName, Dictionary<string, object?> arguments)
    {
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
        await using var client =
            await McpClient.CreateAsync(transport);

        var result = await client.CallToolAsync(
            toolName,
            arguments,
            cancellationToken: CancellationToken.None);

        return string.Join(
            Environment.NewLine,
            result.Content
                .OfType<TextContentBlock>()
                .Select(content => content.Text)); 
    }
    
    public async Task<List<McpToolDefinition>> GetToolDefinitionsAsync()
    {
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
                WorkingDirectory =
                    @"C:\Users\KabirHossain\Desktop\McpStudy\McpServer"
            });

        await using var client =
            await McpClient.CreateAsync(transport);

        var tools = await client.ListToolsAsync();

        return tools.Select(tool => new McpToolDefinition
        {
            Name = tool.ProtocolTool.Name,
            Description = tool.ProtocolTool.Description ?? string.Empty,
            InputSchema = tool.ProtocolTool.InputSchema
        }).ToList();
    }

    
    
}