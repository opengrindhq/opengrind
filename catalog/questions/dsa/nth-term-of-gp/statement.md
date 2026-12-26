You are given three integers `n`, `a` and `r`. A geometric progression is a list of numbers that starts with `a`. Each later term is the term before it times the ratio `r`.

Return term `n`, where term 1 is `a` itself. The term can be very large, so return it modulo `10^9 + 7`: the remainder after dividing it by `10^9 + 7`.

<figure data-figure="question"></figure>

## Constraints

- `1 <= n <= 10^8`
- `0 <= a <= 50`
- `0 <= r <= 100`
