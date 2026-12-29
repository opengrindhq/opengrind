You are given four positive integers `A`, `B`, `C` and `M`. Raise `A` to the power `B`, then divide by `C`. The division is exact: nothing is left over.

Return the remainder when that result is divided by `M`, which is `(A^B / C) mod M`.

<figure data-figure="question"></figure>

## Constraints

- `1 <= A, B, C, M <= 10^9`
- `C` divides `A^B` exactly
- `gcd(C, M) = 1`: no integer above 1 divides both `C` and `M`
- `M` need not be prime
