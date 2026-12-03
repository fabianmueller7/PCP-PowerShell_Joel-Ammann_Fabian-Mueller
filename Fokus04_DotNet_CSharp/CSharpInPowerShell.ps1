# Add-Type kompiliert C#-Quellcode zur Laufzeit und stellt die Klasse danach als .NET-Typ bereit
Add-Type -TypeDefinition @"
public class Calc
{
    public static int Square(int x) => x * x;
}
"@

[Calc]::Square(6)                                        # 36

# Eigene Klasse mit Instanz-Methoden und -State
Add-Type -TypeDefinition @"
public class Counter
{
    private int _value;
    public void Increment() => _value++;
    public int Value => _value;
}
"@

$counter = [Counter]::new()
$counter.Increment()
$counter.Increment()
$counter.Value                                           # 2
