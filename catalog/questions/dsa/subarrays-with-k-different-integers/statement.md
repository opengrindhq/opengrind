You are given an array of integers `nums` and an integer `k`. Count the subarrays that hold exactly `k` different values.

A subarray is one or more numbers that sit next to each other in `nums`. A value that repeats counts as one: `[2,2,3]` has two different values, 2 and 3.

<figure data-figure="question"></figure>

Two subarrays at different places count separately, even when they hold the same numbers. If no subarray has exactly `k` different values, return 0.

## Constraints

- `1 <= nums.length <= 2 * 10^4`
- `1 <= nums[i] <= nums.length`
- `1 <= k <= nums.length`
