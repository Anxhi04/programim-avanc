## Krahasimi VB.NET dhe C#

| Koncepti | VB.NET | C# |
|---|---|---|
| Deklarimi i variablave | Dim x As Integer = 10 | int x = 10; |
| Forma aktuale | Me.ClientSize | this.ClientSize |
| Lidhja e eventeve | Handles btnMoveX.Click | btnMoveX.Click += btnMoveX_Click; |
| Operatori AND | AndAlso | && |
| Pjesëtimi i plotë | 10 \ 3 | 10 / 3 |
| Krijimi i objektit | New Random() | new Random() |
| Kthimi i një vlere | Return New Point(x, y) | return new Point(x, y); |
| Kushti alternativ | ElseIf | else if |

### Shpjegimi

VB.NET përdor fjalën Dim për deklarimin e variablave, ndërsa C# përdor tipin e të dhënave, si int, string ose bool. Për t'iu referuar formës aktuale, VB.NET përdor Me, ndërsa C# përdor this.

Për lidhjen e eventeve, VB.NET përdor Handles, ndërsa C# përdor operatorin +=. Për kushtet logjike përdoren AndAlso në VB.NET dhe && në C#. Një tjetër ndryshim është pjesëtimi i plotë, i cili në VB.NET bëhet me \, ndërsa në C# me / kur të dy operandët janë numra të plotë.

Megjithëse sintaksa ndryshon, të dy gjuhët përdorin klasa të përbashkëta të .NET, si Random, Color dhe Point, për realizimin e funksionaliteteve të aplikacionit.
