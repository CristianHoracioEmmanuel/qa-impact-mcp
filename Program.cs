using System.ComponentModel;
using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using ModelContextProtocol.Server;

var builder = Host.CreateEmptyApplicationBuilder(settings: null);
builder.Services.AddMcpServer()
    .WithStdioServerTransport()
    .WithToolsFromAssembly();
await builder.Build().RunAsync();

[McpServerToolType]
public static class QaTools
{
    [McpServerTool(Name = "get_story"), Description("Read a fictional user story and its acceptance criteria.")]
    public static string GetStory([Description("Fictional story ID, such as CHECKOUT-7.")] string story_id)
    {
        if (!string.Equals(story_id, "CHECKOUT-7", StringComparison.OrdinalIgnoreCase))
        {
            throw new ArgumentException("Unknown story. Use CHECKOUT-7.", nameof(story_id));
        }

        return JsonSerializer.Serialize(new
        {
            id = "CHECKOUT-7",
            title = "Clarify the final checkout action",
            acceptance_criteria = new[]
            {
                new { id = "AC-1", text = "Rename the checkout button from Save to Confirm order." }
            }
        });
    }

    [McpServerTool(Name = "list_cases"), Description("List fictional QA cases with their numbered steps and expected results.")]
    public static string ListCases() => JsonSerializer.Serialize(new[]
    {
        new
        {
            id = "QA-014",
            title = "Submit a completed order",
            steps = new[] { new { number = 1, action = "Click Save.", expected = "Order confirmation appears." } }
        },
        new
        {
            id = "QA-015",
            title = "Show the empty-cart message",
            steps = new[] { new { number = 1, action = "Open an empty cart.", expected = "The cart is empty." } }
        }
    });
}
