using Azure.Identity;
using Azure.AI.OpenAI;
using Azure.AI.OpenAI.Chat;
using OpenAI.Chat;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Configuration.Json;


// 1. Load config from appsettings.json
var config = new ConfigurationBuilder()
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
    .AddEnvironmentVariables()
    .Build();

string tenantId = config["AzureAd:TenantId"];
string clientId = config["AzureAd:ClientId"];
string clientSecret = config["AzureAd:ClientSecret"];

string endpoint = config["AzureOpenAI:Endpoint"];
string deploymentName = config["AzureOpenAI:DeploymentName"];

// 2. Use service principal auth
var credential = new ClientSecretCredential(tenantId, clientId, clientSecret);

var azureClient = new AzureOpenAIClient(new Uri(endpoint), credential);

// 3. Use the model
ChatClient chatClient = azureClient.GetChatClient(deploymentName);

// Support for this recently-launched model with MaxOutputTokenCount parameter requires
// Azure.AI.OpenAI 2.2.0-beta.4 and SetNewMaxCompletionTokensPropertyEnabled
var requestOptions = new ChatCompletionOptions()
{
  MaxOutputTokenCount = 10000,
};

// The SetNewMaxCompletionTokensPropertyEnabled() method is an [Experimental] opt-in to use
// the new max_completion_tokens JSON property instead of the legacy max_tokens property.
// This extension method will be removed and unnecessary in a future service API version;
// please disable the [Experimental] warning to acknowledge.
#pragma warning disable AOAI001
requestOptions.SetNewMaxCompletionTokensPropertyEnabled(true);
#pragma warning restore AOAI001

// Intro message
Console.WriteLine("This is the AI assistant, it runs with Azure OpenAI model.");
Console.WriteLine("Start by entering a query like: recommendations for a trip...");
Console.WriteLine("Type 'exit' to quit.\n");

// Conversation history
List<ChatMessage> messages = new List<ChatMessage>
{
    new SystemChatMessage("You are a helpful assistant. Offer helpful responses to the user's questions.")
};

// First user input
Console.Write("You: ");
string userInput = Console.ReadLine();

// Main loop
while (!string.Equals(userInput, "exit", StringComparison.OrdinalIgnoreCase))
{
  // Add user message to history
  messages.Add(new UserChatMessage(userInput));

  // Call the model
  var response = chatClient.CompleteChat(messages);

  // Print assistant reply
  Console.WriteLine("AI Agent:\n" + response.Value.Content[0].Text);

  // Prompt for next input
  Console.Write("You: ");
  userInput = Console.ReadLine();
}
