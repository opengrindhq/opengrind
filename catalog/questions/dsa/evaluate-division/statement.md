You get a list of equations and a list of numbers. Each equation is a pair of variable names `[A, B]`, and the number at the same position says what `A / B` equals. Names are made of lower case letters and digits.

You also get a list of queries. Each query `[C, D]` asks for the value of `C / D`. Work it out from the equations. Facts can be chained: if you know `a / b` and `b / c`, you know `a / c`. Facts can also be turned around: if `a / b` is 2, then `b / a` is one half.

Return one number per query, in the same order. If a query cannot be worked out, return `-1.0`. A name that appears in no equation is unknown, so every query that uses it has no answer, even `x / x`. A known name divided by itself is `1.0`.

Answers within `0.00001` of the true value are accepted.

The input never contradicts itself, and no query divides by zero.

## Constraints

- `1 <= equations.length <= 20`
- Each equation has exactly two names.
- `0.0 < values[i] <= 20.0`
- `1 <= queries.length <= 20`
- Each query has exactly two names.
- Every name has between 1 and 5 characters, and uses only lower case letters and digits.
