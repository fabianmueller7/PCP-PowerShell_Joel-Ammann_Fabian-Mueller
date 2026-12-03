# Statische Methode einer .NET-Klasse aufrufen
[System.Math]::Sqrt(2)                                  # 1.4142135623730951

# .NET-Objekt mit dem Konstruktor erzeugen und Methoden aufrufen
$list = [System.Collections.Generic.List[int]]::new()
$list.Add(42)
$list.Add(7)
$list.Count                                             # 2

# Cmdlets (PowerShell Commands) liefern echte .NET-Objekte: Get-Date gibt ein System.DateTime zurück
(Get-Date).AddDays(7).DayOfWeek                         # z.B. Monday
(Get-Date).GetType().FullName                           # System.DateTime

# Statische Properties und Enum-Werte, nicht nur Methoden
[System.Math]::PI                                       # 3.14159265358979
[System.DayOfWeek]::Monday                               # Monday
[System.DateTime]::Now                                  # aktuelles Datum/Zeit

# Type-Casting und generische Typen
[int]"42"                                                # 42
[string[]]@(1, 2, 3)                                     # 1, 2, 3 als Strings
$dict = [System.Collections.Generic.Dictionary[string,int]]::new()
$dict["a"] = 1
$dict["b"] = 2
$dict.Count                                              # 2
