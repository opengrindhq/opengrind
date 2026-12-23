You are given a string `s` that holds an arithmetic expression. Work out its value and return it.

The expression is made of integers that are zero or more, the operators `+`, `-`, `*` and `/`, and round brackets.

Apply the usual rules:

- Brackets come first, then `*` and `/`, then `+` and `-`.
- Operators of the same rank go from left to right.
- Division drops the fraction, so it rounds toward zero: `(1-4)/2` is `-1`.

A `-` always stands between two values, never in front of a number or a bracket with nothing before it. You may not use a built-in function that evaluates a string.

The picture below shows the third example.

<figure data-figure="question"></figure>

## Constraints

- `1 <= s.length <= 10^4`
- `s` contains only digits, `+`, `-`, `*`, `/`, `(` and `)`, with no spaces
- `s` is a valid expression and never divides by zero
- Every number in `s` and every intermediate result is between `-2^31` and `2^31 - 1`
