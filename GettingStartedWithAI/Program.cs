using OpenAI;
using System.ClientModel;
using Microsoft.SemanticKernel.ChatCompletion;
using Microsoft.SemanticKernel.Connectors.Google;
using Microsoft.SemanticKernel.Connectors.MistralAI;
using Microsoft.SemanticKernel.Connectors.OpenAI;
using OpenAI.Chat;

var openaikey = Environment.GetEnvironmentVariable("AI:OPENAI_API_KEY");
var googleaikey = Environment.GetEnvironmentVariable("AI:GOOGLE_API_KEY");
var mistralaikey = Environment.GetEnvironmentVariable("AI:MISTRAL_API_KEY");
IChatCompletionService chatService =
    //new OpenAIChatCompletionService("gpt-4o-mini", openaikey);
    //new GoogleAIGeminiChatCompletionService("gemini-2.5-flash", googleaikey!);
    new MistralAIChatCompletionService("mistral-medium-2505", mistralaikey!);


Console.WriteLine(await chatService.GetChatMessageContentAsync("What color is the sky?"));