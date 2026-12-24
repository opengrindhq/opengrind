An array is arithmetic when it has at least three values and the gap from each value to the next is the same. A gap can be positive, zero or negative. For example, `[4, 6, 8]`, `[9, 9, 9]` and `[7, 4, 1]` are arithmetic, but `[1, 2, 4]` and `[3, 5, 3]` are not.

Given an integer array `nums`, count its subarrays that are arithmetic, and return that count. A subarray is a part of the array with no values skipped. Two subarrays at different positions count separately, even if they hold the same values.

<figure data-figure="question"></figure>

If no subarray is arithmetic, return `0`.

## Constraints

- `1 <= nums.length <= 5000`
- `-1000 <= nums[i] <= 1000`
