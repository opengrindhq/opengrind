Given an integer array `nums` of length `n`, construct an array of the same length where each position measures the absolute difference between the values to its left and right.

Specifically, for each index `i` (`0 <= i < n`):
- `leftSum[i]` is the sum of all elements strictly before index `i` (or `0` if `i = 0`).
- `rightSum[i]` is the sum of all elements strictly after index `i` (or `0` if `i = n - 1`).

Return an array `ans` of length `n` where `ans[i] = |leftSum[i] - rightSum[i]|`.

## Constraints

- `1 <= len(nums) <= 1000`
- `1 <= nums[i] <= 100000`
