| Method      | Mean      | Error     | StdDev   |
|------------ |----------:|----------:|---------:|
| IncrementV1 | 52.002 μs | 3.4597 μs | 9.529 μs |
| IncrementV2 |  7.423 μs | 0.5362 μs | 1.512 μs |
| IncrementV3 |  6.690 μs | 0.5143 μs | 1.434 μs |

Nejrychlejší je metoda  **IncrementV3**, která pomocí TryGetValue zjistí, jestli existuje klíč ve slovníku a získá jeho hodnotu. Pokud existuje, zapíše zvýšenou hodnotu, jinak založí nový záznam. Hash pro zjištení polohy ve slovníku tedy počítá jen jednou.

Metoda **IncrementV2** se na klíč ptá dvakrát: jednou v ifu a podruhé při přidání nebo inkrementaci. Pro každý dotaz se musí spočítat hash a tady se to v některých případech děje až 2x. Proto je **IncrementV2** v průměru o něco pomalejší než **IncrementV3**.

Metoda **IncrementV1** se snaží rovnou zvýšit hodnotu ve slovníku a pro neexistující klíč se vyvolá vyjímka. Zachycení výjimky trvá mnohem déle než třeba vypočítání hashe, proto je v průměru metoda **IncrementV1** výrazně pomalejší než ostatní verze.