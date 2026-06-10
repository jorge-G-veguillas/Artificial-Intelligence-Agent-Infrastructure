// dotnet add package Azure.AI.Projects --version 2.0.0-beta.2
using Azure.AI.Projects;
using Azure.AI.Projects.Agents;
using Azure.AI.Extensions.OpenAI;
using Azure.Identity;
using OpenAI.Responses;

// for AZURE resources
using Azure;
using Azure.ResourceManager;
using Azure.ResourceManager.Resources;

#pragma warning disable OPENAI001

const string endpoint = "<your_EndPoint>";
const string modelDeploymentName = "<your_model_Deployment_Name>";
const string agentName = "<your_AgentName>";

// Connect to your project using the endpoint from your project page
// The AzureCliCredential will use your logged-in Azure CLI identity, make sure to run `az login` first
AIProjectClient projectClient = new(endpoint: new Uri(endpoint), tokenProvider: new DefaultAzureCredential());

// Create your agent
PromptAgentDefinition agentDefinition = new(model: modelDeploymentName)
{
    Instructions = "You are a storytelling agent. You craft engaging one-line stories based on user prompts and context.",
};

// Creates an agent or bumps the existing agent version if parameters have changed
AgentVersion agentVersion = projectClient.Agents.CreateAgentVersion(
    agentName: agentName,
    options: new(agentDefinition));
Console.WriteLine($"Agent created (id: {agentVersion.Id}, name: {agentVersion.Name}, version: {agentVersion.Version})");

// Create an AZURE Resource Group called rgTestJGV
var credential = new DefaultAzureCredential();
var armClient = new ArmClient(credential);

var subscription = armClient.GetSubscriptionResource(
    SubscriptionResource.CreateResourceIdentifier("your_SubscriptionID")
);

var rg = await subscription.GetResourceGroups().CreateOrUpdateAsync(
    WaitUntil.Completed,
    "rgTestJGV",
    new ResourceGroupData("<your_Resource_Group_Name>")
);
