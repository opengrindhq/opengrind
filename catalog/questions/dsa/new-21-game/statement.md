A player starts with 0 points and plays a simple game of chance. While her total is below `k`, she draws again. Each draw adds a whole number of points chosen uniformly at random from `1` to `max_pts`, and the draws are independent of each other.

As soon as her total is `k` or more, she stops drawing.

Return the probability that her final total is at most `n`. An answer within 0.00001 of the exact probability is accepted.

## Constraints

- `0 <= k <= n <= 10^4`
- `1 <= max_pts <= 10^4`
