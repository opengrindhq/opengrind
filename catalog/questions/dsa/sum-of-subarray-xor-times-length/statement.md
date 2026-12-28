You are given an array of integers `nums`. A subarray is one or more values in a row.

For each subarray, take the bitwise XOR of its values and multiply it by the number of values in it. Return the sum of these products over all subarrays.

Values may repeat, and equal subarrays in different places count separately.

<figure data-figure="question"></figure>

## Constraints

- `1 <= nums.length <= 5000`
- `0 <= nums[i] <= 1000`
- The answer can be larger than a 32-bit integer holds.
