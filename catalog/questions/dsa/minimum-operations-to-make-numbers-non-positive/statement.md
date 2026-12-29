You have a list of integers `nums` and two integers `x` and `y`, where `x` is greater than `y`.

In one operation, choose one index `i`. Subtract `x` from `nums[i]`, and subtract `y` from every other number. Numbers may go below zero, and you may choose the same index again.

<figure data-figure="question"></figure>

Return the fewest operations that leave every number at zero or below. If every number is already zero, return 0.

## Constraints

- `1 <= nums.length <= 10^5`
- `0 <= nums[i] <= 10^4`
- `0 <= y < x <= 10^4`
