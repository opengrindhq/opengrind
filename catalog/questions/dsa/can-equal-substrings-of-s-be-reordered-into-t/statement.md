You get two strings, `s` and `t`, of the same length, and an integer `k`. The two strings use the same letters, each the same number of times, and `k` divides their length.

Cut `s` into `k` pieces of equal length, from left to right. You may then reorder these pieces in any order and join them back together. Can the joined result be exactly `t`?

Return `true` if so, otherwise `false`.

## Constraints

- `1 <= k <= len(s) == len(t) <= 2 * 10^5`
- `len(s)` is divisible by `k`.
- `s` and `t` contain only lowercase English letters.
- `s` and `t` use the same letters, each the same number of times.
