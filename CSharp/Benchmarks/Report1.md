| Method      | Mean      | Error     | StdDev   |
|------------ |----------:|----------:|---------:|
| IncrementV1 | 52.002 μs | 3.4597 μs | 9.529 μs |
| IncrementV2 |  7.423 μs | 0.5362 μs | 1.512 μs |
| IncrementV3 |  6.690 μs | 0.5143 μs | 1.434 μs |

Nejrychlejší metodou je V3, která pomocí ___TryGetValue___ zjistí, jestli klíč existuje, a rovnou získá jeho hodnotu, kterou iteruje nebo případně vytvoří nový záznam. 1.Vytvoří 2.Iteruje

V2 oproti V3 tedy musí na klíč ptát dvakrát. V ifu a pak znovu při založení nebo iteraci prvku.

V1 se snaží rovnou inkrementovat hodnotu o 1. Pokud klíč neexistuje, vyhodí výjimku, jejíž zpracování trvá dlouho, a proto je výrazně pomalejší v průměru.