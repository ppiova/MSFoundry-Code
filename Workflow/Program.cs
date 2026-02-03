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
string agentName = config["Foundry:WorkflowAgentName"]
	?? throw new InvalidOperationException("Foundry:WorkflowAgentName is not set.");
string agentVersion = config["Foundry:WorkflowAgentVersion"]
	?? throw new InvalidOperationException("Foundry:WorkflowAgentVersion is not set.");
string defaultMessage = config["Foundry:DefaultMessage"]
	?? throw new InvalidOperationException("Foundry:DefaultMessage is not set.");

Console.Write("Type the workflow message (Enter to use the example): ");
string? userMessage = Console.ReadLine();
if (string.IsNullOrWhiteSpace(userMessage))
{
	userMessage = defaultMessage;
}

// Connect to your project using the endpoint from your project page
AIProjectClient projectClient = new(endpoint: new Uri(projectEndpoint), tokenProvider: new DefaultAzureCredential());

ProjectConversation conversation = projectClient.OpenAI.Conversations.CreateProjectConversation();
AgentReference agentReference = new AgentReference(name: agentName, version: agentVersion);
ProjectResponsesClient responseClient = projectClient.OpenAI.GetProjectResponsesClientForAgent(agentReference, conversation.Id);

var response = responseClient.CreateResponse(userMessage);
Console.WriteLine(response.Value.GetOutputText());
