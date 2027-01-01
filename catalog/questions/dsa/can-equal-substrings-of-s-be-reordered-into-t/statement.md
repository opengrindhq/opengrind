You get two strings, `s` and `t`, of the same length, and an integer `k` that divides this length. Both strings use the same letters, each the same number of times.

Cut `s` from left to right into `k` pieces of equal length. You may put the pieces in any order, but you can't change the letters inside a piece. Every piece is used exactly once.

<figure data-figure="question"></figure>

Return `true` if the pieces can be joined to spell exactly `t`. Otherwise return `false`.

## Constraints

- `1 <= k <= len(s) == len(t) <= 2 * 10^5`
- `len(s)` is divisible by `k`.
- `s` and `t` contain only lowercase English letters.
- `s` and `t` use the same letters, each the same number of times.
