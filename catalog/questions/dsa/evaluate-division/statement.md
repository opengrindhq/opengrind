You get a list of equations and a list of numbers. Each equation is a pair of names `[A, B]`, and the number at the same position is the value of `A / B`.

You also get a list of queries. Each query `[C, D]` asks for the value of `C / D`. Work it out from the equations:

- Equations can be chained. If you know `a / b` and `b / c`, you know `a / c`.
- Equations can be turned around. If `a / b` is 2, then `b / a` is one half.

<figure data-figure="question"></figure>

Return one number per query, in the same order. If the equations don't settle a query, return `-1.0` for it.

A name that appears in no equation is unknown. Every query that uses it gets `-1.0`, even `x / x`. A known name divided by itself is `1.0`.

The equations never contradict each other, but the same one may appear twice. Answers within `0.00001` of the true value are accepted.

## Constraints

- `1 <= equations.length <= 20`
- `values.length == equations.length`
- `0.0 < values[i] <= 20.0`
- `1 <= queries.length <= 20`
- Each equation and each query has exactly two names.
- Every name has 1 to 5 characters, each a lower case letter or a digit.
