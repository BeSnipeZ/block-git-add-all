# Compiles the hook with the C# compiler that ships with Windows (.NET Framework 4)
$csc = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
& $csc -nologo -optimize -r:System.Web.Extensions.dll "-out:$PSScriptRoot\block-git-add-all.exe" "$PSScriptRoot\block-git-add-all.cs"
exit $LASTEXITCODE
