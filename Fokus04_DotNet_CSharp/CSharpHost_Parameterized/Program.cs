using System.Management.Automation;

using var ps = PowerShell.Create();

// Werte als Parameter statt im Skript-Text -> keine Injection
var results = ps.AddScript("""
    param([int[]]$values, [int]$daysToAdd)

    [System.Math]::Sqrt(2)
    $list = [System.Collections.Generic.List[int]]::new()
    foreach ($v in $values) { $list.Add($v) }
    $list.Count
    (Get-Date).AddDays($daysToAdd).DayOfWeek
    (Get-Date).GetType().FullName
    """)
    .AddArgument(new[] { 42, 7 })  // $values
    .AddArgument(7)                // $daysToAdd
    .Invoke();

foreach (PSObject result in results)
    Console.WriteLine(result);
