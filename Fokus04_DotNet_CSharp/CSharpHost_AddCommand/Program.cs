using System.Management.Automation;

using var ps = PowerShell.Create();

// .NET-Ausdrücke kennt AddCommand nicht -> dafür bleibt AddScript nötig
ps.AddScript("[System.Math]::Sqrt(2)")
  .AddStatement()
  .AddScript("""
      $list = [System.Collections.Generic.List[int]]::new()
      $list.Add(42)
      $list.Add(7)
      $list.Count
      """)
  .AddStatement()
  .AddCommand("Get-Date")  // PowerShell Command -> per AddCommand ansprechbar
    .AddCommand("ForEach-Object")
      .AddParameter("Process", (ScriptBlock)ScriptBlock.Create("$_.AddDays(7).DayOfWeek"))
  .AddStatement()
  .AddCommand("Get-Date")
    .AddCommand("ForEach-Object")
      .AddParameter("Process", (ScriptBlock)ScriptBlock.Create("$_.GetType().FullName"));

var results = ps.Invoke();

foreach (PSObject result in results)
    Console.WriteLine(result);
