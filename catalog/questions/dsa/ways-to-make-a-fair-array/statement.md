You are given a list `nums` of positive whole numbers. Remove exactly one value from it. Every value after the removed one moves one place to the left.

A list is fair when the values at its even positions and the values at its odd positions add up to the same total. Positions count from 0, and 0 is even. An empty list is fair, because both totals are 0.

<figure data-figure="question"></figure>

Return how many positions you could remove so that the list left behind is fair. Each position is a separate choice, made on the original list. Positions with equal values count separately.

## Constraints

- `1 <= nums.length <= 10^5`
- `1 <= nums[i] <= 10^4`
