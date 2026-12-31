namespace AiApi.DTOs;

public class CallToolsRequest
{
    public string ToolName { get; set; } = string.Empty;
    public Dictionary<string, object?> Arguments { get; set; } = new();
}