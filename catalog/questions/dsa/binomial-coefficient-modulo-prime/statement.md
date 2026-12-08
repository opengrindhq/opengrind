Given three integers `n`, `r` and a prime `p`, count the ways to choose `r` items out of `n` when the order of choice does not matter. Return that count modulo `p`, which is the remainder after dividing it by `p`.

The count is `n!` divided by the product of `r!` and `(n - r)!`. The true count can be far too large to store, so only the remainder is returned.

## Constraints

- `0 <= r <= n <= 100000`
- `p` is prime and `n < p <= 1000000007`
