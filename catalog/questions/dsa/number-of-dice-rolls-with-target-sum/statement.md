You have `n` dice. Each die has `k` faces, numbered from 1 to `k`. Count the ways to roll all `n` dice so that the faces showing add up to exactly `target`.

<figure data-figure="question"></figure>

Two ways are different when at least one die shows a different face. So a 1 then a 4 is not the same way as a 4 then a 1. If no roll adds up to `target`, return 0.

The count can be very large, so return it modulo 1,000,000,007.

## Constraints

- `1 <= n, k <= 30`
- `1 <= target <= 1000`
