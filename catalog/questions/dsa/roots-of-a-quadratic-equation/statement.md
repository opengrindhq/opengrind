Given three integers `a`, `b` and `c`, find the real roots of the equation `a * x * x + b * x + c = 0`. The value of `a` is never zero.

Return two integers, following these rules:

- If there are two different real roots, return the larger one first, then the smaller one.
- If there is one real root that repeats, return it twice. (A repeated root of `-1` therefore gives `-1` twice, the same output as the no-real-roots case.)
- If there are no real roots, return `-1` twice.
- A root that is not an integer is replaced by the greatest integer below it. For example, a root of `-2.5` becomes `-3`, and a root of `0.7` becomes `0`. An integer root stays as it is.

## Constraints

- `-1000 <= a, b, c <= 1000`
- `a` is never zero
