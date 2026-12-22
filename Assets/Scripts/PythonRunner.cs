using System.Diagnostics;
using System.IO;
using UnityEngine;

// Starts a Python script through the launcher in a StreamingAssets folder:
// run_python.bat on Windows, run_python.sh (through bash) on macOS and Linux.
public static class PythonRunner
{
    public static ProcessStartInfo Create(string supportPath, string arguments)
    {
        bool isWindows = Application.platform == RuntimePlatform.WindowsEditor
                         || Application.platform == RuntimePlatform.WindowsPlayer;

        ProcessStartInfo info = new()
        {
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true
        };

        if (isWindows)
        {
            info.FileName = Path.Combine(supportPath, "run_python.bat");
            info.Arguments = arguments;
        }
        else
        {
            info.FileName = "/bin/bash";
            info.Arguments = $"\"{Path.Combine(supportPath, "run_python.sh")}\" {arguments}";
        }

        return info;
    }
}
