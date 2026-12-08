An expression is written as single digits from 0 to 9 joined by the operators `+`, `-` and `*`, with no spaces. It starts and ends with a digit, and the digits and operators alternate.

Add any number of pairs of parentheses around parts of the expression. Each operator still sits between the same two numbers as before; only the grouping changes. Return the largest value the expression can take.

## Constraints

- `expression` has an odd length from 1 to 29, so it has at most 15 digits.
- Every digit is from 0 to 9.
- The only operators are `+`, `-` and `*`.
- The answer fits in a 64-bit signed integer.
