You have a binary string `s` made of `0` and `1`, and an integer `k`.

In one operation, choose any substring of length `k` and flip every bit in it: each `0` becomes `1`, and each `1` becomes `0`. You may do this any number of times, with any windows.

Return the number of different strings that can be obtained from `s` this way, modulo `10^9 + 7`. Doing nothing counts, so `s` itself is always one of them.

## Constraints

- `1 <= k <= s.length <= 10^5`
- `s[i]` is `0` or `1`.
