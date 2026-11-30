# PCP Uebung Woche 8, Aufgabe 4: Streams & Lambdas
# PowerShell-Variante von ProcessNames.java
#
# Alle Namen mit 3 bis 4 Zeichen (je inklusiv) in Grossbuchstaben umwandeln
# und mit einem Leerzeichen dazwischen zusammenhaengen.
# Erwartete Ausgabe: JOE LISA
#
# Ausfuehren (PowerShell 7+):  pwsh ./ProcessNames.ps1

function Get-ProcessedNames {
    param(
        [string[]] $Names
    )

    $Names |
        Where-Object { $_.Length -ge 3 -and $_.Length -le 4 } |  # Java: .filter(name -> ...)
        ForEach-Object -MemberName ToUpper |                     # Java: .map(String::toUpperCase)
        Join-String -Separator ' '                               # Java: .collect(Collectors.joining(" "))
}

$names = 'Susanna', 'Joe', 'Lu', 'Timmy', 'Rafael', 'Lisa'
Get-ProcessedNames -Names $names
