You get a list of positive integers `nums` and an integer `k`. A piece is one or more numbers that sit next to each other in the list. A piece is nice when it holds exactly `k` odd numbers. Return how many nice pieces there are.

Pieces at different positions count separately, even when they hold the same numbers. If no piece is nice, return 0.

<figure data-figure="question"></figure>

## Constraints

- `1 <= nums.length <= 50000`
- `1 <= nums[i] <= 10^5`
- `1 <= k <= nums.length`
