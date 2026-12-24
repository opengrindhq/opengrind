You are given a string `s` that holds a valid arithmetic expression. Work out its value and return it.

The expression is made of integers that are zero or more, the operators `+`, `-`, `*` and `/`, and spaces. It has no brackets.

Apply the usual rules:

- `*` and `/` come before `+` and `-`.
- Operators of the same rank go from left to right.
- Division drops the fraction at once, so it rounds toward zero: `7/2` is 3.

A `-` always stands between two numbers, never in front of a number with nothing before it. The answer can still be negative: `2-7/2` is `-1`. Spaces mean nothing, and there is never one inside a number. You may not use a built-in function that evaluates a string.

The picture below shows the first example.

<figure data-figure="question"></figure>

## Constraints

- `1 <= s.length <= 3 * 10^5`
- `s` contains only digits, `+`, `-`, `*`, `/` and spaces
- `s` is a valid expression and never divides by zero
- Every number in `s` is between `0` and `2^31 - 1`
- Every intermediate result fits in a 32-bit signed integer
