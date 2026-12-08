You are given three positive integers `zero`, `one` and `limit`.

An array of 0s and 1s is called stable when all three hold:

- It has exactly `zero` zeros.
- It has exactly `one` ones.
- No stretch of consecutive elements longer than `limit` is made of one value only.

Count the stable arrays. The answer can be very large, so return it modulo `10^9 + 7`.

## Constraints

- `1 <= zero, one, limit <= 200`
