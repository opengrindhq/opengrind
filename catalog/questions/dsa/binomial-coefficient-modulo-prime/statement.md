You are given integers `n` and `r`, and a prime `p`. Count the ways to choose `r` items out of `n` different items, when the order of choice does not matter.

<figure data-figure="question"></figure>

Return that count modulo `p`: the remainder after dividing it by `p`.

The count is `n!` divided by `r! × (n - r)!`, where `n!` is `1 × 2 × … × n` and `0!` is 1. It can be far too large to store, so only the remainder is returned.

## Constraints

- `0 <= r <= n <= 100000`
- `p` is prime and `n < p <= 1000000007`
