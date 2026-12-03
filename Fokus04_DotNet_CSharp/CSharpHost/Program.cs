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
    """).Invoke();  //synchron -> geht auch asynchron

foreach (PSObject result in results)
    Console.WriteLine(result);
