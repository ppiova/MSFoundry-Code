using System.Diagnostics;

const string workflowProject = @"Workflow\msfoundry-code.csproj";
const string simpleAgentProject = @"SimpleAgent\SimpleAgent.csproj";

Console.WriteLine("Select an option:");
Console.WriteLine("1) Workflow (multi-agent)");
Console.WriteLine("2) SimpleAgent (single agent)");
Console.Write("Choice (1/2): ");
string? choice = Console.ReadLine();

string? projectPath = choice switch
{
    "1" => workflowProject,
    "2" => simpleAgentProject,
    _ => null
};

if (projectPath is null)
{
    Console.WriteLine("Invalid choice.");
    return;
}

var startInfo = new ProcessStartInfo
{
    FileName = "dotnet",
    Arguments = $"run --project {projectPath}",
    UseShellExecute = false
};

using Process? process = Process.Start(startInfo);
if (process is null)
{
    Console.WriteLine("Failed to start the selected project.");
    return;
}

process.WaitForExit();
