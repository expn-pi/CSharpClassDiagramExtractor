using System.IO;
using System.Diagnostics;

public static class AuxGit
{
    public static string GetCommit(string folder)
    {
        return AuxGit._runGit("rev-parse --short HEAD", folder);
    }

    public static bool GetIsModified(string folder)
    {
        string status =
            AuxGit._runGit("status --porcelain -- *.cs", folder);

        bool isEmpty = status.Equals("");

        return !isEmpty;
    }

    private static string _runGit(string arguments, string folder)
    {
        ProcessStartInfo startInfo = new ("git", arguments);

        startInfo.WorkingDirectory = folder;

        startInfo.RedirectStandardOutput = true;

        startInfo.UseShellExecute = false;

        Process process = Process.Start(startInfo);

        StreamReader outputReader = process.StandardOutput;

        string output = outputReader.ReadToEnd();

        process.WaitForExit();

        process.Dispose();

        string trimmedOutput = output.Trim();

        return trimmedOutput;
    }
}
