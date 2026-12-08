You get an array `nums` and an integer `k`. Pick a contiguous, non-empty part of `nums`, from index `l` through index `r`. Its value is the bitwise OR of the numbers in that part. Its distance is the absolute difference between `k` and that value.

Return the smallest distance over all such parts.

## Constraints

- `1 <= nums.length <= 10^5`
- `1 <= nums[i] <= 10^9`
- `1 <= k <= 10^9`
