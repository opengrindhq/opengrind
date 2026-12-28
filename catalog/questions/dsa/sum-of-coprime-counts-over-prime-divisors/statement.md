For a positive integer `x`, let `c(x)` count the integers from 1 to `x + 1`, both included, that share no factor above 1 with `x`. So `c(1)` is 2, because 1 and 2 both count.

For a positive integer `m`, let `s(m)` be the sum of `c(m / p)` over every prime `p` that divides `m`. Each prime is used once, even if it divides `m` several times. No prime divides 1, so `s(1)` is 0.

<figure data-figure="question"></figure>

Given an integer `n`, return the list `[s(1), s(2), ..., s(n)]`.

## Constraints

- `1 <= n <= 10^5`
