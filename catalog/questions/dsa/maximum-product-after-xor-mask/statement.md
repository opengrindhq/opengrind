You are given two non-negative integers `a` and `b`, and an integer `n`.

Choose any mask `x` with `0 <= x < 2^n`. XOR `a` with `x` and XOR `b` with `x`, then multiply the two results. XOR is the bitwise exclusive-or operation.

Find the largest product over all the masks you could choose. Pick the best mask first, then return that product modulo `10^9 + 7`.

## Constraints

- `0 <= a, b < 2^50`
- `0 <= n <= 50`
