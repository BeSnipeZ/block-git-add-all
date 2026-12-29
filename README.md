# block-git-add-all

A [Claude Code](https://code.claude.com/docs/en/hooks) hook for Windows that stops Claude from running
`git add -A` and its variants. Claude gets told to stage its own files by name instead.

## Why

If several Claude Code sessions work in the same checkout, `git add -A` in one of them also stages the half-finished
work of the others. That is how a file deleted for a moment by a running build ends up deleted in a commit.

## What it does

| Blocked | Allowed |
|---|---|
| `git add -A`, `--all`, `-u`, `--update`, `.`, `:/`, `*` | `git add file1 file2` |
| `git commit -a`, `-am`, `--all` | `git commit -m "..."`, `--amend` |
| the same with `git -C dir` or after `;` and `&&` | quoted text such as `git commit -m "add -A later"` |

## Setup

1. Build it. Only the C# compiler that ships with Windows is needed:

   ```powershell
   powershell -NoProfile -ExecutionPolicy Bypass -File build.ps1
   powershell -NoProfile -ExecutionPolicy Bypass -File test.ps1
   ```

2. Add it to `~/.claude/settings.json`, with your own path and forward slashes:

   ```json
   {
     "hooks": {
       "PreToolUse": [
         {
           "matcher": "PowerShell|Bash",
           "hooks": [{ "type": "command", "command": "C:/path/to/block-git-add-all.exe" }]
         }
       ]
     }
   }
   ```

## Limits

- It is a guard against accidents, not a security boundary. It reads the command text, so aliases, scripts and
  `git add some-folder/` get through.
- If the hook fails or cannot read its input, it lets the command run.
- Windows only. The two regular expressions in `block-git-add-all.cs` are easy to port.

## License

MIT
