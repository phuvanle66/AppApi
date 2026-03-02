using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;
using Microsoft.SemanticKernel.Connectors.OpenAI;

namespace AppApi.Services;

public class AiAgentService
{
    private readonly Kernel _kernel;
    private readonly IChatCompletionService _chat;

    public AiAgentService(Kernel kernel)
    {
        _kernel = kernel;
        _chat = kernel.GetRequiredService<IChatCompletionService>();
    }

    public async Task<string> ChatAsync(string userMessage, ChatHistory? history = null)
    {
        history ??= new ChatHistory();
        
        if (history.Count == 0)
        {
            history.AddSystemMessage(@"You are a helpful HR assistant with access to employee data.
You can search for employees, get employee details, and answer questions about the workforce.
Always be professional and protect sensitive information.
When presenting employee data, format it clearly and concisely.");
        }

        history.AddUserMessage(userMessage);

        var settings = new OpenAIPromptExecutionSettings
        {
            FunctionChoiceBehavior = FunctionChoiceBehavior.Auto()
        };

        var result = await _chat.GetChatMessageContentAsync(history, settings, _kernel);
        history.Add(result);

        return result.Content ?? "No response generated.";
    }
}