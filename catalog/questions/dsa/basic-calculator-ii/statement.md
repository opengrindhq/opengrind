You are given a string `s` that holds a valid arithmetic expression. The expression uses non-negative whole numbers, the operators `+`, `-`, `*` and `/`, and spaces. It has no parentheses.

Multiplication and division are done before addition and subtraction. Operators of the same strength are done from left to right. Division keeps only the whole part of the quotient, rounded toward zero.

Return the value of the expression. Do not use any built-in function that evaluates a string as an expression.

## Constraints

- `1 <= s.length <= 3 * 10^5`
- `s` holds digits, `+`, `-`, `*`, `/` and spaces only.
- Every number in `s` is a whole number from 0 to 2^31 - 1.
- Every intermediate result fits in a 32-bit signed integer.
- `s` is a valid expression, and it never divides by zero.
