You get an array `nums` of integers and a budget `k`.

A subarray is one or more neighbouring elements of `nums`. In one operation you add 1 to any single element of it.

A subarray counts when at most `k` operations can make it non-decreasing: every element at least as large as the one before it. Judge each subarray on its own, always starting from the original values in `nums`.

Return how many subarrays count. Two subarrays at different positions are different, even when they hold the same values.

<figure data-figure="question"></figure>

## Constraints

- `1 <= nums.length <= 10^5`
- `1 <= nums[i] <= 10^9`
- `1 <= k <= 10^9`
