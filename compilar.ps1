# Gera o Neonite.exe com o compilador que ja vem no Windows.
param([string]$Out = "$PSScriptRoot\Neonite.exe")
$fw = "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319"
$refs = @('WindowsBase', 'PresentationCore', 'PresentationFramework', 'UIAutomationTypes' | ForEach-Object { "$fw\WPF\$_.dll" }) +
    @('System.Xaml', 'System.Drawing', 'System.Windows.Forms', 'System.Web.Extensions' | ForEach-Object { "$fw\$_.dll" })
$a = @('/nologo', '/codepage:65001', '/target:winexe', '/platform:x64', '/optimize', "/out:$Out", "/win32manifest:$PSScriptRoot\app.manifest", "/win32icon:$PSScriptRoot\icone.ico") +
    ($refs | ForEach-Object { "/r:$_" }) + (Get-ChildItem "$PSScriptRoot\*.cs").FullName
& "$fw\csc.exe" $a
