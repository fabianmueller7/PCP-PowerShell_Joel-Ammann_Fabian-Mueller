// Fokuspunkt 4: Integration mit .NET und C#
// Teil 2: PowerShell-Code aus einer C#-Konsolenanwendung ausführen
// (derselbe Code wie in ../DotNetInPowerShell.ps1)
//
// Ausführen (.NET 10 SDK):  dotnet run

using System.Management.Automation;

using var ps = PowerShell.Create();
var results = ps.AddScript("""
    [System.Math]::Sqrt(2)
    $list = [System.Collections.Generic.List[int]]::new()
    $list.Add(42)
    $list.Add(7)
    $list.Count
    (Get-Date).AddDays(7).DayOfWeek
    (Get-Date).GetType().FullName
    """).Invoke();

foreach (PSObject result in results)
    Console.WriteLine(result);
