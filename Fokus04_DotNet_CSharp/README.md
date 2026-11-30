# Fokuspunkt 4: Integration mit .NET und C#

PowerShell und C# teilen sich die .NET-Plattform, daher funktioniert die Integration in beide Richtungen:

1. **.NET in PowerShell:** .NET-Klassen werden direkt in PowerShell verwendet (statische Methoden, Konstruktoren, Objekte aus Cmdlets).
2. **PowerShell in C#:** Eine C#-Konsolenanwendung führt über `PowerShell.Create()` PowerShell-Code aus und erhält echte .NET-Objekte zurück.

## Voraussetzungen

- PowerShell 7+ (`pwsh --version`)
- .NET 10 SDK (`dotnet --version`), nötig für `Microsoft.PowerShell.SDK` 7.6.x

## Ausführen

```bash
# Teil 1: .NET in PowerShell
pwsh ./DotNetInPowerShell.ps1

# Teil 2: PowerShell in C#
cd CSharpHost
dotnet run
```

Beim ersten `dotnet run` werden die NuGet-Pakete heruntergeladen, das dauert einen Moment.

## Erwartete Ausgabe

Teil 1 (der Wochentag hängt vom aktuellen Datum ab):

```
1.4142135623730951
2
Monday
System.DateTime
```

Teil 2 (Datumsformat und Wochentag hängen vom aktuellen Datum und von der Spracheinstellung ab):

```
Get-Date aus PowerShell: 30.11.2026 12:10:00
Wochentag in C#:         Monday
```
