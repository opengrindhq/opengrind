You get an array `nums` and a number `k`. In one merge, pick two neighbouring values, `nums[i]` and `nums[i + 1]`, and replace them with a single value: their bitwise AND. You may make at most `k` merges.

Return the smallest possible bitwise OR of the values left after the merges.

## Constraints

- `1 <= nums.length <= 10^5`
- `0 <= nums[i] < 2^30`
- `0 <= k < nums.length`
