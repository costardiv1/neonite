# Gera o Neonite.exe com o compilador que ja vem no Windows. Precisa do SDK do Windows instalado.
param([string]$Out = "$PSScriptRoot\Neonite.exe")
$fw = "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319"
$winmd = Get-ChildItem "${env:ProgramFiles(x86)}\Windows Kits\10\UnionMetadata\10.*\Windows.winmd" -ErrorAction SilentlyContinue | Select-Object -Last 1 -ExpandProperty FullName
if (-not $winmd) { throw 'Instale o SDK do Windows: https://developer.microsoft.com/windows/downloads/windows-sdk/' }
$gac = "$env:WINDIR\Microsoft.NET\assembly\GAC_MSIL"
$facades = 'System.Runtime', 'System.Runtime.InteropServices.WindowsRuntime', 'System.Threading.Tasks' |
    ForEach-Object { (Get-ChildItem "$gac\$_\*\$_.dll" | Select-Object -First 1).FullName }
$refs = @('WindowsBase', 'PresentationCore', 'PresentationFramework', 'UIAutomationClient', 'UIAutomationTypes' | ForEach-Object { "$fw\WPF\$_.dll" }) +
    @('System.Xaml', 'System.Drawing', 'System.Windows.Forms', 'System.Web.Extensions', 'System.Runtime.WindowsRuntime' | ForEach-Object { "$fw\$_.dll" }) + $winmd + $facades
$a = @('/nologo', '/codepage:65001', '/target:winexe', '/platform:x64', '/optimize', "/out:$Out", "/win32manifest:$PSScriptRoot\app.manifest", "/win32icon:$PSScriptRoot\icone.ico") +
    ($refs | ForEach-Object { "/r:$_" }) + (Get-ChildItem "$PSScriptRoot\*.cs").FullName
& "$fw\csc.exe" $a
