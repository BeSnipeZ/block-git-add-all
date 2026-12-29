// Claude Code PreToolUse hook: blocks "git add -A / --all / -u / ." and "git commit -a".
// Exit code 2 = block, stderr goes to Claude. A broken hook never blocks.
// C# instead of PowerShell because it runs before every shell command and has to start fast.
using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Web.Script.Serialization;

static class BlockGitAddAll
{
    // Global options such as -C dir, -c k=v, --no-pager
    const string Git = @"\bgit(\s+-[cC]\s+\S+|\s+--?[a-zA-Z][\w-]*(=\S+)?)*";
    // -u/--update/:/ /* also stage deletions of tracked files; commit --all is commit -a
    const string Add = Git + @"\s+add\s+([^;|&]*\s)?(-[a-zA-Z]*[Au][a-zA-Z]*|--all|--update|\.|\./|:/|\*)(\s|;|\||&|$)";
    // Only up to the next ; or | ("| Select-Object -Last 1" after a commit is not -a)
    const string Commit = Git + @"\s+commit\s+([^;|&]*\s)?(-[a-z]*a[a-z]*|--all)(\s|;|\||&|$)";

    static bool Blocked(string cmd)
    {
        // Quoted text becomes Q, not nothing: `git -C "C:\a b" add -A` must still read as `git -C Q add -A`
        string s = Regex.Replace(Regex.Replace(cmd, "'[^']*'", "Q"), "\"[^\"]*\"", "Q");
        return Regex.IsMatch(s, Add, RegexOptions.IgnoreCase) || Regex.IsMatch(s, Commit, RegexOptions.IgnoreCase);
    }

    // Own method: loading the JSON assembly costs 60 ms, commands without git never get here
    [MethodImpl(MethodImplOptions.NoInlining)]
    static string Command(string raw)
    {
        var root = (Dictionary<string, object>)new JavaScriptSerializer { MaxJsonLength = int.MaxValue }.DeserializeObject(raw);
        return (string)((Dictionary<string, object>)root["tool_input"])["command"];
    }

    static int Main()
    {
        try
        {
            string raw = new StreamReader(Console.OpenStandardInput(), Encoding.UTF8).ReadToEnd();
            if (raw.IndexOf("git", StringComparison.OrdinalIgnoreCase) < 0 || !Blocked(Command(raw))) return 0;
            Console.Error.WriteLine("BLOCKED: git add -A / . / --all / -u and git commit -a also stage files that are not yours, e.g. from a parallel session. Stage your own files by name: git add file1 file2");
            return 2;
        }
        catch { return 0; }
    }
}
