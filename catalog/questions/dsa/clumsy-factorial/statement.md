Take the whole numbers from `n` down to `1`, in that order. Put one operator between each pair of neighbouring numbers. The operators come in a fixed cycle of four: multiply, floor divide, add, subtract. The first gap is a multiply, the second a floor divide, the third an add, the fourth a subtract, and then the cycle starts again.

The expression follows the usual precedence. Multiplication and division are done before addition and subtraction. Within the same level, work from left to right. Floor division rounds the result down to a whole number.

Return the value of this expression.

## Constraints

- `1 <= n <= 10^4`
