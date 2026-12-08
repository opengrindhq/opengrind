A base `k`, with `k >= 2`, is good for a number `n` when writing `n` in base `k` gives only digits of 1. For example, 7 in base 2 is `111`, so 2 is good for 7.

Given `n` as a string of decimal digits, return the smallest good base for `n`, also as a string. A good base always exists, because `n` is `11` in base `n - 1`.

## Constraints

- `3 <= n <= 10^18`
- `n` is written in decimal with no leading zeros.
