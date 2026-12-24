A player starts with 0 points. While her total is below `k`, she draws. Each draw adds a whole number of points from `1` to `max_pts`, each equally likely. No draw affects another.

She stops as soon as her total is `k` or more. If `k` is 0, she never draws.

<figure data-figure="question"></figure>

Return the probability that her final total is at most `n`. An answer within 0.00001 of the exact probability is accepted.

## Constraints

- `0 <= k <= n <= 10^4`
- `1 <= max_pts <= 10^4`
