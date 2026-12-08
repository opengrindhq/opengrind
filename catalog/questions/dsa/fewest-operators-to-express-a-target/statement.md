You are given two positive integers, `x` and `target`. You want an expression made of copies of `x` joined by operators. Each operator is one of `+`, `-`, `*` or `/`, and any mix of them is allowed.

Division gives an exact fraction, not a rounded number. The expression has no parentheses, and the usual order applies: `*` and `/` are worked out before `+` and `-`. A unary minus is not allowed, so `x - x` is valid but `-x + x` is not.

Return the fewest operators needed for an expression whose value equals `target`.

## Constraints

- `2 <= x <= 100`
- `1 <= target <= 2 * 10^8`
