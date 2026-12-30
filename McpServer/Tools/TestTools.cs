using System.ComponentModel;
using ModelContextProtocol.Server;

namespace McpServer.Tools;

[McpServerToolType]
public class TestTools
{
    [McpServerTool]
    [Description("Returns a greeting message.")]
    public string SayHello(
        [Description("The name of the person to greet")] string name)
    {
        return $"Hello {name}! Your MCP Server is working.";
    }
}