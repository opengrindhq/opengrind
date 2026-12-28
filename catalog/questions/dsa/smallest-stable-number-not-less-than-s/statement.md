You are given a string `digits` of `n` decimal digits and an integer `k`. The first digit is not `0`.

A string of length `n` is stable when its first `k` digits repeat all the way to the end. In other words, for every position `i` from 0 to `n - 1`, the digit at `i` equals the digit at `i mod k`. The last repeat may be cut short, so `38383` is stable for `k = 2`.

<figure data-figure="question"></figure>

Return the smallest stable string of length `n` whose value is at least the value of `digits`. If `digits` is already stable, that is `digits` itself. An answer always exists.

## Constraints

- `1 <= k <= digits.length <= 10^5`
- `digits` contains only the characters `0` to `9`, and its first character is not `0`.
