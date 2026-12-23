You are given a list of integers, `nums`, sorted from smallest to largest, and an integer `x`. Values can repeat, and `x` may or may not be in the list.

<figure data-figure="question"></figure>

Return the upper bound of `x`: the first index whose value is strictly greater than `x`. Indexes start at 0. If no value is greater than `x`, return the length of `nums`.

## Constraints

- `1 <= nums.length <= 10^5`
- `-10^5 <= nums[i] <= 10^5`
- `-10^5 <= x <= 10^5`
- `nums` is sorted in non-decreasing order.
