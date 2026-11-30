# SW08 Aufgabe 4: Streams & Lambdas

Quelle: PCP-Übung Woche 8 (Java 8, Teil 1 + 2), Aufgabe 4

## Aufgabenstellung

Implementieren Sie eine Methode `public String processNames(String[] names)`, welche für einen Array von Strings alle Strings mit einer Länge zwischen 3 und 4 (je inklusiv) in Grossbuchstaben umwandelt und, mit einem Abstand dazwischen, zusammenhängt.

Für den Array `{"Susanna", "Joe", "Lu", "Timmy", "Rafael", "Lisa"}` soll die Rückgabe also wie folgt aussehen: `"JOE LISA"`.

**Hinweise:** Verwenden Sie dazu einen String-Stream sowie passende Aggregate-Operationen. Verwenden Sie an passender Stelle eine Methoden-Referenz auf eine String-Methode.

## Dateien

| Datei | Inhalt |
|---|---|
| `ProcessNames.java` | Lösung in Java mit Streams |
| `ProcessNames.ps1` | Lösung in PowerShell mit der Pipeline |

## Ausführen

```bash
java ProcessNames.java       # Java 11+
pwsh ./ProcessNames.ps1      # PowerShell 7+
```

Erwartete Ausgabe (beide Varianten):

```
JOE LISA
```
