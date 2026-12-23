You get a list of `tokens` that forms an arithmetic expression in reverse Polish notation. Each token is an integer or one of the operators `+`, `-`, `*` and `/`.

In this notation an operator comes after its two sides, the left one first. So `6 3 -` means 6 - 3, and `4 5 + 2 *` means (4 + 5) * 2.

<figure data-figure="question"></figure>

Return the value of the whole expression as an integer. A division drops any fraction, so it truncates toward zero: 7 / 2 is 3, and -7 / 2 is -3.

The expression is always valid and never divides by zero. Every value along the way fits in a 32-bit signed integer.

## Constraints

- `1 <= tokens.length <= 10^4`
- Each token is `+`, `-`, `*`, `/`, or an integer from `-200` to `200`
