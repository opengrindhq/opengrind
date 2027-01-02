A string `s` holds binary digits, each `0` or `1`, with one operator between each digit and the next. The operators are letters:

- `A` is AND. It gives `1` only when both sides are `1`.
- `B` is OR. It gives `1` when at least one side is `1`.
- `C` is XOR. It gives `1` only when the two sides differ.

Work out the expression strictly from left to right, one operator at a time. No operator goes before another because of its kind. Return the final result, `0` or `1`.

If the string is a single digit, return that digit.

<figure data-figure="question"></figure>

## Constraints

- The string has an odd length, from `1` to `99999`.
- Digits sit at positions 0, 2, 4 and so on. Operators sit at positions 1, 3, 5 and so on.
- Each digit is `0` or `1`. Each operator is `A`, `B` or `C`.
