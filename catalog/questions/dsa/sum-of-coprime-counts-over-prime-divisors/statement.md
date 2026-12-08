For a positive integer `x`, let `c(x)` be the number of integers `k` with 1 <= k <= x + 1 whose greatest common divisor with `x` is 1.

For a positive integer `X`, let `s(X)` be the sum of `c(X / p)` over every prime `p` that divides `X`, where each prime is counted only once even if it divides `X` several times. If `X` is 1, no prime divides it, so `s(X)` is 0.

Given `n`, return a list of `n` values. The value at position `i` (counting from 0) is `s(i + 1)`.

## Constraints

- `1 <= n <= 10^5`
