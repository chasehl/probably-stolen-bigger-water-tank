param(
    [Parameter(Mandatory = $true)]
    [string] $GameDir,
    [string] $OutputDir = (Join-Path $PSScriptRoot 'build\bigger_water_tank_100l')
)

$ErrorActionPreference = 'Stop'
$managed = Join-Path $GameDir 'Probably Stolen_Data\Managed'
$dotnet = (Get-Command dotnet -CommandType Application).Source
$env:DOTNET_CLI_TELEMETRY_OPTOUT = '1'
$env:DOTNET_SKIP_FIRST_TIME_EXPERIENCE = '1'
$env:DOTNET_GENERATE_ASPNET_CERTIFICATE = 'false'
$sdkVersion = & $dotnet --version
if ($LASTEXITCODE -ne 0) { throw 'A local .NET SDK is required.' }
$compiler = Join-Path (Split-Path $dotnet) "sdk\$sdkVersion\Roslyn\bincore\csc.dll"
$references = 'mscorlib.dll', 'System.dll', 'System.Core.dll', 'netstandard.dll',
    'UnityEngine.CoreModule.dll', 'Assembly-CSharp.dll', '0Harmony.dll'
$arguments = foreach ($reference in $references) {
    '/reference:' + (Get-Item -LiteralPath (Join-Path $managed $reference)).FullName
}

$destination = New-Item -ItemType Directory -Force -Path $OutputDir
$dll = Join-Path $destination.FullName 'BiggerWaterTank.dll'
& $dotnet $compiler /nologo /noconfig /nostdlib+ /target:library /optimize+ /deterministic+ /utf8output "/out:$dll" @arguments (Join-Path $PSScriptRoot 'BiggerWaterTank.cs')
if ($LASTEXITCODE -ne 0) { throw 'Mod compilation failed.' }
Copy-Item -LiteralPath (Join-Path $PSScriptRoot 'manifest.xml') -Destination $destination.FullName
