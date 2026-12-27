You are given a whole number `n`, written as a string of decimal digits. Find the smallest base `k`, with `k >= 2`, in which every digit of `n` is a 1. Return `k` as a string.

In base `k`, the last digit counts ones, the digit before it counts `k`s, the next one counts `k × k`s, and so on. For example, 7 in base 2 is `111`, because 7 = 4 + 2 + 1.

<figure data-figure="question"></figure>

An answer always exists, because `n` is `11` in base `n - 1`.

## Constraints

- `3 <= n <= 10^18`
- `n` has no leading zeros.
