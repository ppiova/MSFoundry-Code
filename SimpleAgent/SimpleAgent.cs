// dotnet add package Azure.AI.Projects --version 1.2.*-*
using Azure.AI.Projects;
using Azure.AI.Projects.OpenAI;
using Azure.Identity;
using OpenAI;
using OpenAI.Responses;
using Microsoft.Extensions.Configuration;
using System.Reflection;

#pragma warning disable OPENAI001

IConfiguration config = new ConfigurationBuilder()
	.SetBasePath(AppContext.BaseDirectory)
	.AddJsonFile("appsettings.json", optional: false)
	.AddUserSecrets(Assembly.GetExecutingAssembly(), optional: true)
	.AddEnvironmentVariables()
	.Build();

string projectEndpoint = config["Foundry:ProjectEndpoint"]
	?? throw new InvalidOperationException("Foundry:ProjectEndpoint is not set.");
string agentName = config["Foundry:SimpleAgentName"]
	?? throw new InvalidOperationException("Foundry:SimpleAgentName is not set.");

// Connect to your project using the endpoint from your project page
// DefaultAzureCredential will use your logged-in Azure identity (run `az login` first).
AIProjectClient projectClient = new(endpoint: new Uri(projectEndpoint), tokenProvider: new DefaultAzureCredential());

AgentRecord agentRecord = projectClient.Agents.GetAgent(agentName);
Console.WriteLine($"Agent retrieved (name: {agentRecord.Name}, id: {agentRecord.Id})");

ProjectConversation conversation = projectClient.OpenAI.Conversations.CreateProjectConversation();
ProjectResponsesClient responseClient = projectClient.OpenAI.GetProjectResponsesClientForAgent(agentRecord, conversation.Id);

while (true)
{
	Console.Write("You: ");
	string? input = Console.ReadLine();
	if (string.IsNullOrWhiteSpace(input) || input.Equals("exit", StringComparison.OrdinalIgnoreCase))
	{
		break;
	}

	var response = responseClient.CreateResponse(input);
	Console.WriteLine($"Agent: {response.Value.GetOutputText()}");
}
