Evaluate a simple arithmetic expression given as the string `s`, and return its value.

The expression contains only whole numbers that are zero or more, the operators `+`, `-`, `*` and `/`, and round brackets `(` and `)`. Numbers are never signed: a minus sign always sits between two operands, and never directly in front of a number or a bracket.

Apply the usual rules. Brackets come first, then `*` and `/`, then `+` and `-`. Operators of the same rank are applied from left to right. Division keeps only the whole part and rounds toward zero, so `(1-4)/2` is `-1`.

Every intermediate result stays between `-2^31` and `2^31 - 1`. You may not use a built-in function that evaluates an expression string.

## Constraints

- `1 <= s.length <= 10^4`
- `s` contains only digits, `+`, `-`, `*`, `/`, `(` and `)`
- `s` is a valid expression, with no spaces
