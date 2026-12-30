using McpServer.Configuration;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using ModelContextProtocol.Server;

var builder = Host.CreateApplicationBuilder(args);

// MCP uses stdout for communication.
// Send application logs to stderr instead.
builder.Logging.AddConsole(options =>
{
    options.LogToStandardErrorThreshold = LogLevel.Trace;
});

// Read BusinessApi configuration from appsettings.json
builder.Services.Configure<BusinessApiOptions>(builder.Configuration.GetSection("BusinessApi"));

// Register HTTP client
builder.Services.AddHttpClient("BusinessApi", (serviceProvider, client) =>
{
    var options = serviceProvider
        .GetRequiredService<
            Microsoft.Extensions.Options.IOptions<BusinessApiOptions>>()
        .Value;

    client.BaseAddress = new Uri(options.BaseUrl);
});


builder.Services
    .AddMcpServer()
    .WithStdioServerTransport()
    .WithToolsFromAssembly();

await builder.Build().RunAsync();