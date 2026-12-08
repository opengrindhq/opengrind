You are given a list `nums`, indexed from 0, and an integer `k`.

Look at each index `i`. Write `i` in binary without leading zeros and count its ones. Index 0 has no ones. Add up `nums[i]` for every index whose count of ones is exactly `k`.

Return that sum.

## Constraints

- `1 <= nums.length <= 1000`
- `1 <= nums[i] <= 10^5`
- `0 <= k <= 10`
