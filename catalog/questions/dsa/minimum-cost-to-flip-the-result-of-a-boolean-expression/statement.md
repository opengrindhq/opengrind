A boolean expression is a string made of `1`, `0`, `&`, `|`, `(` and `)`. It is valid: every pair of operands has exactly one operator between them, and parentheses are matched. Work out what is in parentheses first. The rest is worked out from left to right, because `&` and `|` have the same priority.

A single change either swaps one digit (`1` for `0`, or `0` for `1`) or swaps one operator (`&` for `|`, or `|` for `&`).

Return the fewest changes that make the whole expression evaluate to the opposite of its current value.

## Constraints

- `1 <= expression.length <= 10^5`
- `expression` contains only `1`, `0`, `&`, `|`, `(` and `)`
- Parentheses are matched, and `()` never appears
