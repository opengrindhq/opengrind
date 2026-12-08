You get a list of tokens that forms an arithmetic expression in reverse Polish notation. In this notation each operator comes after the two values it works on. For example, `6 3 -` means 6 minus 3, and `4 5 + 2 *` means (4 plus 5) times 2.

Each token is one of the operators `+`, `-`, `*` or `/`, or an integer. Division between integers truncates toward zero. The expression is valid, no division has a zero divisor, and every value along the way fits in a 32-bit signed integer.

Return the value of the whole expression.

## Constraints

- `1 <= len(tokens) <= 10^4`
- Each token is `+`, `-`, `*` or `/`, or an integer from `-200` to `200`
