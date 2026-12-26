# Windows PowerShell 5.1, .NET Framework 4.8. No package restore or network.
[CmdletBinding()]
param([switch]$Test, [switch]$Preview)
$ErrorActionPreference = 'Stop'
Set-StrictMode -Version Latest
$repo = Split-Path -Parent $PSScriptRoot
$fx = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319'
if (!(Test-Path -LiteralPath "$fx\csc.exe")) { $fx = Join-Path $env:WINDIR 'Microsoft.NET\Framework\v4.0.30319' }
if (!(Test-Path -LiteralPath "$fx\csc.exe")) { throw 'Windows .NET Framework compiler not found.' }
if ([Threading.Thread]::CurrentThread.ApartmentState -ne 'STA') { throw 'Run this build with Windows PowerShell -STA.' }
$dist = Join-Path $PSScriptRoot 'dist'
[void][IO.Directory]::CreateDirectory($dist)
if ((Get-Item -Force -LiteralPath $dist).Attributes -band [IO.FileAttributes]::ReparsePoint) { throw 'Use a local output directory.' }

# Both launchers use the same reviewed file list. Never enumerate a user's workspace.
$starter = (Get-Content -LiteralPath (Join-Path $PSScriptRoot 'starter.json') -Raw -Encoding UTF8 | ConvertFrom-Json).files
foreach ($name in $starter) {
    if ($name -notmatch '^[A-Za-z0-9_./-]+$' -or $name -match '(^|/)(\.{0,2}|\.git)(/|$)') {
        throw "Invalid starter filename: $name"
    }
}

function Write-BonsaiIcon([string]$Destination) {
    Add-Type -AssemblyName PresentationCore,PresentationFramework,WindowsBase
    $xaml = [IO.File]::ReadAllText((Join-Path $PSScriptRoot 'Icon.xaml'))
    $graphic = [Windows.Markup.XamlReader]::Parse($xaml)
    $output = [IO.BinaryWriter]::new([IO.File]::Open($Destination, [IO.FileMode]::CreateNew))
    try {
        $sizes = 16, 24, 32, 48, 64, 128, 256
        $output.Write([uint16]0)
        $output.Write([uint16]1)
        $output.Write([uint16]$sizes.Count)
        $offset = 6 + 16 * $sizes.Count
        foreach ($size in $sizes) {
            $graphic.Measure([Windows.Size]::new($size, $size))
            $graphic.Arrange([Windows.Rect]::new(0, 0, $size, $size))
            $graphic.UpdateLayout()
            $bitmap = [Windows.Media.Imaging.RenderTargetBitmap]::new($size, $size, 96, 96, [Windows.Media.PixelFormats]::Pbgra32)
            $bitmap.Render($graphic)
            $encoder = [Windows.Media.Imaging.PngBitmapEncoder]::new()
            $encoder.Frames.Add([Windows.Media.Imaging.BitmapFrame]::Create($bitmap))
            $buffer = [IO.MemoryStream]::new()
            $encoder.Save($buffer)
            $output.Write([byte]($size % 256))
            $output.Write([byte]($size % 256))
            $output.Write([uint16]0)
            $output.Write([uint16]1)
            $output.Write([uint16]32)
            $output.Write([int]$buffer.Length)
            $output.Write([int]$offset)
            $next = $output.BaseStream.Position
            $output.BaseStream.Position = $offset
            $output.Write($buffer.ToArray())
            $offset = $output.BaseStream.Position
            $output.BaseStream.Position = $next
            $buffer.Dispose()
        }
    } finally { $output.Dispose() }
}

$token = [Guid]::NewGuid().ToString('N')
$icon = Join-Path $dist "$token.ico"
$testFile = Join-Path $dist "$token.exe"
$exe = Join-Path $dist 'bons-ai.exe'
if ((Test-Path -LiteralPath $exe) -and
    ((Get-Item -LiteralPath $exe -Force).Attributes -band [IO.FileAttributes]::ReparsePoint)) {
    throw 'Refusing to overwrite a linked executable.'
}
Push-Location -LiteralPath $PSScriptRoot
try {
    Write-BonsaiIcon $icon
    $options = @('/nologo', '/codepage:65001', '/optimize+', '/warnaserror+', '/platform:anycpu',
        '/win32manifest:app.manifest', "/win32icon:$icon", '/r:System.Web.Extensions.dll', '/r:System.Windows.Forms.dll',
        "/r:$fx\WPF\PresentationCore.dll", "/r:$fx\WPF\PresentationFramework.dll",
        "/r:$fx\WPF\WindowsBase.dll", '/r:System.Xaml.dll',
        '/resource:Window.xaml,Window.xaml', '/resource:Scene.xaml,Scene.xaml', '/resource:Icon.xaml,Icon.xaml',
        '/resource:starter.json,starter.json',
        'Workspace.cs', 'Codex.cs', 'App.cs')
    foreach ($name in $starter) {
        $file = Get-Item -LiteralPath (Join-Path $repo $name) -Force
        for ($part = $file; $part.FullName -ne $repo; $part = Get-Item -Force -LiteralPath (Split-Path -Parent $part.FullName)) {
            if ($part.Attributes -band [IO.FileAttributes]::ReparsePoint) { throw "Linked input: $name" }
        }
        # The compiler uses commas as resource separators. Keep the checkout's name out of this argument.
        $options += "/resource:..\$name,starter/$name"
    }
    if ($Test -or $Preview) {
        & "$fx\csc.exe" '/target:exe' "/out:$testFile" '/main:BonsAi.Tests' '/resource:cases.json,cases.json' @options 'Tests.cs'
        if ($LASTEXITCODE) { throw 'Test build failed.' }
        $testOptions = @()
        if ($Preview) { $testOptions += '--preview' }
        & $testFile @testOptions
        if ($LASTEXITCODE) { throw 'Quick Start tests failed.' }
    }
    & "$fx\csc.exe" '/target:winexe' "/out:$exe" @options
    if ($LASTEXITCODE) { throw 'Quick Start build failed.' }
    Write-Output "Built $exe"
} finally {
    Pop-Location
    foreach ($path in @($icon, $testFile)) {
        if (Test-Path -LiteralPath $path -PathType Leaf) { Remove-Item -LiteralPath $path }
    }
}
