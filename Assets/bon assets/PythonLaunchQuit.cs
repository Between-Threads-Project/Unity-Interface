using UnityEngine;
using System.Diagnostics;

public class PythonLaunchQuit : MonoBehaviour
{
    public string Program = "";

    void Start()
    {
        LaunchPythonInTerminalA(Program);
    }

    void OnDestroy()
    {
        KillPythonA(Program);
    }

    void LaunchPythonInTerminalA(string program)
    {
        string command = $"cd ~/Desktop/betweenthreads/Hand-Recognition/; uv run python -m scripts.{program};exec bash;";

        string appleScript = $"tell application \"Terminal\" to do script \"{command}\"";

        ProcessStartInfo startInfo = new ProcessStartInfo();
        startInfo.FileName = "osascript";
        startInfo.Arguments = $"-e '{appleScript}'";
        startInfo.UseShellExecute = false;

        Process.Start(startInfo);
    }

    void KillPythonA(string program)
    {
        string command = $"pkill -f {program}; exec bash";

        string appleScript = $"tell application \"Terminal\" to do script \"{command}\"";

        ProcessStartInfo startInfo = new ProcessStartInfo();
        startInfo.FileName = "osascript";
        startInfo.Arguments = $"-e '{appleScript}'";
        startInfo.UseShellExecute = false;

        Process.Start(startInfo);
    }
}
