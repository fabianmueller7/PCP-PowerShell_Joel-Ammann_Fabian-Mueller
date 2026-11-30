// Fokuspunkt 4: Integration mit .NET und C#
// Teil 2: PowerShell-Code aus einer C#-Konsolenanwendung ausführen
//
// Ausführen (.NET 10 SDK):  dotnet run

using System.Management.Automation;

using var ps = PowerShell.Create();
var results = ps.AddScript("Get-Date").Invoke();

foreach (PSObject result in results)
{
    // Das Resultat ist ein echtes .NET-Objekt (System.DateTime), kein Text
    var date = (DateTime)result.BaseObject;
    Console.WriteLine($"Get-Date aus PowerShell: {date}");
    Console.WriteLine($"Wochentag in C#:         {date.DayOfWeek}");
}

// Nicht-terminierende Fehler landen im Error-Stream (siehe Fokuspunkt Fehlermodell)
if (ps.HadErrors)
{
    foreach (var error in ps.Streams.Error)
        Console.WriteLine($"Fehler: {error}");
}
