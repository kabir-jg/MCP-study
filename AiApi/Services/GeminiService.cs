using AiApi.DTOs;
using Google.GenAI;
using Google.GenAI.Types;

namespace AiApi.Services;

public class GeminiService
{
    private readonly Client _client;
    private readonly McpClientService _mcpClientService;
    
    public GeminiService(IConfiguration configuration, McpClientService mcpClientService)
    {
       var apiKey = configuration["GeminiApiKey"];
       if(string.IsNullOrWhiteSpace(apiKey))
       {
           throw new ArgumentException("Gemini API key is missing or empty.");
       }

       _client = new Client(apiKey: apiKey);
       _mcpClientService = mcpClientService;
    }

    public async Task<string> AskAsync(string prompt)
    {
        var response = await _client.Models.GenerateContentAsync(
            model: "gemini-3.5-flash-lite",
            contents: prompt
        );

        return response.Candidates[0]
            .Content.Parts[0].Text ?? string.Empty;
    }
    
    public async Task<GenerateContentResponse> AskWithToolsAsync(string prompt, List<McpToolDefinition> tools)
    {
       var functionDeclarations = tools.Select(tool => new FunctionDeclaration
       {
           Name = tool.Name,
           Description = tool.Description,
           ParametersJsonSchema = tool.InputSchema
       }).ToList();
       
       // Group the functions into a Gemini tool
       var geminiTool = new Google.GenAI.Types.Tool
       {
           FunctionDeclarations = functionDeclarations
       };
       
       // Tell Gemini which tool it can use
       var config = new GenerateContentConfig
       {
           Tools = [geminiTool]
       };
       
       // Send the prompt and available tools to Gemini
       var response = await _client.Models.GenerateContentAsync(
               model: "gemini-3.5-flash-lite",
               contents: prompt,
               config: config
           );
       
       return response;
    }

    // <DEPRECATED> This method is now handled by AgentFrameworkService.RunAgentAsync
    // Build it to check how Agent loop works without the AgentFrameworkService
    public async Task<string> RunAgentAsync(string prompt, List<McpToolDefinition> tools)
    {
        // 1. Convert MCP definitions to Gemini function declarations
        var functionDeclarations = tools.Select(tool => new FunctionDeclaration
        {
            Name = tool.Name,
            Description = tool.Description,
            ParametersJsonSchema = tool.InputSchema
        }).ToList();

        var geminiTool = new Google.GenAI.Types.Tool
        {
            FunctionDeclarations = functionDeclarations
        };

        var config = new GenerateContentConfig
        {
            Tools = [geminiTool]
        };
        
        // 2. Start the conversation history with the user's message.
        var history = new List<Content>
        {
            new Content
            {
                Role = "user",
                Parts = [new Part { Text = prompt }]
            }
        };
        
        // 3. Allow a maximum of 5 rounds of tool calls.
        for (int i = 0; i < 5; i++)
        {
            // Ask Gemini what to do next
            var response = await _client.Models.GenerateContentAsync(
                model: "gemini-3.5-flash-lite",
                contents: history,
                config: config
            );
            // Check whether Gemini requested any tools
            var functionCalls = response.FunctionCalls;
            if (functionCalls is null || functionCalls.Count == 0)
            {
                return response.Text ?? "Task completed.";
            }
            
            // Preserve Gemini's original response, including function calls
            var modelContent = response.Candidates?.FirstOrDefault()?.Content;
            if (modelContent is null)
            {
                throw new InvalidOperationException(
                    "Gemini returned no conversation content."
                    );
            }
            history.Add(modelContent);
            
            // 4. Execute every requested tool
            var functionResponsePart = new List<Part>();

            foreach (var functionCall in functionCalls)
            {
                if (string.IsNullOrWhiteSpace(functionCall.Name))
                {
                    throw new InvalidOperationException(
                        "Gemini returned a function call without a name."
                    );
                }
                // Only execute tools actually exposed by our MCP server
                if (!tools.Any(t => t.Name == functionCall.Name))
                {
                    throw new InvalidOperationException($"Unknown MCP tool: {functionCall.Name}");
                }
                
                var arguments = functionCall.Args?.ToDictionary(
                    item => item.Key,
                    item => (object?)item.Value
                ) ?? new Dictionary<string, object?>();
                
                // Execute the MCP tool
                var toolResult = await _mcpClientService.CallToolAsync(
                    functionCall.Name,
                    arguments
                );
                
                // Prepare the result to send back to Gemini
                functionResponsePart.Add(new Part
                {
                    FunctionResponse = new FunctionResponse
                    {
                        Name = functionCall.Name,
                        Id = functionCall.Id,
                        Response = new Dictionary<string, object>
                        {
                            ["output"] = toolResult
                        }
                    }
                });
            }
            // 5. Add tool result to the conversation history
            history.Add(new Content
            {
                Role= "user",
                Parts = functionResponsePart
            });
        }
        return "I reached the maximum number of tool-call rounds.";
    }
    
    
}