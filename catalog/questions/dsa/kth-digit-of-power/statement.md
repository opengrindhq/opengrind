Take three non-negative integers `n`, `m` and `k`. Work out `n ^ m`, meaning `n` multiplied by itself `m` times, and `n ^ 0` is 1. Return the digit that sits `k` places in from the units end, where the units digit is place 1.

`n` and `m` are never both 0, and `k` never exceeds the number of digits in `n ^ m`.

## Constraints

- `0 <= n <= 15`
- `0 <= m <= 15`
- `1 <= k <= the number of digits in n ^ m`