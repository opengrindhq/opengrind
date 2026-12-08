You are given a 0-indexed array `nums` of length `n`, an integer `index_difference`, and an integer `value_difference`.

Choose two places in the array, `i` and `j`, with each one from 0 up to `n - 1`. The pair must satisfy:

- `abs(i - j) >= index_difference`, and
- `abs(nums[i] - nums[j]) >= value_difference`.

The two positions may be the same position.

Return `[i, j]` if such a pair exists, and `[-1, -1]` otherwise. If several pairs work, any one of them is accepted.

## Constraints

- `1 <= n <= 10^5`
- `0 <= nums[i] <= 10^9`
- `0 <= index_difference <= 10^5`
- `0 <= value_difference <= 10^9`
