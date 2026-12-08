You are given three integers: `n`, `index`, and `max_sum`.

Construct a 0-indexed array `nums` of length `n` containing strictly positive integers such that:
- Every element `nums[i] >= 1`.
- The difference between adjacent elements is at most 1: `abs(nums[i] - nums[i + 1]) <= 1` for all `0 <= i < n - 1`.
- The sum of all elements in the array does not exceed `max_sum`.
- The value at `nums[index]` is as large as possible.

Return the maximum possible value of `nums[index]`.

## Constraints

- `1 <= n <= max_sum <= 10^9`
- `0 <= index < n`
