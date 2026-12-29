# Self-test for block-git-add-all.exe: feeds commands the way Claude Code does (JSON on stdin), checks the exit code.
#   powershell -NoProfile -ExecutionPolicy Bypass -File test.ps1
$hook = Join-Path $PSScriptRoot 'block-git-add-all.exe'
$block = @('git add -A', 'git add .', 'git add --all', 'git add -u', 'git add --update', 'git add :/', 'git add *',
    'git add -- .', 'git -C "C:/a b" add -A', 'git -c core.x=y add .', 'cd x; git add -A', 'git add -A && git commit -m "x"',
    'git commit -am "m"', 'git commit -a -m "m"', 'git commit --all -m "m"', 'git -C C:/x commit -a -m x')
$allow = @('git add file1 file2', 'git add "a b.txt"', 'git add ./src/a.py', 'git commit -m "add -A later"',
    'git commit -F msg.txt', 'git commit --amend --no-edit', 'git commit -m "x" | Select-Object -Last 1',
    'git add src/x.py; git commit -m "y"', 'git status', 'echo "git add -A"', 'git log --oneline -5')
$failed = 0
foreach ($case in @($block | ForEach-Object { @{ c = $_; rc = 2 } }) + @($allow | ForEach-Object { @{ c = $_; rc = 0 } })) {
    @{ tool_input = @{ command = $case.c } } | ConvertTo-Json -Compress | & $hook 2>$null
    if ($LASTEXITCODE -ne $case.rc) { "WRONG exit code $LASTEXITCODE instead of $($case.rc): $($case.c)"; $failed++ }
}
# A broken or foreign input must never block
foreach ($raw in '', 'no json', '{}', '{"tool_input":{}}', '{"tool_input":{"command":null}}') {
    $raw | & $hook 2>$null
    if ($LASTEXITCODE -ne 0) { "WRONG exit code $LASTEXITCODE instead of 0: $raw"; $failed++ }
}
if ($failed) { exit 1 }
'ok block-git-add-all'
