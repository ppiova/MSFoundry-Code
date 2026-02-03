# Microsoft Foundry Workflow Runner

This project includes two C# console apps (simple and learning-friendly):
- **Workflow** (multi‑agent pipeline)
- **SimpleAgent** (single agent chat loop)

## What it does
### Workflow app
- Prompts the user for an input message.
- Sends the message to a Foundry workflow (agent + version).
- Prints the final response.

### SimpleAgent app
- Prompts the user for input in a loop.
- Sends each message to a single agent in Foundry.
- Prints the response and keeps the conversation alive.

## Foundry setup (required)
You must create **three agents** in Microsoft Foundry and connect them in a workflow:

**Research-Agent → LinkedIn-Writer → LinkedIn-Editor**

### Agent 1 — Research-Agent (Bing Search enabled)
**Role:** Online Researcher

**Prompt:**
You are an expert researcher on general topics.

Your task is to research recent and reliable information using the Bing Search tool before generating any content.

Topic: {input}

Instructions:
- Use Bing Search to find up‑to‑date information.
- Identify trends, predictions, or key ideas.
- Find recent examples, news, or data (last 6–12 months).
- Summarize clearly for a writer.

Required output:
- 3–5 bullets with key insights
- 2 concrete examples or current references
- Include links/sources if available

Do NOT write the post. Only deliver research.

**Tool requirement:** Bing Search must be enabled in agent settings.

### Agent 2 — LinkedIn-Writer
**Role:** LinkedIn Post Writer

**Prompt:**
You are a professional LinkedIn writer.

You will receive researched insights. Write a clear, modern, and engaging LinkedIn post using that information.

Post requirements:
- Strong first line (hook)
- Short paragraphs, easy to scan
- Explain the main insight with storytelling or reflection
- Include 1–2 practical examples or trends from the research
- Professional, human, inspiring tone
- Length: 150–250 words
- End with a question or call‑to‑action

Output:
Only the full post text ready to publish.

### Agent 3 — LinkedIn-Editor
**Role:** Editor & Polisher

**Prompt:**
You are an expert editor for high‑impact LinkedIn content.

You will receive a draft post. Improve it so it is ready to publish.

You must:
- Fix grammar and style
- Improve clarity and flow
- Make it more persuasive and natural
- Adjust formatting for LinkedIn (spacing, rhythm)
- Avoid repetition or generic phrases

Rules:
- Do NOT add new information
- Do NOT change the main idea

Output:
One final polished block of text ready to post.

## Prerequisites
- .NET SDK 10.0.x installed.
- Access to the Foundry project endpoint.
- Azure login for authentication.

## Configuration (appsettings + user secrets)
Each app reads settings from:
1) `appsettings.json` (in the app folder)
2) **User Secrets** (optional, for local dev)
3) Environment variables (optional override)

### appsettings.json locations
- Workflow: [Workflow/appsettings.json](Workflow/appsettings.json)
- SimpleAgent: [SimpleAgent/appsettings.json](SimpleAgent/appsettings.json)

### User Secrets (recommended for personal values)
Workflow project:
- `dotnet user-secrets set "Foundry:ProjectEndpoint" "https://..." --project .\Workflow\msfoundry-code.csproj`
- `dotnet user-secrets set "Foundry:WorkflowAgentName" "workflow-linkedin-post" --project .\Workflow\msfoundry-code.csproj`
- `dotnet user-secrets set "Foundry:WorkflowAgentVersion" "7" --project .\Workflow\msfoundry-code.csproj`
- `dotnet user-secrets set "Foundry:DefaultMessage" "I need to create a LinkedIn post..." --project .\Workflow\msfoundry-code.csproj`

SimpleAgent project:
- `dotnet user-secrets set "Foundry:ProjectEndpoint" "https://..." --project .\SimpleAgent\SimpleAgent.csproj`
- `dotnet user-secrets set "Foundry:SimpleAgentName" "Grok-Agent" --project .\SimpleAgent\SimpleAgent.csproj`

## How to run
1) Open a terminal in the project folder.
2) Log in to Azure:
   - `az login`

### Run the launcher (choose workflow or simple agent)
- `dotnet run --project .\Launcher\Launcher.csproj`

### Run the workflow app
- `dotnet run --project .\Workflow\msfoundry-code.csproj`

### Run the simple agent app
- `dotnet run --project .\SimpleAgent\SimpleAgent.csproj`

> Tip: If you only want a single command, use the launcher.

## Learning tips / best practices
- Keep prompts short and explicit.
- Prefer environment variables for endpoints and agent names.
- Use the **Workflow** app to learn multi‑agent orchestration.
- Use the **SimpleAgent** app to learn basic agent chat loops.
- Enable tracing/logs in Foundry to inspect each step of a workflow.

## Authentication (DefaultAzureCredential)
This app uses `DefaultAzureCredential()` from `Azure.Identity`.

What it does:
- Tries multiple credential sources in order (local developer login, Azure CLI, VS Code, etc.).
- In local development, the **Azure CLI login** is the easiest path.

Recommended local setup:
1) Install Azure CLI.
2) Run `az login`.
3) Ensure your account has access to the Foundry project.

If authentication fails, verify:
- You are logged in to the correct tenant/subscription.
- Your account has permission to the Foundry project.

## Notes
- The workflow returns the **final output** of the multi‑agent pipeline.
- To see per‑agent outputs, enable tracing/logs in Foundry.

## Why global.json exists
The [global.json](global.json) file pins the .NET SDK version used by this repo (10.0.102).
It makes builds reproducible and prevents using a different SDK version by accident.

## Latest .NET version (February 2026)
- .NET Runtime: 10.0.2
- .NET SDK: 10.0.102 (required for development)
- Released on January 13, 2026
