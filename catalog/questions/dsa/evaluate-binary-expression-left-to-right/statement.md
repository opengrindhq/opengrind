A string holds binary digits, each `0` or `1`, with operators between them. The string starts and ends with a digit, and digits and operators alternate. The operators are `A` for AND, `B` for OR and `C` for XOR.

Evaluate the expression by working through it from left to right, taking one operator at a time. Ignore any usual rule that one operator binds tighter than another. Return the final result as `0` or `1`.

## Constraints

- The string has an odd length, from 1 to `99999`.
- Digits sit at positions 0, 2, 4 and so on. Operators sit at positions 1, 3, 5 and so on.
- Each digit is `0` or `1`. Each operator is `A`, `B` or `C`.
