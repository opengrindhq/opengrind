You are given a whole number `n`, written as a string of decimal digits. Find the smallest base `k`, with `k >= 2`, in which `n` is written with only 1s. Return `k` as a string.

In base `k`, a 1 in the last place is worth 1. In the place before it, a 1 is worth `k`, then `k × k`, and so on. For example, 7 in base 2 is `111`, because 7 = 4 + 2 + 1.

<figure data-figure="question"></figure>

An answer always exists, because `n` is `11` in base `n - 1`.

## Constraints

- `3 <= n <= 10^18`
- `n` has no leading zeros.
