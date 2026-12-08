A binary string `s` writes a number `n` in base 2. It starts with `1`.

Call a positive integer k-reducible when it can be turned into 1 with at most `k` steps. One step replaces the number with how many of its binary digits are 1. A number that is already 1 needs no steps.

Count the positive integers smaller than `n` that are k-reducible. Return the count modulo `10^9 + 7`.

## Constraints

- `1 <= s.length <= 800`
- `s` starts with `1` and holds only the characters `0` and `1`
- `1 <= k <= 5`
