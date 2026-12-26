You are given a sorted array of integers `nums` and an integer `x`. Find two values:

- The floor of `x`: the largest value in `nums` that is at most `x`.
- The ceiling of `x`: the smallest value in `nums` that is at least `x`.

Return them as a list `[floor, ceil]`, the values and not their positions. Use -1 for one that doesn't exist.

<figure data-figure="question"></figure>

## Constraints

- `1 <= len(nums) <= 10^5`
- `0 < nums[i] < 10^5` for every value
- `0 <= x < 10^5`
- `nums` is sorted in ascending order. Values may repeat.
