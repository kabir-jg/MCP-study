
using Google.GenAI;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using ModelContextProtocol.Client;

namespace AiApi.Services;

public class AgentFrameworkService
{
    private readonly IConfiguration _configuration;

    public AgentFrameworkService(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public async Task<string> RunAsync(string prompt)
    {
        var apiKey = _configuration["Gemini:ApiKey"];

        if (string.IsNullOrWhiteSpace(apiKey))
        {
            throw new InvalidOperationException(
                "Gemini API key is missing.");
        }

        // 1. Connect to our existing MCP Server
        await using var mcpClient = await McpClient.CreateAsync(
            new StdioClientTransport(
                new StdioClientTransportOptions
                {
                    Name = "Club Management MCP Server",
                    Command = "dotnet",
                    Arguments =
                    [
                        "run",
                        "--project",
                        @"C:\Users\KabirHossain\Desktop\McpStudy\McpServer\McpServer.csproj"
                    ],
                    WorkingDirectory =
                        @"C:\Users\KabirHossain\Desktop\McpStudy\McpServer"
                }));

        // 2. Discover all MCP tools
        var mcpTools = await mcpClient.ListToolsAsync();

        // 3. Convert MCP tools into Agent Framework tools
        var tools = mcpTools.Cast<AITool>().ToList();

        // 4. Connect Gemini
        var chatClient = new Client(
            vertexAI: false,
            apiKey: apiKey
        ).AsIChatClient("gemini-3.5-flash-lite");

        // 5. Create an agent with the discovered tools
        AIAgent agent = new ChatClientAgent(
            chatClient,
            new ChatClientAgentOptions
            {
                Name = "ClubManagementAgent",
                ChatOptions = new ChatOptions
                {
                    Instructions = """
                        You are a club management assistant.

                        You can find clubs, retrieve club details,
                        create clubs, retrieve payments and create payments.

                        Always use the available tools when a user
                        requests an actual club or payment operation.

                        Never claim an operation succeeded unless
                        the tool confirms it.
                        """,

                    Tools = tools
                }
            });

        // 6. Run the agent
        var response = await agent.RunAsync(prompt);

        return response.ToString();
    }
}
