An array is arithmetic when it has at least three values and the gap between each pair of neighbouring values is the same. For example, `[4, 6, 8]` and `[9, 9, 9]` are arithmetic, but `[1, 2, 4]` is not.

Given an integer array `nums`, count the contiguous parts of it, called subarrays, that are arithmetic. Return that count. Two subarrays at different positions count separately, even if they hold the same values.

## Constraints

- `1 <= nums.length <= 5000`
- `-1000 <= nums[i] <= 1000`
