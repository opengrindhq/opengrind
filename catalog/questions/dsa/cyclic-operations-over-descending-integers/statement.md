Start with the value 1. Then go through the integers from `n` down to 1, one integer per step: `n`, then `n - 1`, and so on, ending at 1.

The steps use four operations in a fixed order: multiply, divide, add, subtract. The first integer, `n`, gets multiply. The next gets divide, the one after gets add, and the one after that gets subtract. After subtract the order starts again with multiply, so every fourth integer gets the same operation.

- Multiply: the value times the integer.
- Divide: the value divided by the integer, rounded down.
- Add: the value plus the integer.
- Subtract: the value minus the integer.

Every step uses the value left by the step before it. The integers can run out at any point in the order.

<figure data-figure="question"></figure>

Return the value after the integer 1 has been used.

## Constraints

- `1 <= n <= 5000`
