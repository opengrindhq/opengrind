You are given a sorted array `nums` and a number `x`. Find two values:

- The floor of `x`: the largest element of `nums` that is at most `x`.
- The ceiling of `x`: the smallest element of `nums` that is at least `x`.

Return them as a list `[floor, ceil]`. If there is no floor, use -1 for it. If there is no ceiling, use -1 for it.

## Constraints

- `1 <= len(nums) <= 10^5`
- `0 < nums[i] < 10^5` for every element
- `0 < x < 10^5`
- `nums` is sorted in ascending order. Values may repeat.
