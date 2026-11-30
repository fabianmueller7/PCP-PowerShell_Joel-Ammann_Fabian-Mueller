# Fokuspunkt 4: Integration mit .NET und C#
# Teil 1: .NET-Klassen direkt in PowerShell verwenden
#
# Ausführen (PowerShell 7+):  pwsh ./DotNetInPowerShell.ps1

# Statische Methode einer .NET-Klasse aufrufen
[System.Math]::Sqrt(2)                                  # 1.4142135623730951

# .NET-Objekt mit dem Konstruktor erzeugen und Methoden aufrufen
$list = [System.Collections.Generic.List[int]]::new()
$list.Add(42)
$list.Add(7)
$list.Count                                             # 2

# Cmdlets liefern echte .NET-Objekte: Get-Date gibt ein System.DateTime zurück
(Get-Date).AddDays(7).DayOfWeek                         # z.B. Monday
(Get-Date).GetType().FullName                           # System.DateTime
