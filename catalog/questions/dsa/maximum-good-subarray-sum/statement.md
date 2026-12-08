You are given a list `nums` of integers and a positive whole number `k`.

A subarray is a run of consecutive elements. Call a subarray good when its two end values are exactly `k` apart, whichever end is the larger. A single element is never good, since both of its ends are the same value.

Return the largest total of any good subarray. If no subarray is good, return `0`.

## Constraints

- `2 <= nums.length <= 10^5`
- `-10^9 <= nums[i] <= 10^9`
- `1 <= k <= 10^9`
